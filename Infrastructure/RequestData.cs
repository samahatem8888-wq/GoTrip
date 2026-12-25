using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace GoTrip.Infrastructure;

/// <summary>
/// Reads the values the browser sent, in the same three ways the PHP
/// request_data() helper did:
///
///   1. a GET request            -> the query string
///   2. a form post              -> the form fields
///   3. anything else            -> the JSON body js/api.js sends
///
/// The JSON body is what the website uses. The other two are kept so the
/// endpoints can still be tested from a browser address bar or with curl.
/// </summary>
public sealed class RequestData
{
    private readonly Dictionary<string, string?> _values = new(StringComparer.Ordinal);
    private JsonElement? _json;

    public static async Task<RequestData> ReadAsync(HttpRequest request)
    {
        var data = new RequestData();

        if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
        {
            foreach (var pair in request.Query)
            {
                data._values[pair.Key] = pair.Value.ToString();
            }

            return data;
        }

        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync();
            foreach (var pair in form)
            {
                data._values[pair.Key] = pair.Value.ToString();
            }

            return data;
        }

        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var raw = await reader.ReadToEndAsync();
        request.Body.Position = 0;

        if (string.IsNullOrWhiteSpace(raw))
        {
            return data;
        }

        try
        {
            using var document = JsonDocument.Parse(raw);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                data._json = document.RootElement.Clone();
                return data;
            }
        }
        catch (JsonException)
        {
            /* Not JSON: fall through and try a form-encoded body. */
        }

        foreach (var pair in QueryHelpers.ParseQuery(raw))
        {
            data._values[pair.Key] = pair.Value.ToString();
        }

        return data;
    }

    /// <summary>One trimmed string value, the same way field() worked in PHP.</summary>
    public string Field(string key)
    {
        var value = Raw(key);
        return value is null ? string.Empty : value.Trim();
    }

    /// <summary>One string value without trimming (passwords must keep their spaces).</summary>
    public string? Raw(string key)
    {
        if (_json is { } json && json.TryGetProperty(key, out var element))
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.GetRawText(),
                JsonValueKind.True => "1",
                JsonValueKind.False => "0",
                JsonValueKind.Null => null,
                _ => null,
            };
        }

        return _values.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>
    /// The "activities" object of a trip: day number -> activity ids, for example
    /// {"1": ["hurghada-act-1"], "3": ["hurghada-act-4"]}.
    ///
    /// Present tells whether the browser sent the key at all, and IsObject tells
    /// whether it was an object, because the PHP version reported a field error
    /// when "activities" was present but not an array.
    /// </summary>
    public (bool Present, bool IsObject, Dictionary<string, List<string>> Map) Activities()
    {
        var map = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        if (_json is not { } json || !json.TryGetProperty("activities", out var activities))
        {
            return (false, true, map);
        }

        if (activities.ValueKind == JsonValueKind.Null)
        {
            return (false, true, map);
        }

        if (activities.ValueKind != JsonValueKind.Object)
        {
            return (true, false, map);
        }

        foreach (var day in activities.EnumerateObject())
        {
            var ids = new List<string>();

            if (day.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var id in day.Value.EnumerateArray())
                {
                    ids.Add(id.ValueKind == JsonValueKind.String ? id.GetString() ?? string.Empty : id.GetRawText());
                }
            }
            else if (day.Value.ValueKind == JsonValueKind.String)
            {
                ids.Add(day.Value.GetString() ?? string.Empty);
            }

            map[day.Name] = ids;
        }

        return (true, true, map);
    }
}
