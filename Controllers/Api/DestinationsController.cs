using GoTrip.Infrastructure;
using GoTrip.Services;
using GoTrip.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/destinations.php?q=&amp;type=&amp;budget=  -> the destination list
/// GET api/destination.php?id=hurghada               -> one destination with its activities
///
/// Both were files in api/ in the PHP version.
/// </summary>
public class DestinationsController : ApiControllerBase
{
    private readonly CatalogueService _catalogue;

    public DestinationsController(CatalogueService catalogue)
    {
        _catalogue = catalogue;
    }

    [Route("api/destinations.php")]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var destinations = await _catalogue.GetDestinationsAsync(
            Request.Query["q"].ToString(),
            Request.Query["type"].ToString(),
            Request.Query["budget"].ToString(),
            cancellationToken: cancellationToken);

        return OkData(new
        {
            destinations,
            count = destinations.Count,
        });
    }

    [Route("api/destination.php")]
    public async Task<IActionResult> Detail(CancellationToken cancellationToken)
    {
        if (RequireMethod("GET") is { } blocked)
        {
            return blocked;
        }

        var id = Request.Query["id"].ToString().Trim();

        if (!GoTripValidator.IsValidSlug(id))
        {
            return Fail("The destination code is not valid.", StatusCodes.Status400BadRequest,
                new Dictionary<string, string> { ["id"] = "Use a destination code such as hurghada." });
        }

        var destination = await _catalogue.GetDestinationDetailAsync(id, cancellationToken);

        if (destination is null)
        {
            return Fail("Destination not found.", StatusCodes.Status404NotFound);
        }

        return OkData(new { destination });
    }
}
