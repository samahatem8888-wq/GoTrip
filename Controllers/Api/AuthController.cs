using System.Globalization;
using System.Security.Claims;
using GoTrip.Data;
using GoTrip.Data.Entities;
using GoTrip.Infrastructure;
using GoTrip.Models;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers.Api;

/// <summary>
/// Registration, login, logout and "who am I".
///
/// The PHP version kept the user id in $_SESSION. This version signs the user in
/// with a cookie (ASP.NET Core cookie authentication), so the browser still only
/// holds a cookie and never the password. The password itself is stored as a
/// bcrypt hash, the same algorithm PHP's password_hash() used, so the demo
/// account already inside gotrip.sql still logs in.
///
/// Was api/auth/register.php, login.php, logout.php and me.php.
/// </summary>
public class AuthController : ApiControllerBase
{
    private const int BcryptWorkFactor = 12;

    private readonly GoTripDbContext _db;
    private readonly CurrentUserService _currentUser;
    private readonly GuestDataService _guest;

    public AuthController(GoTripDbContext db, CurrentUserService currentUser, GuestDataService guest)
    {
        _db = db;
        _currentUser = currentUser;
        _guest = guest;
    }

    [Route("api/auth/register.php")]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        var data = await RequestData.ReadAsync(Request);

        var fullName = data.Field("full_name");
        var email = data.Field("email").ToLowerInvariant();
        var phone = data.Field("phone");
        var password = data.Raw("password") ?? string.Empty;
        var confirm = data.Raw("password_confirm") ?? string.Empty;

        var errors = new Dictionary<string, string>();

        if (fullName.Length == 0)
        {
            errors["full_name"] = "Please write your full name.";
        }
        else if (!GoTripValidator.IsValidName(fullName))
        {
            errors["full_name"] = "Use 3-60 letters, spaces, apostrophes or hyphens.";
        }

        if (email.Length == 0)
        {
            errors["email"] = "Please write your email address.";
        }
        else if (!GoTripValidator.IsValidEmail(email))
        {
            errors["email"] = "Write a valid address such as name@example.com.";
        }

        if (phone.Length > 0 && !GoTripValidator.IsValidPhone(phone))
        {
            errors["phone"] = "Use 8-15 digits, with an optional + at the start.";
        }

        if (password.Length == 0)
        {
            errors["password"] = "Please choose a password.";
        }
        else if (!GoTripValidator.IsValidPassword(password))
        {
            errors["password"] = "At least 8 characters, with one letter and one number, and no spaces.";
        }

        if (confirm.Length == 0)
        {
            errors["password_confirm"] = "Please repeat your password.";
        }
        else if (!string.Equals(confirm, password, StringComparison.Ordinal))
        {
            errors["password_confirm"] = "The two passwords do not match.";
        }

        if (errors.Count == 0)
        {
            var taken = await _db.Users.AnyAsync(u => u.Email == email, cancellationToken);
            if (taken)
            {
                errors["email"] = "This email is already registered. Please log in instead.";
            }
        }

        if (errors.Count > 0)
        {
            return ValidationFail(errors);
        }

        var user = new AppUser
        {
            FullName = fullName,
            Email = email,
            Phone = phone.Length == 0 ? null : phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, BcryptWorkFactor),
            CreatedAt = DateTime.Now,
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        await SignInAsync(user);

        /* Move anything saved before registering into the new account. */
        await _guest.MergeIntoAccountAsync(user.Id, cancellationToken);

        return OkData(new
        {
            user = ToDto(user),
            message = $"Welcome to GoTrip, {fullName}. Your account is ready.",
        });
    }

    [Route("api/auth/login.php")]
    public async Task<IActionResult> Login(CancellationToken cancellationToken)
    {
        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        var data = await RequestData.ReadAsync(Request);

        var email = data.Field("email").ToLowerInvariant();
        var password = data.Raw("password") ?? string.Empty;

        var errors = new Dictionary<string, string>();

        if (email.Length == 0)
        {
            errors["email"] = "Please write your email address.";
        }
        else if (!GoTripValidator.IsValidEmail(email))
        {
            errors["email"] = "Write a valid address such as name@example.com.";
        }

        if (password.Length == 0)
        {
            errors["password"] = "Please write your password.";
        }
        else if (password.Length > 72)
        {
            errors["password"] = "That password is too long.";
        }

        if (errors.Count > 0)
        {
            return ValidationFail(errors);
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return Fail("Email or password is not correct.", StatusCodes.Status401Unauthorized,
                new Dictionary<string, string> { ["password"] = "Email or password is not correct." });
        }

        await SignInAsync(user);

        await _guest.MergeIntoAccountAsync(user.Id, cancellationToken);

        return OkData(new
        {
            user = ToDto(user),
            message = "Welcome back.",
        });
    }

    [Route("api/auth/logout.php")]
    public async Task<IActionResult> Logout()
    {
        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return OkData(new { message = "You are logged out." });
    }

    [Route("api/auth/me.php")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        return OkData(new { user = await _currentUser.GetAsync(cancellationToken) });
    }

    private async Task SignInAsync(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
            });
    }

    private static UserDto ToDto(AppUser user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        CreatedAt = user.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
    };
}
