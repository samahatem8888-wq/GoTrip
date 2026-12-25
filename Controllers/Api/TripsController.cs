using GoTrip.Data;
using GoTrip.Infrastructure;
using GoTrip.Models;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET  api/trips.php          -> every saved trip of the logged-in user
/// GET  api/trips.php?id=3     -> one trip with its full itinerary
/// POST api/trips.php          -> save a new trip from the planner
/// POST api/trips.php {"action": "delete", "id": 3}
///
/// The total is recalculated in TripService from the database prices, so a trip
/// saved with a changed price in the browser cannot store a false total.
/// Was api/trips.php.
/// </summary>
public class TripsController : ApiControllerBase
{
    private readonly GoTripDbContext _db;
    private readonly TripService _trips;
    private readonly CurrentUserService _currentUser;
    private readonly GuestDataService _guest;

    public TripsController(
        GoTripDbContext db,
        TripService trips,
        CurrentUserService currentUser,
        GuestDataService guest)
    {
        _db = db;
        _trips = trips;
        _currentUser = currentUser;
        _guest = guest;
    }

    [Route("api/trips.php")]
    public async Task<IActionResult> Handle(CancellationToken cancellationToken)
    {
        var user = await _currentUser.GetAsync(cancellationToken);

        if (HttpMethods.IsGet(Request.Method))
        {
            return await ReadAsync(user?.Id, cancellationToken);
        }

        if (RequireMethod("POST") is { } blocked)
        {
            return blocked;
        }

        var data = await RequestData.ReadAsync(Request);

        if (data.Field("action") == "delete")
        {
            return await DeleteAsync(user?.Id, data, cancellationToken);
        }

        if (data.Field("action") == "update")
        {
            return await UpdateAsync(user, data, cancellationToken);
        }

        return await SaveAsync(user?.Id, data, cancellationToken);
    }

    private async Task<IActionResult> ReadAsync(int? userId, CancellationToken cancellationToken)
    {
        if (Request.Query.ContainsKey("id"))
        {
            var rawId = Request.Query["id"].ToString().Trim();

            if (!GoTripValidator.IsValidTripId(rawId))
            {
                return Fail("The trip id is not valid.", StatusCodes.Status400BadRequest,
                    new Dictionary<string, string> { ["id"] = "The trip id must be a number." });
            }

            var tripId = int.Parse(rawId);

            if (userId is not null)
            {
                var trip = await _trips.FindAsync(tripId, userId.Value, cancellationToken);

                return trip is null
                    ? Fail("Trip not found.", StatusCodes.Status404NotFound)
                    : OkData(new { trip = await _trips.ToApiObjectAsync(trip, cancellationToken) });
            }

            var guestTrips = _guest.Trips();
            var guestTrip = tripId >= 1 && tripId <= guestTrips.Count ? guestTrips[tripId - 1] : null;

            return guestTrip is null
                ? Fail("Trip not found.", StatusCodes.Status404NotFound)
                : OkData(new { trip = await _trips.ToApiObjectAsync(tripId, guestTrip, cancellationToken) });
        }

        if (userId is not null)
        {
            var trips = await _trips.ListAsync(userId.Value, cancellationToken);
            var objects = new List<TripApiDto>();

            foreach (var trip in trips)
            {
                objects.Add(await _trips.ToApiObjectAsync(trip, cancellationToken));
            }

            return OkData(new { trips = objects, count = objects.Count, guest = false });
        }

        var guestRows = _guest.Trips();
        var guestObjects = new List<TripApiDto>();

        for (var index = 0; index < guestRows.Count; index++)
        {
            guestObjects.Add(await _trips.ToApiObjectAsync(index + 1, guestRows[index], cancellationToken));
        }

        return OkData(new { trips = guestObjects, count = guestObjects.Count, guest = true });
    }

    /// <summary>
    /// POST api/trips.php {"action": "update", "id": 3, "days": "6", "travelers": "3"}
    ///
    /// Changes the length and the number of travellers of an existing trip and
    /// recalculates the total from the database prices. The same regular
    /// expressions and the same messages as when the trip was created are used,
    /// and the row is only found through "id = ? AND user_id = ?", so nobody can
    /// change another user's trip.
    /// </summary>
    private async Task<IActionResult> UpdateAsync(UserDto? user, RequestData data, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string>();

        var rawId = data.Field("id");
        if (!GoTripValidator.IsValidTripId(rawId))
        {
            errors["id"] = "The trip id must be a number.";
        }

        var daysText = data.Field("days");
        if (daysText.Length == 0)
        {
            errors["days"] = "Choose how many days the trip lasts.";
        }
        else if (!GoTripValidator.IsValidDays(daysText))
        {
            errors["days"] = "The trip must be between 2 and 14 days.";
        }

        var travelersText = data.Field("travelers");
        if (travelersText.Length == 0)
        {
            errors["travelers"] = "Choose how many people are travelling.";
        }
        else if (!GoTripValidator.IsValidTravelers(travelersText))
        {
            errors["travelers"] = "Travelers must be between 1 and 6.";
        }

        if (errors.Count > 0)
        {
            return ValidationFail(errors);
        }

        var tripId = int.Parse(rawId);
        var days = int.Parse(daysText);
        var travelers = int.Parse(travelersText);

        /* A visitor's trip lives in the session, keyed by its position in the list. */
        if (user is null)
        {
            var guestTrips = _guest.Trips();

            if (tripId < 1 || tripId > guestTrips.Count)
            {
                return Fail("Trip not found.", StatusCodes.Status404NotFound);
            }

            var entry = guestTrips[tripId - 1];
            var lastDay = entry.Payload.Activities.Count == 0 ? 0 : entry.Payload.Activities.Keys.Max();

            if (lastDay > days)
            {
                return ValidationFail(new Dictionary<string, string>
                {
                    ["days"] = $"This trip has activities on day {lastDay}. Remove them before shortening the trip to {days} days.",
                });
            }

            entry.Payload.Days = days;
            entry.Payload.Travelers = travelers;
            entry.Total = await _trips.TotalAsync(entry.Payload, cancellationToken);

            _guest.SaveTrips(guestTrips);

            return OkData(new
            {
                updated = true,
                trip = await _trips.ToApiObjectAsync(tripId, entry, cancellationToken),
            });
        }

        var existing = await _trips.FindAsync(tripId, user.Id, cancellationToken);
        if (existing is null)
        {
            return Fail("Trip not found.", StatusCodes.Status404NotFound);
        }

        var lastActivityDay = await _trips.MaxActivityDayAsync(tripId, cancellationToken);
        if (lastActivityDay > days)
        {
            return ValidationFail(new Dictionary<string, string>
            {
                ["days"] = $"This trip has activities on day {lastActivityDay}. Remove them before shortening the trip to {days} days.",
            });
        }

        var updated = await _trips.UpdateAsync(tripId, user.Id, days, travelers, cancellationToken);
        if (updated is null)
        {
            return Fail("Trip not found.", StatusCodes.Status404NotFound);
        }

        return OkData(new
        {
            updated = true,
            trip = await _trips.ToApiObjectAsync(updated, cancellationToken),
        });
    }

    private async Task<IActionResult> DeleteAsync(int? userId, RequestData data, CancellationToken cancellationToken)
    {
        var rawId = data.Field("id");

        if (!GoTripValidator.IsValidTripId(rawId))
        {
            return ValidationFail(new Dictionary<string, string> { ["id"] = "The trip id must be a number." });
        }

        var tripId = int.Parse(rawId);

        if (userId is not null)
        {
            /* The user id is part of the WHERE clause, so one user cannot delete
               another user's trip. */
            var deleted = await _db.Trips
                .Where(t => t.Id == tripId && t.UserId == userId.Value)
                .ExecuteDeleteAsync(cancellationToken);

            return deleted == 0
                ? Fail("Trip not found.", StatusCodes.Status404NotFound)
                : OkData(new { deleted = true });
        }

        var guestTrips = _guest.Trips();

        if (tripId < 1 || tripId > guestTrips.Count)
        {
            return Fail("Trip not found.", StatusCodes.Status404NotFound);
        }

        guestTrips.RemoveAt(tripId - 1);
        _guest.SaveTrips(guestTrips);

        return OkData(new { deleted = true });
    }

    private async Task<IActionResult> SaveAsync(int? userId, RequestData data, CancellationToken cancellationToken)
    {
        var (errors, payload) = await _trips.ValidateAsync(data, cancellationToken);

        if (errors.Count > 0)
        {
            return ValidationFail(errors);
        }

        if (userId is not null)
        {
            var tripId = await _trips.InsertAsync(userId.Value, payload, cancellationToken);
            var trip = await _trips.FindAsync(tripId, userId.Value, cancellationToken);

            return OkData(new
            {
                id = tripId,
                trip = await _trips.ToApiObjectAsync(trip!, cancellationToken),
                guest = false,
            });
        }

        var total = await _trips.TotalAsync(payload, cancellationToken);

        var guestTrips = _guest.Trips();
        guestTrips.Add(new GuestTrip
        {
            Payload = payload,
            Total = total,
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
        });

        _guest.SaveTrips(guestTrips);

        var saved = guestTrips[^1];

        return OkData(new
        {
            id = guestTrips.Count,
            trip = await _trips.ToApiObjectAsync(guestTrips.Count, saved, cancellationToken),
            guest = true,
        });
    }
}
