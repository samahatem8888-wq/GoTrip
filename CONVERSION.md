# From PHP to C# - which file became which

A short map of the Phase II PHP project and the ASP.NET Core project, for the
discussion. Everything that was in the PHP version still exists here; only the
language and the framework changed.

---

## 1. Start-up and shared helpers

| Phase II (PHP) | ASP.NET Core (C#) | What it does now |
|---|---|---|
| `api/config.php` | `appsettings.json` -> `ConnectionStrings:GoTrip` | the database host, port, name, user and password |
| `api/bootstrap.php` | `Program.cs` | opens the database, sets up the session, sets up the login cookie, turns errors into a JSON answer |
| `api/lib/db.php` | `Data/GoTripDbContext.cs` + `Data/Entities/*.cs` | one connection per request, and the mapping of the eleven tables |
| `api/lib/http.php` (`json_ok`, `json_fail`, `json_validation_fail`, `require_method`) | `Infrastructure/ApiControllerBase.cs` | the same three JSON shapes and the same 405 answer, now as helper methods on a base controller |
| `api/lib/http.php` (`request_data`, `field`) | `Infrastructure/RequestData.cs` | reads the JSON body (and still accepts a form post or a query string) |
| `api/lib/validate.php` | `Validation/GoTripValidator.cs` | the same regular expressions, one method per rule |
| `api/lib/auth.php` (`current_user`) | `Services/CurrentUserService.cs` | reads the user id from the authentication cookie and loads the row from MySQL |
| `api/lib/auth.php` (`guest_favorites`, `guest_trips`, `merge_guest_data`) | `Services/GuestDataService.cs` | keeps a visitor's saved places and trips in the session, then moves them into the account at login |
| `api/lib/catalogue.php` | `Services/CatalogueService.cs` | every query that reads destinations, activities, flights and hotels |
| `api/lib/trips.php` | `Services/TripService.cs` | trip validation, the server-side total, insert, find, list, delete |
| `api/lib/xml.php` | `Controllers/Api/TipsController.cs` (the `Xml` method) | sends an XML document with the `application/xml` content type |

## 2. The endpoints

Every old path still answers, so `js/api.js` needed no change.

| Phase II (PHP file) | ASP.NET Core | HTTP |
|---|---|---|
| `api/init.php` | `Controllers/Api/InitController.cs` -> `Get` | GET `/api/init.php` |
| `api/destinations.php` | `Controllers/Api/DestinationsController.cs` -> `List` | GET `/api/destinations.php?q=&type=&budget=` |
| `api/destination.php` | `Controllers/Api/DestinationsController.cs` -> `Detail` | GET `/api/destination.php?id=` |
| `api/flights.php` | `Controllers/Api/FlightsController.cs` -> `List` | GET `/api/flights.php?destination=&sort=` |
| `api/hotels.php` | `Controllers/Api/HotelsController.cs` -> `List` | GET `/api/hotels.php?destination=&sort=` |
| `api/hotel.php` | `Controllers/Api/HotelsController.cs` -> `Detail` | GET `/api/hotel.php?id=` |
| `api/trip-plan.php` | `Controllers/Api/TripPlanController.cs` -> `Get` | GET `/api/trip-plan.php?destination=` |
| `api/favorites.php` | `Controllers/Api/FavoritesController.cs` -> `Handle` | GET and POST `/api/favorites.php` |
| `api/trips.php` | `Controllers/Api/TripsController.cs` -> `Handle` | GET and POST `/api/trips.php` (`action: "update"` and `action: "delete"` included) |
| `api/contact.php` | `Controllers/Api/ContactController.cs` -> `Send` | POST `/api/contact.php` |
| `api/tips.php` | `Controllers/Api/TipsController.cs` -> `Get` | GET `/api/tips.php` (**XML**) |
| `api/auth/register.php` | `Controllers/Api/AuthController.cs` -> `Register` | POST |
| `api/auth/login.php` | `Controllers/Api/AuthController.cs` -> `Login` | POST |
| `api/auth/logout.php` | `Controllers/Api/AuthController.cs` -> `Logout` | POST |
| `api/auth/me.php` | `Controllers/Api/AuthController.cs` -> `Me` | GET |

## 3. The pages

| Phase II | ASP.NET Core | URL |
|---|---|---|
| `index.html` | `Controllers/HomeController.cs` + `Views/Home/Index.cshtml` | `/` and `/index.html` |
| `pages/destinations.html` | `PagesController.Destinations` + `Views/Pages/Destinations.cshtml` | `/pages/destinations.html` |
| `pages/flights.html` | `PagesController.Flights` + `Views/Pages/Flights.cshtml` | `/pages/flights.html` |
| `pages/hotels.html` | `PagesController.Hotels` + `Views/Pages/Hotels.cshtml` | `/pages/hotels.html` |
| `pages/about.html` | `PagesController.About` + `Views/Pages/About.cshtml` | `/pages/about.html` |
| `pages/favorites.html` | `PagesController.Favorites` + `Views/Pages/Favorites.cshtml` | `/pages/favorites.html` |
| `pages/trip-planner.html` | `PagesController.TripPlanner` + `Views/Pages/TripPlanner.cshtml` | `/pages/trip-planner.html` |
| `pages/trip-details.html` | `PagesController.TripDetails` + `Views/Pages/TripDetails.cshtml` | `/pages/trip-details.html` |
| `pages/destination-details.html` | `PagesController.DestinationDetails` + `Views/Pages/DestinationDetails.cshtml` | `/pages/destination-details.html` |
| `pages/hotel-details.html` | `PagesController.HotelDetails` + `Views/Pages/HotelDetails.cshtml` | `/pages/hotel-details.html` |
| `pages/login.html` | `PagesController.Login` + `Views/Pages/Login.cshtml` | `/pages/login.html` |
| `pages/register.html` | `PagesController.Register` + `Views/Pages/Register.cshtml` | `/pages/register.html` |
| `pages/contact.html` | `PagesController.Contact` + `Views/Pages/Contact.cshtml` | `/pages/contact.html` |

The part every page shares - the `<head>`, the header and footer placeholders,
the toast, and the `api.js` + `common.js` script tags - was moved out of the
thirteen files into one layout, `Views/Shared/_Layout.cshtml`. That is the Razor
equivalent of a master page: each page only holds its own `<main>` and its own
stylesheet and page script.

`css/`, `js/` and `assets/` were copied to `wwwroot/` and are served as static
files exactly like Apache served them. The JavaScript is byte-identical to the
Phase II files; in the CSS the only addition is three small layout helper classes
at the end of `global.css`, which replace four inline `style` attributes so that
all presentation lives in the stylesheet (see `AUDIT.md`).

## 4. The database

| Phase II | ASP.NET Core |
|---|---|
| `database/gotrip.sql` | `database/gotrip.sql` - the same file, still imported in phpMyAdmin |
| - | `Data/Entities/*.cs` - one class per table |
| - | `Data/GoTripDbContext.cs` - table names, column names, types, keys, indexes, foreign keys |
| - | `Migrations/` - the same schema written as an EF Core migration |

The schema was **not** changed. A database created by `dotnet ef database update`
and one created by importing `gotrip.sql` produce the same eleven tables, the
same columns and the same foreign keys (only the order of two index lines inside
`destinations` and `trips` differs, which MySQL does not care about).

## 5. The four substitutions worth explaining out loud

**1. Session login -> authentication cookie.**
PHP kept `$_SESSION['user_id']`; the browser held a session id and Apache looked
the user up. Here `AuthController` calls `SignInAsync`, which writes an encrypted
and signed cookie containing the user id, the name and the email. Every request
carries it, and `CurrentUserService` reads the id from it and loads the row from
MySQL. The cookie is `HttpOnly`, so JavaScript cannot read it, and the password
is never inside it.

**2. `password_hash()` -> bcrypt.**
The hashes in `gotrip.sql` are bcrypt (`$2y$12$...`). `BCrypt.Net` verifies
exactly those hashes, so the demo account still works, and new registrations use
the same algorithm with the same cost.

**3. PDO -> Entity Framework Core.**
PDO sent SQL text with `:name` placeholders. EF Core builds the same
parameterised SQL from LINQ, so a value still can never be read as SQL. The
`GROUP_CONCAT(... SEPARATOR '||')` subqueries became ordinary collection
projections (`.Select(h => h.Highlight).ToList()`), which is the EF Core way to
say "the list of highlights of this destination".

**4. `DOMDocument` -> `XDocument`.**
`api/tips.php` answered with XML. The controller builds the same document with
`XDocument`, writes the same `<?xml ... ?>` declaration, and sends it with
`application/xml`, which is what makes `XMLHttpRequest.responseXML` work in
`js/tips.js`.

## 6. Questions you may be asked

**Why do the URLs still end in `.php`?**
Because the JavaScript already calls `api/destinations.php` and the HTML already
links `pages/destinations.html`. Keeping the paths means the front end did not
have to be touched at all. Each route is one attribute on one action
(`[Route("api/destinations.php")]`), so renaming them later is a one-line change
per endpoint.

**Where is the equivalent of `require_method('GET')`?**
`RequireMethod("GET")` in `Infrastructure/ApiControllerBase.cs`. It returns the
same JSON 405 message the PHP helper sent, instead of the empty 405 that ASP.NET
Core would send by default.

**Where is the equivalent of `set_exception_handler`?**
`app.UseExceptionHandler(...)` in `Program.cs`. Any unexpected error becomes the
same JSON message for `/api/...` and a short text message for a page, so the
browser never receives an HTML error page in the middle of an AJAX call.

**How is the total of a trip calculated?**
`TripService.TotalAsync`: flight price x travelers + hotel price x days + the sum
of the chosen activities, all read from MySQL, then rounded to 2 decimals. The
number the browser shows is never trusted.

**How can a saved trip be changed?**
`POST /api/trips.php` with `{"action": "update", "id": ..., "days": ..., "travelers": ...}`.
`TripsController.UpdateAsync` validates the two values with the same regular
expressions as the planner, refuses a length that would cut off a day that
already has an activity, and `TripService.UpdateAsync` reloads the row with
`id = ? AND user_id = ?`, recalculates the total and writes it back. That is the
UPDATE of the project's CRUD, and it is what the "Change this trip" form on the
trip details page calls.

**How does one user not see another user's trip?**
Every trip query includes the user id: `WHERE id = @id AND user_id = @userId`
(`TripService.FindAsync`, `TripsController.DeleteAsync`). A wrong id returns 404,
not somebody else's itinerary.

**What happens to a visitor's saved places and trips?**
They are kept in the ASP.NET Core session (`GuestDataService`), and
`MergeIntoAccountAsync` moves them into the account at login or registration,
exactly like `merge_guest_data()` did.
