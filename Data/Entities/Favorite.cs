namespace GoTrip.Data.Entities;

/// <summary>
/// A saved place. The primary key is the pair (user_id, destination_id), so the
/// same destination cannot be saved twice by the same account.
/// </summary>
public class Favorite
{
    public int UserId { get; set; }

    public string DestinationId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public AppUser? User { get; set; }

    public Destination? Destination { get; set; }
}
