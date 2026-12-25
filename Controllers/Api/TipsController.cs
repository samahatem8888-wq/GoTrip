using System.Globalization;
using System.Text;
using System.Xml.Linq;
using GoTrip.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers.Api;

/// <summary>
/// GET api/tips.php
///
/// The travel tips feed, answered as XML instead of JSON.
///
/// Why this endpoint exists: every other endpoint in GoTrip answers with JSON
/// and the pages read it with fetch(). This one answers with XML so the project
/// demonstrates the second interchange the brief asks for: a document built in
/// C# with XDocument, sent with the application/xml content type, and read in
/// the browser by js/tips.js with XMLHttpRequest and responseXML / DOMParser.
///
/// The PHP version built the same document with DOMDocument. The tips are
/// project content, not catalogue data, so they stay in code instead of a new
/// database table: the database structure and the sample data are unchanged.
/// Was api/tips.php + api/lib/xml.php.
/// </summary>
public class TipsController : ApiControllerBase
{
    private const string XmlContentType = "application/xml; charset=utf-8";

    [Route("api/tips.php")]
    public IActionResult Get()
    {
        /* A non-GET request must still be answered in XML, never in JSON, so the
           page script never has to guess which format came back. */
        if (!HttpMethods.IsGet(Request.Method))
        {
            var error = new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                new XElement("error",
                    new XAttribute("status", "405"),
                    new XElement("message", "This endpoint accepts GET requests only.")));

            Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
            Response.Headers.Allow = "GET";

            return Xml(error);
        }

        var tips = Catalogue();

        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("tips",
                new XAttribute("count", tips.Count.ToString(CultureInfo.InvariantCulture)),
                new XAttribute("generated", DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture)),
                tips.Select(tip =>
                    new XElement("tip",
                        new XAttribute("id", tip.Id),
                        new XElement("title", tip.Title),
                        new XElement("category", tip.Category),
                        new XElement("text", tip.Text)))));

        return Xml(document);
    }

    /// <summary>Send an XML document with the headers XMLHttpRequest.responseXML needs.</summary>
    private IActionResult Xml(XDocument document)
    {
        Response.Headers.CacheControl = "no-store";

        var body = document.Declaration is null
            ? document.ToString()
            : document.Declaration + Environment.NewLine + document.ToString();

        return Content(body, XmlContentType, Encoding.UTF8);
    }

    /// <summary>The tips, in the order they are shown on the About page.</summary>
    private static List<Tip> Catalogue() => new()
    {
        new Tip(
            "money-small-notes",
            "Money",
            "Carry small notes",
            "Kiosks, taxis and small shops in Egypt often cannot break a large note. Keep a few small notes apart from the rest of your cash."),
        new Tip(
            "documents-passport-copy",
            "Documents",
            "Photograph your passport",
            "Keep a photo of your passport, your ticket and your hotel booking saved offline on your phone, so a lost paper copy does not end the trip."),
        new Tip(
            "connectivity-offline-map",
            "Planning",
            "Save the map before you leave",
            "Hotel wifi is not always quick. Download the map of the streets around your stay while you still have a good connection."),
        new Tip(
            "culture-dress",
            "Culture",
            "Dress for the place you are visiting",
            "Covered shoulders and knees are expected in mosques, churches and older neighbourhoods. A light scarf takes no space and covers most of it."),
        new Tip(
            "budget-cushion",
            "Budget",
            "Keep a small cushion",
            "The estimate in your itinerary covers the flight, the stay and the activities you picked. Leave a little room for water, tips and the one thing you did not plan."),
        new Tip(
            "timing-early-start",
            "Timing",
            "Start early",
            "The best known sites, from Giza to Karnak to the Blue Hole, are calmest in the first hours after opening and busiest around midday."),
    };

    private sealed record Tip(string Id, string Category, string Title, string Text);
}
