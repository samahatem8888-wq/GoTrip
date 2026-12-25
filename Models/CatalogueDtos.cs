namespace GoTrip.Models;

/// <summary>
/// The JSON shapes the pages already expect. These classes are the C# copy of
/// the arrays that map_destination(), map_activity(), map_hotel() and
/// map_flight() built in api/lib/catalogue.php, so js/*.js needs no change.
/// The property names are serialised in camelCase (dailyBudget, travel type is
/// exposed as "type"), exactly like the PHP keys.
/// </summary>
public class DestinationDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    /// <summary>The travel style: Beach, Culture, City or Adventure.</summary>
    public string Type { get; set; } = string.Empty;

    public string Budget { get; set; } = string.Empty;

    public decimal DailyBudget { get; set; }

    public string Image { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<string> Highlights { get; set; } = new();
}

/// <summary>One destination with its activity list (api/destination.php).</summary>
public class DestinationDetailDto : DestinationDto
{
    public List<ActivityDto> Activities { get; set; } = new();
}

public class ActivityDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;
}

public class HotelDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public byte Stars { get; set; }

    public decimal Price { get; set; }

    public decimal Rating { get; set; }

    public string Tag { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public List<string> Features { get; set; } = new();
}

public class FlightDto
{
    public string Id { get; set; } = string.Empty;

    public string Airline { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string From { get; set; } = string.Empty;

    /// <summary>Kept because the PHP answer contained both "from" and "from_".</summary>
    public string From_ { get; set; } = string.Empty;

    public string To { get; set; } = string.Empty;

    public string Depart { get; set; } = string.Empty;

    public string Arrive { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public string Stops { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Image { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    /// <summary>Formatted like the MySQL DATETIME the PHP version returned.</summary>
    public string? CreatedAt { get; set; }
}

/// <summary>A saved trip in the shape js/favorites.js and js/trip-details.js read.</summary>
public class TripApiDto
{
    public int Id { get; set; }

    public string DestinationId { get; set; } = string.Empty;

    public string Date { get; set; } = string.Empty;

    public int Days { get; set; }

    public int Travelers { get; set; }

    public decimal Total { get; set; }

    public string? CreatedAt { get; set; }

    public bool IsGuest { get; set; }

    public DestinationDetailDto? Destination { get; set; }

    public FlightDto? Flight { get; set; }

    public HotelDto? Hotel { get; set; }

    /// <summary>Day number -> activity ids, e.g. {"1": ["hurghada-act-1"]}.</summary>
    public Dictionary<string, List<string>> Activities { get; set; } = new();
}
