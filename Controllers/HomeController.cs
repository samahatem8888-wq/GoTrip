using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers;

/// <summary>
/// The home page. index.html used to be a static file in the project root; it is
/// now a Razor view rendered by this controller, at the same URL.
/// </summary>
public class HomeController : Controller
{
    [Route("")]
    [Route("index.html")]
    public IActionResult Index()
    {
        return View();
    }
}
