using GoTrip.Data;
using GoTrip.Models;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Services;

/// <summary>
/// The C# copy of api/lib/catalogue.php: every query that reads the catalogue
/// lives here, so the controllers stay short.
///
/// Where the PHP version used GROUP_CONCAT(... SEPARATOR '||') to build the
/// highlight and feature lists, this version projects a normal collection and
/// Entity Framework turns it into the matching SQL, so the JSON the pages
/// receive is the same list of strings.
/// </summary>
public class CatalogueService
{
    private readonly GoTripDbContext _db;

    public CatalogueService(GoTripDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// The destination list, with the search box and the two filters applied by
    /// MySQL. The search looks at the name, country, region, travel style,
    /// budget and the highlight list, exactly like the PHP version did.
    /// </summary>
    public async Task<List<DestinationDto>> GetDestinationsAsync(
        string? search = null,
        string? travelType = null,
        string? budget = null,
        IReadOnlyCollection<string>? ids = null,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Destinations.AsNoTracking().AsQueryable();

        var term = (search ?? string.Empty).Trim();
        if (term.Length > 0)
        {
            var like = "%" + term + "%";

            query = query.Where(d =>
                EF.Functions.Like(d.Name, like) ||
                EF.Functions.Like(d.Country, like) ||
                EF.Functions.Like(d.Region, like) ||
                EF.Functions.Like(d.TravelType, like) ||
                EF.Functions.Like(d.Budget, like) ||
                _db.DestinationHighlights.Any(h => h.DestinationId == d.Id && EF.Functions.Like(h.Highlight, like)));
        }

        var style = (travelType ?? string.Empty).Trim();
        if (style.Length > 0)
        {
            query = query.Where(d => d.TravelType == style);
        }

        var priceBand = (budget ?? string.Empty).Trim();
        if (priceBand.Length > 0)
        {
            query = query.Where(d => d.Budget == priceBand);
        }

        if (ids is not null)
        {
            if (ids.Count == 0)
            {
                return new List<DestinationDto>();
            }

            var wanted = ids.ToArray();
            query = query.Where(d => wanted.Contains(d.Id));
        }

        return await query
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Name)
            .Select(d => new DestinationDto
            {
                Id = d.Id,
                Name = d.Name,
                Country = d.Country,
                Region = d.Region,
                Type = d.TravelType,
                Budget = d.Budget,
                DailyBudget = d.DailyBudget,
                Image = d.Image,
                Description = d.Description,
                Highlights = d.Highlights
                    .OrderBy(h => h.Position)
                    .Where(h => h.Highlight != string.Empty)
                    .Select(h => h.Highlight)
                    .ToList(),
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>One destination, including its activity list.</summary>
    public async Task<DestinationDetailDto?> GetDestinationDetailAsync(string id, CancellationToken cancellationToken = default)
    {
        var destination = (await GetDestinationsAsync(ids: new[] { id }, cancellationToken: cancellationToken)).FirstOrDefault();
        if (destination is null)
        {
            return null;
        }

        var activities = await _db.Activities
            .AsNoTracking()
            .Where(a => a.DestinationId == id)
            .OrderBy(a => a.Id)
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Name = a.Name,
                Category = a.Category,
                Duration = a.Duration,
                Price = a.Price,
                Description = a.Description,
                Image = a.Image,
            })
            .ToListAsync(cancellationToken);

        return new DestinationDetailDto
        {
            Id = destination.Id,
            Name = destination.Name,
            Country = destination.Country,
            Region = destination.Region,
            Type = destination.Type,
            Budget = destination.Budget,
            DailyBudget = destination.DailyBudget,
            Image = destination.Image,
            Description = destination.Description,
            Highlights = destination.Highlights,
            Activities = activities,
        };
    }

    /// <summary>Hotels, optionally for one destination, sorted by price or rating.</summary>
    public async Task<List<HotelDto>> GetHotelsAsync(string? destination = null, string sort = "price", CancellationToken cancellationToken = default)
    {
        var query = _db.Hotels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var wanted = destination.Trim();
            query = query.Where(h => h.DestinationId == wanted || h.City == wanted);
        }

        query = sort == "rating"
            ? query.OrderByDescending(h => h.Rating).ThenBy(h => h.Price)
            : query.OrderBy(h => h.Price).ThenByDescending(h => h.Rating);

        return await query
            .Select(h => new HotelDto
            {
                Id = h.Id,
                Name = h.Name,
                City = h.City,
                Stars = h.Stars,
                Price = h.Price,
                Rating = h.Rating,
                Tag = h.Tag,
                Image = h.Image,
                Features = h.Features
                    .OrderBy(f => f.Position)
                    .Where(f => f.Feature != string.Empty)
                    .Select(f => f.Feature)
                    .ToList(),
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<HotelDto?> GetHotelAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _db.Hotels
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HotelDto
            {
                Id = h.Id,
                Name = h.Name,
                City = h.City,
                Stars = h.Stars,
                Price = h.Price,
                Rating = h.Rating,
                Tag = h.Tag,
                Image = h.Image,
                Features = h.Features
                    .OrderBy(f => f.Position)
                    .Where(f => f.Feature != string.Empty)
                    .Select(f => f.Feature)
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>Flights, optionally for one destination, sorted by price or departure time.</summary>
    public async Task<List<FlightDto>> GetFlightsAsync(string? destination = null, string sort = "price", CancellationToken cancellationToken = default)
    {
        var query = _db.Flights.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var wanted = destination.Trim();
            query = query.Where(f => f.DestinationId == wanted || f.ToCity == wanted);
        }

        query = sort == "time"
            ? query.OrderBy(f => f.Depart).ThenBy(f => f.Price)
            : query.OrderBy(f => f.Price);

        return await query.Select(f => new FlightDto
        {
            Id = f.Id,
            Airline = f.Airline,
            Code = f.Code,
            From = f.FromCity,
            From_ = f.FromCity,
            To = f.ToCity,
            Depart = f.Depart,
            Arrive = f.Arrive,
            Duration = f.Duration,
            Stops = f.Stops,
            Price = f.Price,
            Image = f.Image,
        }).ToListAsync(cancellationToken);
    }

    public async Task<FlightDto?> GetFlightAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _db.Flights
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new FlightDto
            {
                Id = f.Id,
                Airline = f.Airline,
                Code = f.Code,
                From = f.FromCity,
                From_ = f.FromCity,
                To = f.ToCity,
                Depart = f.Depart,
                Arrive = f.Arrive,
                Duration = f.Duration,
                Stops = f.Stops,
                Price = f.Price,
                Image = f.Image,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
