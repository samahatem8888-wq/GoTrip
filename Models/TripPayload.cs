namespace GoTrip.Models;

/// <summary>
/// A trip after validation: only values that passed the regular expressions and
/// were checked against the database. This is what gets stored, for a logged-in
/// user in the trips table and for a visitor in the session.
/// </summary>
public class TripPayload
{
    public string DestinationId { get; set; } = string.Empty;

    public string? FlightId { get; set; }

    public string? HotelId { get; set; }

    /// <summary>YYYY-MM-DD.</summary>
    public string TripDate { get; set; } = string.Empty;

    public int Days { get; set; }

    public int Travelers { get; set; }

    /// <summary>Day number -> the activities chosen for that day.</summary>
    public Dictionary<int, List<string>> Activities { get; set; } = new();
}
