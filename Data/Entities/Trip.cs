namespace GoTrip.Data.Entities;

/// <summary>
/// A saved itinerary. The total is always recalculated on the server from the
/// prices in the database, never taken from the browser.
/// </summary>
public class Trip
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string DestinationId { get; set; } = string.Empty;

    public string? FlightId { get; set; }

    public string? HotelId { get; set; }

    public DateTime TripDate { get; set; }

    public byte Days { get; set; }

    public byte Travelers { get; set; }

    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; }

    public AppUser? User { get; set; }

    public Destination? Destination { get; set; }

    public Flight? Flight { get; set; }

    public Hotel? Hotel { get; set; }

    public ICollection<TripActivity> TripActivities { get; set; } = new List<TripActivity>();
}
