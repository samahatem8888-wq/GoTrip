namespace GoTrip.Data.Entities;

/// <summary>A message sent from the contact form. Stored, not emailed.</summary>
public class ContactMessage
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? IpAddress { get; set; }

    public DateTime CreatedAt { get; set; }
}
