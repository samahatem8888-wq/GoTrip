namespace GoTrip.Data.Entities;

/// <summary>
/// The catalogue that used to be GoTripData.destinations in js/data.js.
/// The id is a readable slug such as "hurghada" or "sharm-el-sheikh".
/// </summary>
public class Destination
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    /// <summary>Beach, Culture, City or Adventure (column travel_type).</summary>
    public string TravelType { get; set; } = string.Empty;

    /// <summary>Budget, Mid-range or Premium.</summary>
    public string Budget { get; set; } = string.Empty;

    public decimal DailyBudget { get; set; }

    public string Image { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public short SortOrder { get; set; }

    public ICollection<DestinationHighlight> Highlights { get; set; } = new List<DestinationHighlight>();

    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
