using GoTrip.Infrastructure;
using GoTrip.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/flights.php?destination=Hurghada&amp;sort=price|time
///
/// The destination filter and the sorting are done by MySQL, not by the browser.
/// </summary>
public class FlightsController : ApiControllerBase
{
    private readonly CatalogueService _catalogue;

    public FlightsController(CatalogueService catalogue)
    {
        _catalogue = catalogue;
    }

    [Route("api/flights.php")]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var destination = Request.Query["destination"].ToString().Trim();
        var sort = Request.Query["sort"].ToString().Trim();

        if (sort is not ("price" or "time"))
        {
            sort = "price";
        }

        var flights = await _catalogue.GetFlightsAsync(destination, sort, cancellationToken);

        return OkData(new
        {
            flights,
            count = flights.Count,
            sort,
        });
    }
}
