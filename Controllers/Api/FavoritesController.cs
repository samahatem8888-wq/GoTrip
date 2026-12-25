using GoTrip.Data;
using GoTrip.Data.Entities;
using GoTrip.Infrastructure;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET  api/favorites.php  -> the saved destination ids and the full cards
/// POST api/favorites.php  {"destination_id": "hurghada"}  -> adds or removes one
///
/// A logged-in user's favorites are rows in the favorites table. A visitor who
/// is not logged in gets the same feature through the session, and those ids
/// move into the account at login. Was api/favorites.php.
/// </summary>
public class FavoritesController : ApiControllerBase
{
    private readonly GoTripDbContext _db;
    private readonly CatalogueService _catalogue;
    private readonly CurrentUserService _currentUser;
    private readonly GuestDataService _guest;

    public FavoritesController(
        GoTripDbContext db,
        CatalogueService catalogue,
        CurrentUserService currentUser,
        GuestDataService guest)
    {
        _db = db;
        _catalogue = catalogue;
        _currentUser = currentUser;
        _guest = guest;
    }

    [Route("api/favorites.php")]
    public async Task<IActionResult> Handle(CancellationToken cancellationToken)
    {
        var user = await _currentUser.GetAsync(cancellationToken);

        if (HttpMethods.IsGet(Request.Method))
        {
            var saved = await FavoriteIdsAsync(user?.Id, cancellationToken);

            return OkData(new
            {
                ids = saved,
                destinations = await _catalogue.GetDestinationsAsync(ids: saved, cancellationToken: cancellationToken),
            });
        }

        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        var data = await RequestData.ReadAsync(Request);
        var destinationId = data.Field("destination_id");

        if (!GoTripValidator.IsValidSlug(destinationId))
        {
            return ValidationFail(new Dictionary<string, string>
            {
                ["destination_id"] = "The destination code is not valid.",
            });
        }

        var exists = await _db.Destinations.AnyAsync(d => d.Id == destinationId, cancellationToken);
        if (!exists)
        {
            return ValidationFail(new Dictionary<string, string>
            {
                ["destination_id"] = "This destination does not exist.",
            });
        }

        var current = await FavoriteIdsAsync(user?.Id, cancellationToken);
        var isSaved = current.Contains(destinationId, StringComparer.Ordinal);

        var action = data.Field("action");
        var shouldAdd = action switch
        {
            "add" => true,
            "remove" => false,
            _ => !isSaved,
        };

        if (user is not null)
        {
            var row = await _db.Favorites.FirstOrDefaultAsync(
                f => f.UserId == user.Id && f.DestinationId == destinationId,
                cancellationToken);

            if (shouldAdd && row is null)
            {
                _db.Favorites.Add(new Favorite
                {
                    UserId = user.Id,
                    DestinationId = destinationId,
                    CreatedAt = DateTime.Now,
                });

                await _db.SaveChangesAsync(cancellationToken);
            }
            else if (!shouldAdd && row is not null)
            {
                _db.Favorites.Remove(row);
                await _db.SaveChangesAsync(cancellationToken);
            }
        }
        else
        {
            var ids = _guest.Favorites();

            if (shouldAdd)
            {
                ids.Add(destinationId);
            }
            else
            {
                ids.RemoveAll(id => string.Equals(id, destinationId, StringComparison.Ordinal));
            }

            _guest.SaveFavorites(ids);
        }

        var updated = await FavoriteIdsAsync(user?.Id, cancellationToken);

        return OkData(new
        {
            ids = updated,
            destinations = await _catalogue.GetDestinationsAsync(ids: updated, cancellationToken: cancellationToken),
            added = shouldAdd,
        });
    }

    private async Task<List<string>> FavoriteIdsAsync(int? userId, CancellationToken cancellationToken)
    {
        if (userId is null)
        {
            return _guest.Favorites();
        }

        return await _db.Favorites
            .AsNoTracking()
            .Where(f => f.UserId == userId.Value)
            .OrderBy(f => f.CreatedAt)
            .Select(f => f.DestinationId)
            .ToListAsync(cancellationToken);
    }
}
