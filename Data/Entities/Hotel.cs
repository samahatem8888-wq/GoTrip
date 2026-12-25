namespace GoTrip.Data.Entities;

/// <summary>One sample hotel in a destination city.</summary>
public class Hotel
{
    public string Id { get; set; } = string.Empty;

    public string DestinationId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public byte Stars { get; set; }

    public decimal Price { get; set; }

    public decimal Rating { get; set; }

    public string Tag { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public ICollection<HotelFeature> Features { get; set; } = new List<HotelFeature>();

    public Destination? Destination { get; set; }
}
