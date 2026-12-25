namespace GoTrip.Data.Entities;

/// <summary>A thing to do; every activity belongs to exactly one destination.</summary>
public class Activity
{
    public string Id { get; set; } = string.Empty;

    public string DestinationId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public Destination? Destination { get; set; }
}
