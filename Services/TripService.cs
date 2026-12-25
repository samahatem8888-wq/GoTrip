using System.Globalization;
using GoTrip.Data;
using GoTrip.Data.Entities;
using GoTrip.Infrastructure;
using GoTrip.Models;
using GoTrip.Validation;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Services;

/// <summary>
/// The C# copy of api/lib/trips.php.
///
/// The browser sends what the user chose. The server checks every value with a
/// regular expression, checks that the flight, the hotel and the activities
/// really belong to the chosen destination, and calculates the total from the
/// database prices. The total the browser shows is never trusted.
/// </summary>
public class TripService
{
    private readonly GoTripDbContext _db;
    private readonly CatalogueService _catalogue;

    public TripService(GoTripDbContext db, CatalogueService catalogue)
    {
        _db = db;
        _catalogue = catalogue;
    }

    /// <summary>
    /// Validate a trip payload. The returned dictionary is empty when
    /// everything is valid; the payload then holds only the checked values.
    /// </summary>
    public async Task<(Dictionary<string, string> Errors, TripPayload Payload)> ValidateAsync(
        RequestData data,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();
        var clean = new TripPayload();

        /* --- destination ---------------------------------------------------- */
        var destinationId = data.Field("destination_id");
        if (destinationId.Length == 0)
        {
            errors["destination_id"] = "Choose a destination first.";
        }
        else if (!GoTripValidator.IsValidSlug(destinationId))
        {
            errors["destination_id"] = "The destination code is not valid.";
        }
        else if (!await _db.Destinations.AnyAsync(d => d.Id == destinationId, cancellationToken))
        {
            errors["destination_id"] = "This destination does not exist.";
        }
        else
        {
            clean.DestinationId = destinationId;
        }

        /* --- flight --------------------------------------------------------- */
        var flightId = data.Field("flight_id");
        if (flightId.Length == 0)
        {
            errors["flight_id"] = "Choose a flight for this trip.";
        }
        else if (!GoTripValidator.IsValidSlug(flightId))
        {
            errors["flight_id"] = "The flight code is not valid.";
        }
        else if (clean.DestinationId.Length > 0)
        {
            var belongs = await _db.Flights.AnyAsync(f => f.Id == flightId && f.DestinationId == clean.DestinationId, cancellationToken);
            if (!belongs)
            {
                errors["flight_id"] = "That flight does not fly to the chosen destination.";
            }
            else
            {
                clean.FlightId = flightId;
            }
        }

        /* --- hotel ---------------------------------------------------------- */
        var hotelId = data.Field("hotel_id");
        if (hotelId.Length == 0)
        {
            errors["hotel_id"] = "Choose a hotel for this trip.";
        }
        else if (!GoTripValidator.IsValidSlug(hotelId))
        {
            errors["hotel_id"] = "The hotel code is not valid.";
        }
        else if (clean.DestinationId.Length > 0)
        {
            var belongs = await _db.Hotels.AnyAsync(h => h.Id == hotelId && h.DestinationId == clean.DestinationId, cancellationToken);
            if (!belongs)
            {
                errors["hotel_id"] = "That hotel is not in the chosen destination.";
            }
            else
            {
                clean.HotelId = hotelId;
            }
        }

        /* --- date ----------------------------------------------------------- */
        var tripDate = data.Field("trip_date");
        if (tripDate.Length == 0)
        {
            errors["trip_date"] = "Choose your departure date.";
        }
        else if (!GoTripValidator.IsValidDate(tripDate))
        {
            errors["trip_date"] = "Use a real date in the form YYYY-MM-DD.";
        }
        else if (DateTime.TryParseExact(tripDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate)
                 && parsedDate.Date < DateTime.Today)
        {
            errors["trip_date"] = "The departure date cannot be in the past.";
        }
        else
        {
            clean.TripDate = tripDate;
        }

        /* --- days and travelers --------------------------------------------- */
        var days = data.Field("days");
        if (days.Length == 0)
        {
            errors["days"] = "Choose how many days the trip lasts.";
        }
        else if (!GoTripValidator.IsValidDays(days))
        {
            errors["days"] = "The trip must be between 2 and 14 days.";
        }
        else
        {
            clean.Days = int.Parse(days, CultureInfo.InvariantCulture);
        }

        var travelers = data.Field("travelers");
        if (travelers.Length == 0)
        {
            errors["travelers"] = "Choose how many people are travelling.";
        }
        else if (!GoTripValidator.IsValidTravelers(travelers))
        {
            errors["travelers"] = "Travelers must be between 1 and 6.";
        }
        else
        {
            clean.Travelers = int.Parse(travelers, CultureInfo.InvariantCulture);
        }

        /* --- activities ------------------------------------------------------ */
        var (activitiesPresent, activitiesAreObject, activitiesByDay) = data.Activities();
        if (activitiesPresent && !activitiesAreObject)
        {
            errors["activities"] = "The activity list is not valid.";
        }

        if (clean.DestinationId.Length > 0 && activitiesAreObject)
        {
            var allowed = await _db.Activities
                .Where(a => a.DestinationId == clean.DestinationId)
                .Select(a => a.Id)
                .ToListAsync(cancellationToken);

            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var (dayKey, activityIds) in activitiesByDay)
            {
                if (!GoTripValidator.IsValidDayNumber(dayKey)
                    || (clean.Days > 0 && int.Parse(dayKey, CultureInfo.InvariantCulture) > clean.Days))
                {
                    errors["activities"] = "An activity was assigned to a day that is not part of this trip.";
                    continue;
                }

                var day = int.Parse(dayKey, CultureInfo.InvariantCulture);

                foreach (var rawId in activityIds)
                {
                    var activityId = (rawId ?? string.Empty).Trim();

                    if (!GoTripValidator.IsValidSlug(activityId) || !allowed.Contains(activityId))
                    {
                        errors["activities"] = "One of the chosen activities does not belong to this destination.";
                        continue;
                    }

                    if (!seen.Add(activityId))
                    {
                        errors["activities"] = "The same activity cannot be added twice.";
                        continue;
                    }

                    if (!clean.Activities.TryGetValue(day, out var list))
                    {
                        list = new List<string>();
                        clean.Activities[day] = list;
                    }

                    list.Add(activityId);
                }
            }
        }

        return (errors, clean);
    }

    /// <summary>Work out the trip total from the database prices.</summary>
    public async Task<decimal> TotalAsync(TripPayload payload, CancellationToken cancellationToken = default)
    {
        decimal total = 0m;

        if (!string.IsNullOrEmpty(payload.FlightId))
        {
            var price = await _db.Flights
                .Where(f => f.Id == payload.FlightId)
                .Select(f => (decimal?)f.Price)
                .FirstOrDefaultAsync(cancellationToken) ?? 0m;

            total += price * payload.Travelers;
        }

        if (!string.IsNullOrEmpty(payload.HotelId))
        {
            var price = await _db.Hotels
                .Where(h => h.Id == payload.HotelId)
                .Select(h => (decimal?)h.Price)
                .FirstOrDefaultAsync(cancellationToken) ?? 0m;

            total += price * payload.Days;
        }

        var activityIds = payload.Activities.Values.SelectMany(ids => ids).ToList();
        if (activityIds.Count > 0)
        {
            total += await _db.Activities
                .Where(a => activityIds.Contains(a.Id))
                .SumAsync(a => a.Price, cancellationToken);
        }

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Insert a trip and its activities inside one transaction.</summary>
    public async Task<int> InsertAsync(int userId, TripPayload payload, CancellationToken cancellationToken = default)
    {
        var total = await TotalAsync(payload, cancellationToken);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var trip = new Trip
            {
                UserId = userId,
                DestinationId = payload.DestinationId,
                FlightId = string.IsNullOrEmpty(payload.FlightId) ? null : payload.FlightId,
                HotelId = string.IsNullOrEmpty(payload.HotelId) ? null : payload.HotelId,
                TripDate = DateTime.ParseExact(payload.TripDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Days = (byte)payload.Days,
                Travelers = (byte)payload.Travelers,
                Total = total,
                CreatedAt = DateTime.Now,
            };

            _db.Trips.Add(trip);
            await _db.SaveChangesAsync(cancellationToken);

            foreach (var day in payload.Activities.Keys.OrderBy(day => day))
            {
                var position = 0;
                foreach (var activityId in payload.Activities[day])
                {
                    _db.TripActivities.Add(new TripActivity
                    {
                        TripId = trip.Id,
                        DayNumber = (byte)day,
                        ActivityId = activityId,
                        Position = (byte)position,
                    });

                    position++;
                }
            }

            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return trip.Id;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>
    /// Change the length and the number of travellers of a saved trip, and store
    /// the recalculated total. This is the UPDATE of the project's CRUD: the row
    /// is loaded with the user id in the WHERE clause, changed in memory and
    /// written back with one UPDATE statement.
    /// </summary>
    public async Task<Trip?> UpdateAsync(int tripId, int userId, int days, int travelers, CancellationToken cancellationToken = default)
    {
        var trip = await _db.Trips.FirstOrDefaultAsync(t => t.Id == tripId && t.UserId == userId, cancellationToken);

        if (trip is null)
        {
            return null;
        }

        var activities = await ActivitiesAsync(tripId, cancellationToken);

        var payload = new TripPayload
        {
            DestinationId = trip.DestinationId,
            FlightId = trip.FlightId,
            HotelId = trip.HotelId,
            TripDate = trip.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Days = days,
            Travelers = travelers,
            Activities = activities.ToDictionary(
                pair => int.Parse(pair.Key, CultureInfo.InvariantCulture),
                pair => pair.Value),
        };

        trip.Days = (byte)days;
        trip.Travelers = (byte)travelers;
        trip.Total = await TotalAsync(payload, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);

        return trip;
    }

    /// <summary>The last day number that has an activity, or 0 when there is none.</summary>
    public async Task<int> MaxActivityDayAsync(int tripId, CancellationToken cancellationToken = default)
    {
        /* Max over a nullable column: MySQL returns NULL for a trip with no
           activities, which becomes 0 here. */
        var lastDay = await _db.TripActivities
            .Where(a => a.TripId == tripId)
            .MaxAsync(a => (int?)a.DayNumber, cancellationToken);

        return lastDay ?? 0;
    }

    /// <summary>Read one saved trip, but only if it belongs to this user.</summary>
    public async Task<Trip?> FindAsync(int tripId, int userId, CancellationToken cancellationToken = default)
    {
        return await _db.Trips
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tripId && t.UserId == userId, cancellationToken);
    }

    /// <summary>Every trip saved by one user, newest first.</summary>
    public async Task<List<Trip>> ListAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _db.Trips
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);
    }

    /// <summary>The day-by-day activity ids of one trip, keyed by day number.</summary>
    public async Task<Dictionary<string, List<string>>> ActivitiesAsync(int tripId, CancellationToken cancellationToken = default)
    {
        var rows = await _db.TripActivities
            .AsNoTracking()
            .Where(a => a.TripId == tripId)
            .OrderBy(a => a.DayNumber)
            .ThenBy(a => a.Position)
            .Select(a => new { a.DayNumber, a.ActivityId })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var row in rows)
        {
            var key = row.DayNumber.ToString(CultureInfo.InvariantCulture);

            if (!result.TryGetValue(key, out var list))
            {
                list = new List<string>();
                result[key] = list;
            }

            list.Add(row.ActivityId);
        }

        return result;
    }

    /// <summary>Turn a stored trip into the JSON shape the pages use.</summary>
    public async Task<TripApiDto> ToApiObjectAsync(Trip trip, CancellationToken cancellationToken = default)
    {
        return new TripApiDto
        {
            Id = trip.Id,
            DestinationId = trip.DestinationId,
            Date = trip.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Days = trip.Days,
            Travelers = trip.Travelers,
            Total = trip.Total,
            CreatedAt = trip.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            IsGuest = false,
            Destination = await _catalogue.GetDestinationDetailAsync(trip.DestinationId, cancellationToken),
            Flight = string.IsNullOrEmpty(trip.FlightId) ? null : await _catalogue.GetFlightAsync(trip.FlightId, cancellationToken),
            Hotel = string.IsNullOrEmpty(trip.HotelId) ? null : await _catalogue.GetHotelAsync(trip.HotelId, cancellationToken),
            Activities = await ActivitiesAsync(trip.Id, cancellationToken),
        };
    }

    /// <summary>The same JSON shape for a trip a visitor built before logging in.</summary>
    public async Task<TripApiDto> ToApiObjectAsync(int guestId, GuestTrip guestTrip, CancellationToken cancellationToken = default)
    {
        var payload = guestTrip.Payload;

        return new TripApiDto
        {
            Id = guestId,
            DestinationId = payload.DestinationId,
            Date = payload.TripDate,
            Days = payload.Days,
            Travelers = payload.Travelers,
            Total = guestTrip.Total,
            CreatedAt = guestTrip.CreatedAt,
            IsGuest = true,
            Destination = await _catalogue.GetDestinationDetailAsync(payload.DestinationId, cancellationToken),
            Flight = string.IsNullOrEmpty(payload.FlightId) ? null : await _catalogue.GetFlightAsync(payload.FlightId, cancellationToken),
            Hotel = string.IsNullOrEmpty(payload.HotelId) ? null : await _catalogue.GetHotelAsync(payload.HotelId, cancellationToken),
            Activities = payload.Activities.ToDictionary(
                pair => pair.Key.ToString(CultureInfo.InvariantCulture),
                pair => pair.Value,
                StringComparer.Ordinal),
        };
    }
}
