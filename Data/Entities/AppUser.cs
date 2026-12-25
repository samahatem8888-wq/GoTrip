namespace GoTrip.Data.Entities;

/// <summary>
/// One row of the "users" table: a registered visitor.
/// The password is stored as a bcrypt hash, exactly as the PHP version stored it
/// with password_hash(), so the demo account already in gotrip.sql still works.
/// </summary>
public class AppUser
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
