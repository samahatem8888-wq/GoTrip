using GoTrip.Infrastructure;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/trip-plan.php?destination=hurghada
///
/// Everything the planner needs for one destination: the destination itself,
/// its activities, and the flights and hotels that belong to it. One request
/// instead of four.
/// </summary>
public class TripPlanController : ApiControllerBase
{
    private readonly CatalogueService _catalogue;

    public TripPlanController(CatalogueService catalogue)
    {
        _catalogue = catalogue;
    }

    [Route("api/trip-plan.php")]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var destinationId = Request.Query["destination"].ToString().Trim();

        if (!GoTripValidator.IsValidSlug(destinationId))
        {
            return Fail("The destination code is not valid.", StatusCodes.Status400BadRequest,
                new Dictionary<string, string> { ["destination"] = "Use a destination code such as hurghada." });
        }

        var destination = await _catalogue.GetDestinationDetailAsync(destinationId, cancellationToken);

        if (destination is null)
        {
            return Fail("Destination not found.", StatusCodes.Status404NotFound);
        }

        return OkData(new
        {
            destination,
            flights = await _catalogue.GetFlightsAsync(destinationId, "price", cancellationToken),
            hotels = await _catalogue.GetHotelsAsync(destinationId, "price", cancellationToken),
        });
    }
}
