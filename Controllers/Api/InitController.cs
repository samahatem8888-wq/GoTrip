using GoTrip.Data;
using GoTrip.Infrastructure;
using GoTrip.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/init.php
///
/// One call that every page makes when it loads: the destination catalogue, who
/// is logged in, and the saved places. It saves the pages from making three
/// separate requests. Was api/init.php.
/// </summary>
public class InitController : ApiControllerBase
{
    private readonly CatalogueService _catalogue;
    private readonly CurrentUserService _currentUser;
    private readonly GuestDataService _guest;
    private readonly TripService _trips;
    private readonly GoTripDbContext _db;

    public InitController(
        CatalogueService catalogue,
        CurrentUserService currentUser,
        GuestDataService guest,
        TripService trips,
        GoTripDbContext db)
    {
        _catalogue = catalogue;
        _currentUser = currentUser;
        _guest = guest;
        _trips = trips;
        _db = db;
    }

    [Route("api/init.php")]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var user = await _currentUser.GetAsync(cancellationToken);

        var favoriteIds = user is null
            ? _guest.Favorites()
            : await _db.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == user.Id)
                .OrderBy(f => f.CreatedAt)
                .Select(f => f.DestinationId)
                .ToListAsync(cancellationToken);

        var destinations = await _catalogue.GetDestinationsAsync(cancellationToken: cancellationToken);

        var tripsCount = user is null
            ? _guest.Trips().Count
            : (await _trips.ListAsync(user.Id, cancellationToken)).Count;

        return OkData(new
        {
            destinations,
            user,
            favorites = new { ids = favoriteIds },
            tripsCount,
        });
    }
}
