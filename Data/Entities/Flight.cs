namespace GoTrip.Data.Entities;

/// <summary>One sample flight to a destination. Nothing here is really booked.</summary>
public class Flight
{
    public string Id { get; set; } = string.Empty;

    public string DestinationId { get; set; } = string.Empty;

    public string Airline { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string FromCity { get; set; } = string.Empty;

    public string ToCity { get; set; } = string.Empty;

    /// <summary>Departure time as HH:MM (the column is CHAR(5)).</summary>
    public string Depart { get; set; } = string.Empty;

    public string Arrive { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public string Stops { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Image { get; set; } = string.Empty;

    public Destination? Destination { get; set; }
}
