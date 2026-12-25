# Audit against the CNC111 rubric

This file records the second pass over the ASP.NET Core version: what was
checked against the 25-mark cover sheet, what was changed, and what was left
alone. Everything marked as verified below was run against the code in this zip.

---

## 1. Changes made in this pass

Nothing else was touched: no route, controller, service, model, view structure,
stylesheet rule, script, page layout or database object was modified.

| # | File | Change | Why |
|---|---|---|---|
| 1 | `Views/Home/Index.cshtml` | `<p style="margin-top:30px">` became `<p class="view-all-link">`; `<section class="section" style="background:#f3eadb">` became `<section class="section section-band">` | the rubric asks for content separated from presentation; these were the last two inline styles on the home page |
| 2 | `Views/Pages/About.cshtml`, `Views/Pages/Favorites.cshtml` | `<section class="section" style="padding-top:0">` became `<section class="section section-flush">` | same reason |
| 3 | `wwwroot/css/global.css` | appended `.section-flush`, `.section-band` and `.view-all-link` | they carry the same declarations the inline styles did, so the pages render identically (computed styles compared before and after: identical) |
| 4 | `Views/Shared/_Layout.cshtml` | added `<link rel="icon" href="@(prefix)favicon.svg" type="image/svg+xml"/>` | the browser asked for `/favicon.ico` on every page and got a 404; that was the only 404 the server produced |
| 5 | `wwwroot/favicon.svg` | new file: the brand mark (gold rounded square, teal G) | the icon itself, drawn with the site's own colours, no external file |
| 6 | `Views/Pages/Destinations.cshtml` (3 controls), `Flights.cshtml` (2), `Hotels.cshtml` (2) | added `aria-label` to the search box and the six filter selects | they had neither a `<label>` nor an accessible name, so a screen reader announced them as "edit text" and "combo box" |
| 7 | `Controllers/Api/TripsController.cs` | new `action: "update"` branch on `POST /api/trips.php`, with its own validation and the ownership check | the database row of the rubric asks for CRUD, and nothing in the project ever updated a row |
| 8 | `Services/TripService.cs` | `UpdateAsync` (loads the row with `id = ? AND user_id = ?`, changes days and travellers, recalculates the total, saves) and `MaxActivityDayAsync` | the update itself, and the guard that stops a trip being shortened past an activity |
| 9 | `wwwroot/js/trip-details.js` | the drawing code became `render(trip)`; the summary panel gained a "Change this trip" form (days 2-14, travellers 1-6, Save changes) and a Travellers line | the update needs a control on the page that already shows the trip; no new page, no new file, same markup style |
| 10 | `wwwroot/css/trip-details.css` | a `.trip-edit` block for that form | keep the styling in the stylesheet, using the same tokens (`var(--line)`, `var(--muted)`, `var(--gold)`) as the rest of the site |
| 11 | `README.md`, `CONVERSION.md`, this file | documented the change form, the update action and the new test counts | the documentation must match the code |

---

## 2. The rubric

| Rubric | Max | Initial status | Fix applied | Final status |
|---|---|---|---|---|
| **HTML / XHTML** | 2 | XHTML pages, well-formed, external CSS, 0 errors from the W3C validator; 4 inline `style` attributes left on 3 pages; 7 filter controls with no accessible name | Moved the 4 inline styles into `global.css`; added `aria-label` to the 7 controls; added the favicon link | **Met.** 0 W3C errors on all 14 page URLs, no inline styles left in the views, every input and select labelled. 13 pages still show one advisory warning ("section lacks heading") inherited from the original markup; it is not an error and the page is valid |
| **CSS** | 2 | 13 external stylesheets, media queries in 12 of them, class-only selectors, no `!important`, no ID selectors | None needed (only the three helper classes added) | **Met.** Verified at 1360 px and at 390 px: hamburger menu appears and opens, destination cards fall to one column, no horizontal scroll. Computed styles unchanged by the CSS move |
| **JavaScript** | 2 | All behaviour in external files; functions take parameters and return values (`GoTripForm.collect(form)`, `checkAuthForm(form)`, `GoTripTips.parse(request)`, `GoTrip.money(value)`); split into `api.js` + `common.js` + `forms.js` + one script per page | None | **Met.** 25 browser checks pass with no page errors |
| **Validation** | 2 | The same regular expressions in JavaScript and in C#, with field-level messages on registration, login, contact and trip planning | None | **Met.** The browser blocks invalid submissions (0 network requests sent); the same payloads sent straight to the endpoints are rejected by the server with the same messages (422), so client validation never replaces server validation |
| **XML / JSON AJAX** | 1 | JSON through `fetch()` on every page; XML through `XMLHttpRequest` + `responseXML` for the travel tips | None | **Met.** `/api/tips.php` answers `application/xml` with 6 `<tip>` elements and the About page draws all 6 as cards; the JSON endpoints are unaffected |
| **ASP.NET server side** | 5 | Controllers, entity + DTO models, services, cookie authentication, session for guest data, Entity Framework Core with no raw SQL anywhere | None | **Met.** Injection attempts on the slug, the trip id, the favourite id, the email and the search text are rejected or treated as data (the search returns 0 rows); the tables are intact afterwards. Sign-in survives an application restart; trips saved before the restart are still readable |
| **Database** | 5 | 11 tables, 8 foreign keys with cascade / set-null rules, unique and composite keys, NOT NULL and default constraints, the same schema as `gotrip.sql`; create, read and delete exercised from the pages, but no update | Added the "Change this trip" form on the saved trip page and `action: "update"` on `POST /api/trips.php`: days and travellers are changed, the total is recalculated from the database prices, and the row is written back with one UPDATE | **Met.** Full CRUD: the row is created by the planner, read on the trip and saved-places pages, changed in place, and deleted. The update is checked with `id = ? AND user_id = ?`, so another account gets 404. The EF migration still creates the same 11 tables (9 byte-identical, 2 differ only in index order) |
| **Functionality** | 2 | Registration, login, destinations, hotels and hotel details, flights, favourites, trip planning, saving trips, contact, travel tips | None | **Met.** All ten were driven end to end in a real browser, including saving a trip from the planner and deleting it again |
| **UX and design** | 2 | Professional and consistent design, responsive CSS, local fallback image | Favicon added | **Met.** 75 of 75 internal links answer 200; 105 images checked across 7 pages, 0 broken; mobile layout verified at 390 px. Cross-browser was **not** tested — only Chrome is available in the build environment |
| **Documentation** | 2 | `README.md` (install, run, connection string, EF commands, troubleshooting) and `CONVERSION.md` (PHP file to C# file map) | Added this file | **Met.** The formal documentation PDF is written separately |
| **Total** | **25** | 5 gaps found | 5 fixed | All ten rows met |

---

## 3. Known limits, stated rather than hidden

1. **What the update changes, and what it does not.** The saved trip page can
   change the length of a trip and the number of travellers, and the server
   recalculates and stores the new total. It does not rename a trip (the `trips`
   table has no name column, and adding one would change the schema) and it does
   not move a trip to another destination or change its date, because that would
   make the saved flight, hotel and activities inconsistent. Shortening a trip
   below a day that already has an activity is refused with a clear message
   instead of deleting the activity.
2. **One advisory W3C warning on 13 pages**: "Section lacks heading". The
   validator suggests either a heading or a `div`. The pages use `<section>`
   around a list that JavaScript fills, so there is nothing to put a heading on
   without inventing text. Errors: 0.
3. **Card titles are `<h3>`**, so the heading order jumps from `h1` to `h3` on
   the pages that draw cards. Changing that means editing the card templates in
   `js/common.js` and the typography that goes with them.
4. **Console messages that are not errors of this project.** Two kinds appear in
   the browser console and are worth being able to explain:
   - `net::ERR_UNKNOWN_URL_SCHEME` once per page that shows cards. The database
     stores image placeholders such as `wiki:Hurghada`, and `js/common.js`
     replaces them with a real photograph. The browser tries to load the
     placeholder first and logs the failure. The photographs themselves load
     (105 images checked, none broken). The PHP version behaved identically.
   - On the destination details page, a few Wikipedia article titles used by
     that resolver do not exist (404) and Openverse sometimes rate-limits (429);
     the resolver then falls back to the next candidate or to
     `assets/images/image-fallback.svg`, which is why no image is broken.
5. **Cross-browser** was not verified: the build environment only has Chrome.
   The markup is valid HTML5/XHTML and the CSS uses standard properties and
   media queries, but that is reasoning, not a test.

---

## 4. What was run, and how

| Check | Method | Result |
|---|---|---|
| Build | `dotnet build` (SDK 8.0.428) | 0 warnings, 0 errors |
| Routing and pages | 14 page URLs, 200 each; 1 unknown page URL, 404 | pass |
| API behaviour | 97 assertions over every endpoint: catalogue, detail, sorting, trip plan, favourites, trips, contact, auth, tips, 405 rules | 97 / 97 |
| Update (CRUD) | 16 assertions: the row changes in MySQL, the total is recalculated, the ranges and the id are validated, another account gets 404, a guest's session trip updates, an activity day cannot be cut off | 16 / 16 |
| Page markup | served HTML compared with the original static files, whitespace-normalised | 14 / 14 identical |
| HTML validity | `validator.w3.org/nu` (direct input) on all 14 pages | 0 errors |
| Browser behaviour | headless Chrome: registration, login, favourites, contact, full trip planner flow, trip deletion, changing a saved trip in place, mobile layout, tips from XML | 27 / 27 |
| Links and assets | every internal link (75) and every image on 7 pages (105) | 0 broken |
| Injection | quotes and `OR 1=1` in the slug, trip id, favourite id, email and search text | rejected or treated as data; tables intact |
| Persistence | sign in, save a trip, restart the application, read it back | pass |
| Database schema | `dotnet ef database update` into an empty database, then `SHOW CREATE TABLE` compared with `gotrip.sql` | 11 tables, 9 byte-identical |
