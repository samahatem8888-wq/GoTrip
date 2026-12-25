namespace GoTrip.Data.Entities;

/// <summary>
/// One bullet point of a destination. The PHP version read these with
/// GROUP_CONCAT(... SEPARATOR '||'); here they are a normal one-to-many.
/// </summary>
public class DestinationHighlight
{
    public int Id { get; set; }

    public string DestinationId { get; set; } = string.Empty;

    public byte Position { get; set; }

    public string Highlight { get; set; } = string.Empty;

    public Destination? Destination { get; set; }
}
