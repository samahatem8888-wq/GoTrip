using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Infrastructure;

/// <summary>
/// The C# copy of api/lib/http.php. Every JSON endpoint answers with the same
/// three shapes the pages already understand:
///
///   success: { "success": true,  "data": { ... } }
///   failure: { "success": false, "message": "..." }
///   invalid: { "success": false, "message": "...", "errors": { "field": "..." } }
///
/// The "errors" object is only included when there is something in it, exactly
/// like json_fail() did in PHP, because js/forms.js checks whether it exists.
/// </summary>
public abstract class ApiControllerBase : Controller
{
    /// <summary>{"success": true, "data": ...}</summary>
    protected IActionResult OkData(object data)
    {
        return Send(new { success = true, data }, StatusCodes.Status200OK);
    }

    /// <summary>{"success": false, "message": "...", "errors": {...}}</summary>
    protected IActionResult Fail(string message, int status = StatusCodes.Status400BadRequest, IDictionary<string, string>? errors = null)
    {
        object payload = errors is { Count: > 0 }
            ? new { success = false, message, errors }
            : new { success = false, message };

        return Send(payload, status);
    }

    /// <summary>Used when server-side validation finds problems: HTTP 422.</summary>
    protected IActionResult ValidationFail(IDictionary<string, string> errors, string message = "Please correct the highlighted fields.")
    {
        return Fail(message, StatusCodes.Status422UnprocessableEntity, errors);
    }

    /// <summary>
    /// Only allow the HTTP methods the endpoint supports, the same way
    /// require_method() did in PHP. Returns null when the method is allowed.
    /// </summary>
    protected IActionResult? RequireMethod(params string[] allowed)
    {
        var method = HttpContext.Request.Method;

        if (allowed.Any(candidate => HttpMethods.Equals(candidate, method)))
        {
            return null;
        }

        Response.Headers.Allow = string.Join(", ", allowed);
        return Fail($"This endpoint accepts {string.Join(" or ", allowed)} requests only.", StatusCodes.Status405MethodNotAllowed);
    }

    private IActionResult Send(object payload, int status)
    {
        Response.Headers.CacheControl = "no-store";
        return new JsonResult(payload) { StatusCode = status };
    }
}
