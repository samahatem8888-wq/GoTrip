using System.Globalization;
using System.Text.RegularExpressions;

namespace GoTrip.Validation;

/// <summary>
/// SERVER-SIDE VALIDATION
/// -----------------------------------------------------------------------
/// This is the C# copy of api/lib/validate.php. Every rule is the same regular
/// expression, character for character, and every method answers the same
/// question, so a value the PHP server accepted is accepted here and a value it
/// rejected is rejected here too.
///
/// The browser checks the same rules first (js/auth.js, js/contact.js) so the
/// user gets an instant answer, but the browser can be bypassed, so the server
/// repeats the check and is the authority.
///
/// \p{L} letter, \p{M} combining mark, \p{N} number, \p{P} punctuation,
/// \p{S} symbol, \p{Zs} space separator. .NET reads C# strings as UTF-16, so no
/// "u" flag is needed (PHP needed the /u modifier for the same behaviour).
/// </summary>
public static class GoTripValidator
{
    /// <summary>3-60 letters, spaces, apostrophes, dots or hyphens (Arabic letters included).</summary>
    private static readonly Regex NamePattern =
        new(@"^[\p{L}][\p{L}\p{M}' .-]{2,59}$", RegexOptions.CultureInvariant);

    /// <summary>A normal address: something@domain.tld</summary>
    private static readonly Regex EmailPattern =
        new(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}$", RegexOptions.CultureInvariant);

    /// <summary>8-72 characters, at least one letter and one digit, no spaces.</summary>
    private static readonly Regex PasswordPattern =
        new(@"^(?=.*[A-Za-z])(?=.*[0-9])\S{8,72}$", RegexOptions.CultureInvariant);

    /// <summary>8-15 digits, optionally starting with +.</summary>
    private static readonly Regex PhonePattern =
        new(@"^\+?[0-9]{8,15}$", RegexOptions.CultureInvariant);

    /// <summary>A database id such as "sharm-el-sheikh" or "hurghada-hotel-1".</summary>
    private static readonly Regex SlugPattern =
        new(@"^[a-z0-9][a-z0-9-]{1,59}$", RegexOptions.CultureInvariant);

    /// <summary>A date written as YYYY-MM-DD.</summary>
    private static readonly Regex DatePattern =
        new(@"^([0-9]{4})-([0-9]{2})-([0-9]{2})$", RegexOptions.CultureInvariant);

    /// <summary>A contact subject: 3-120 letters, numbers, spaces or punctuation.</summary>
    private static readonly Regex SubjectPattern =
        new(@"^[\p{L}\p{N}][\p{L}\p{N}\p{P}\p{S}\p{Zs}]{2,119}$", RegexOptions.CultureInvariant);

    /// <summary>A contact message: 10-2000 characters, line breaks allowed.</summary>
    private static readonly Regex MessagePattern =
        new(@"^[\p{L}\p{N}][\p{L}\p{N}\p{P}\p{S}\p{Zs}\r\n]{9,1999}$", RegexOptions.CultureInvariant);

    /// <summary>Trip length: 2 to 14 days.</summary>
    private static readonly Regex DaysPattern =
        new(@"^([2-9]|1[0-4])$", RegexOptions.CultureInvariant);

    /// <summary>Number of travelers: 1 to 6.</summary>
    private static readonly Regex TravelersPattern =
        new(@"^[1-6]$", RegexOptions.CultureInvariant);

    /// <summary>A day number inside a saved itinerary: 1 to 14.</summary>
    private static readonly Regex DayNumberPattern =
        new(@"^([1-9]|1[0-4])$", RegexOptions.CultureInvariant);

    /// <summary>A trip id: 1 to 9 digits.</summary>
    private static readonly Regex IdPattern =
        new(@"^[0-9]{1,9}$", RegexOptions.CultureInvariant);

    public static bool IsValidName(string value) => NamePattern.IsMatch(value);

    public static bool IsValidEmail(string value)
    {
        if (value.Length > 120)
        {
            return false;
        }

        return EmailPattern.IsMatch(value);
    }

    public static bool IsValidPassword(string value) => PasswordPattern.IsMatch(value);

    public static bool IsValidPhone(string value) => PhonePattern.IsMatch(value);

    public static bool IsValidSlug(string value) => SlugPattern.IsMatch(value);

    public static bool IsValidDate(string value)
    {
        if (!DatePattern.IsMatch(value))
        {
            return false;
        }

        /* The same extra check PHP did with checkdate(): 2026-02-31 is not a date. */
        return DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
    }

    public static bool IsValidSubject(string value) => SubjectPattern.IsMatch(value);

    public static bool IsValidMessage(string value) => MessagePattern.IsMatch(value);

    public static bool IsValidDays(string value) => DaysPattern.IsMatch(value);

    public static bool IsValidTravelers(string value) => TravelersPattern.IsMatch(value);

    public static bool IsValidDayNumber(string value) => DayNumberPattern.IsMatch(value);

    public static bool IsValidTripId(string value) => IdPattern.IsMatch(value);
}
