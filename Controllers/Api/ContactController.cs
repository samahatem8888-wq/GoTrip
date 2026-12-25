using GoTrip.Data;
using GoTrip.Data.Entities;
using GoTrip.Infrastructure;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// POST api/contact.php
/// {"full_name": "...", "email": "...", "subject": "...", "message": "..."}
///
/// The contact form used to stop at a toast message in the browser. It now
/// validates on the server and stores the message in contact_messages.
/// Was api/contact.php.
/// </summary>
public class ContactController : ApiControllerBase
{
    private readonly GoTripDbContext _db;

    public ContactController(GoTripDbContext db)
    {
        _db = db;
    }

    [Route("api/contact.php")]
    public async Task<IActionResult> Send(CancellationToken cancellationToken)
    {
        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        var data = await RequestData.ReadAsync(Request);

        var fullName = data.Field("full_name");
        var email = data.Field("email").ToLowerInvariant();
        var subject = data.Field("subject");
        var message = (data.Raw("message") ?? string.Empty).Trim();

        var errors = new Dictionary<string, string>();

        if (fullName.Length == 0)
        {
            errors["full_name"] = "Please write your name.";
        }
        else if (!GoTripValidator.IsValidName(fullName))
        {
            errors["full_name"] = "Use 3-60 letters. Numbers and symbols are not allowed in a name.";
        }

        if (email.Length == 0)
        {
            errors["email"] = "Please write your email address.";
        }
        else if (!GoTripValidator.IsValidEmail(email))
        {
            errors["email"] = "Write a valid address such as name@example.com.";
        }

        if (subject.Length == 0)
        {
            errors["subject"] = "Please write a subject.";
        }
        else if (!GoTripValidator.IsValidSubject(subject))
        {
            errors["subject"] = "The subject must be 3-120 characters.";
        }

        if (message.Length == 0)
        {
            errors["message"] = "Please write your message.";
        }
        else if (!GoTripValidator.IsValidMessage(message))
        {
            errors["message"] = "The message must be between 10 and 2000 characters.";
        }

        if (errors.Count > 0)
        {
            return ValidationFail(errors);
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        if (ipAddress.Length > 45)
        {
            ipAddress = ipAddress[..45];
        }

        var row = new ContactMessage
        {
            FullName = fullName,
            Email = email,
            Subject = subject,
            Message = message,
            IpAddress = ipAddress.Length == 0 ? null : ipAddress,
            CreatedAt = DateTime.Now,
        };

        _db.ContactMessages.Add(row);
        await _db.SaveChangesAsync(cancellationToken);

        return OkData(new
        {
            id = row.Id,
            message = $"Thank you, {fullName}. Your message was received and stored.",
        });
    }
}
