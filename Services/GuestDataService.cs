using System.Text.Json;
using GoTrip.Data;
using GoTrip.Data.Entities;
using GoTrip.Models;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Services;

/// <summary>
/// The C# copy of guest_favorites(), guest_trips() and merge_guest_data() in
/// api/lib/auth.php.
///
/// A visitor who is not logged in can still save places and build a trip: the
/// PHP version kept them in $_SESSION, this version keeps them in the ASP.NET
/// Core session. When the visitor registers or logs in, MergeIntoAccountAsync
/// moves that data into the new account.
/// </summary>
public class GuestDataService
{
    private const string FavoritesKey = "guest_favorites";
    private const string TripsKey = "guest_trips";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GoTripDbContext _db;
    private readonly TripService _trips;

    public GuestDataService(IHttpContextAccessor httpContextAccessor, GoTripDbContext db, TripService trips)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
        _trips = trips;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public List<string> Favorites()
    {
        var raw = Session.GetString(FavoritesKey);
        if (string.IsNullOrEmpty(raw))
        {
            return new List<string>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(raw) ?? new List<string>();
        }
        catch (JsonException)
        {
            return new List<string>();
        }
    }

    public void SaveFavorites(IEnumerable<string> destinationIds)
    {
        var ids = destinationIds.Distinct(StringComparer.Ordinal).ToList();
        Session.SetString(FavoritesKey, JsonSerializer.Serialize(ids));
    }

    public List<GuestTrip> Trips()
    {
        var raw = Session.GetString(TripsKey);
        if (string.IsNullOrEmpty(raw))
        {
            return new List<GuestTrip>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<GuestTrip>>(raw) ?? new List<GuestTrip>();
        }
        catch (JsonException)
        {
            return new List<GuestTrip>();
        }
    }

    public void SaveTrips(IEnumerable<GuestTrip> trips)
    {
        Session.SetString(TripsKey, JsonSerializer.Serialize(trips.ToList()));
    }

    /// <summary>Move the saved places and the saved trips into the account.</summary>
    public async Task MergeIntoAccountAsync(int userId, CancellationToken cancellationToken = default)
    {
        foreach (var destinationId in Favorites())
        {
            var destinationExists = await _db.Destinations.AnyAsync(d => d.Id == destinationId, cancellationToken);
            if (!destinationExists)
            {
                continue;
            }

            var alreadySaved = await _db.Favorites.AnyAsync(
                f => f.UserId == userId && f.DestinationId == destinationId,
                cancellationToken);

            if (!alreadySaved)
            {
                _db.Favorites.Add(new Favorite
                {
                    UserId = userId,
                    DestinationId = destinationId,
                    CreatedAt = DateTime.Now,
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        Session.Remove(FavoritesKey);

        foreach (var entry in Trips())
        {
            await _trips.InsertAsync(userId, entry.Payload, cancellationToken);
        }

        Session.Remove(TripsKey);
    }
}
