namespace GoTrip.Models;

/// <summary>
/// A trip a visitor built before logging in. The PHP version kept these in
/// $_SESSION['guest_trips']; here they are kept in the ASP.NET Core session,
/// and they move into the account at login or registration.
/// </summary>
public class GuestTrip
{
    public TripPayload Payload { get; set; } = new();

    public decimal Total { get; set; }

    public string CreatedAt { get; set; } = string.Empty;
}
