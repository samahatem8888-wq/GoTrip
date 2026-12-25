using GoTrip.Infrastructure;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/hotels.php?destination=Hurghada&amp;sort=price|rating  -> the hotel list
/// GET api/hotel.php?id=hurghada-hotel-1                        -> one hotel
/// </summary>
public class HotelsController : ApiControllerBase
{
    private readonly CatalogueService _catalogue;

    public HotelsController(CatalogueService catalogue)
    {
        _catalogue = catalogue;
    }

    [Route("api/hotels.php")]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var destination = Request.Query["destination"].ToString().Trim();
        var sort = Request.Query["sort"].ToString().Trim();

        if (sort is not ("price" or "rating"))
        {
            sort = "price";
        }

        var hotels = await _catalogue.GetHotelsAsync(destination, sort, cancellationToken);

        return OkData(new
        {
            hotels,
            count = hotels.Count,
            sort,
        });
    }

    [Route("api/hotel.php")]
    public async Task<IActionResult> Detail(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var id = Request.Query["id"].ToString().Trim();

        if (!GoTripValidator.IsValidSlug(id))
        {
            return Fail("The hotel code is not valid.", StatusCodes.Status400BadRequest,
                new Dictionary<string, string> { ["id"] = "Use a hotel code such as hurghada-hotel-1." });
        }

        var hotel = await _catalogue.GetHotelAsync(id, cancellationToken);

        if (hotel is null)
        {
            return Fail("Hotel not found.", StatusCodes.Status404NotFound);
        }

        return OkData(new { hotel });
    }
}
