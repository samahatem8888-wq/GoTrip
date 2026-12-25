namespace GoTrip.Data.Entities;

/// <summary>One feature of a hotel ("Sea view", "Breakfast included"...).</summary>
public class HotelFeature
{
    public int Id { get; set; }

    public string HotelId { get; set; } = string.Empty;

    public byte Position { get; set; }

    public string Feature { get; set; } = string.Empty;

    public Hotel? Hotel { get; set; }
}
