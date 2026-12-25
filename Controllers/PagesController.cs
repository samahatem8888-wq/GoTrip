using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers;

/// <summary>
/// The twelve pages that used to be static files in the pages/ folder.
///
/// Every route keeps the old file name, so the links already written in the
/// HTML, in js/common.js and in the browser history still work, and the CSS and
/// JavaScript files keep their relative paths (css/global.css, ../js/api.js).
/// The page content itself lives in Views/Pages/*.cshtml.
/// </summary>
public class PagesController : Controller
{
    [Route("pages/destinations.html")]
    public IActionResult Destinations() => View();

    [Route("pages/flights.html")]
    public IActionResult Flights() => View();

    [Route("pages/hotels.html")]
    public IActionResult Hotels() => View();

    [Route("pages/about.html")]
    public IActionResult About() => View();

    [Route("pages/favorites.html")]
    public IActionResult Favorites() => View();

    [Route("pages/trip-planner.html")]
    public IActionResult TripPlanner() => View();

    [Route("pages/trip-details.html")]
    public IActionResult TripDetails() => View();

    [Route("pages/destination-details.html")]
    public IActionResult DestinationDetails() => View();

    [Route("pages/hotel-details.html")]
    public IActionResult HotelDetails() => View();

    [Route("pages/login.html")]
    public IActionResult Login() => View();

    [Route("pages/register.html")]
    public IActionResult Register() => View();

    [Route("pages/contact.html")]
    public IActionResult Contact() => View();
}
