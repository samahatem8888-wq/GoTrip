namespace GoTrip.Data.Entities;

/// <summary>Which activity is on which day of which saved trip.</summary>
public class TripActivity
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public byte DayNumber { get; set; }

    public string ActivityId { get; set; } = string.Empty;

    public byte Position { get; set; }

    public Trip? Trip { get; set; }

    public Activity? Activity { get; set; }
}
