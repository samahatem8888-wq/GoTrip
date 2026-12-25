using System.Globalization;
using System.Security.Claims;
using GoTrip.Data;
using GoTrip.Models;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Services;

/// <summary>
/// The C# copy of current_user() in api/lib/auth.php.
///
/// The PHP version kept the user id in $_SESSION. Here the id is inside the
/// encrypted authentication cookie that ASP.NET Core writes at login, so the
/// browser still only holds a cookie and never the password. The user is then
/// read from MySQL on every request, so a deleted account stops being logged in
/// immediately, exactly like the PHP version.
/// </summary>
public class CurrentUserService
{
    private readonly GoTripDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(GoTripDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<UserDto?> GetAsync(CancellationToken cancellationToken = default)
    {
        var principal = _httpContextAccessor.HttpContext?.User;
        var idClaim = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idClaim, NumberStyles.Integer, CultureInfo.InvariantCulture, out var userId))
        {
            return null;
        }

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            CreatedAt = user.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        };
    }
}
