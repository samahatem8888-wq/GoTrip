# GoTrip

A travel-planning web app. You browse destinations, compare flights and hotels, and build a
trip from them; the server checks the choices and calculates the budget from the database
prices, and the trip can be saved, reopened and changed later.

Course project for **CNC111 Network and Web Programming (Phase II)**. The site was first
written in PHP; this version keeps the same pages, design, JavaScript and MySQL database and
rebuilds the server side in ASP.NET Core MVC. `CONVERSION.md` maps the old PHP file to the new
C# file, and `AUDIT.md` records the review pass over the code.

## Stack

| Part | What is used |
|---|---|
| Framework | ASP.NET Core MVC 8.0 (LTS), C# |
| Data access | Entity Framework Core 8 with `Pomelo.EntityFrameworkCore.MySql` |
| Database | MySQL (11 tables, created by `database/gotrip.sql`) |
| Login | Cookie authentication, bcrypt password hashes (`BCrypt.Net-Next`) |
| HTML | Razor views in `Views/` - 13 page views plus the shared layout in `Views/Shared/_Layout.cshtml`, which holds the head, header and footer of every page |
| CSS | 13 stylesheets in `wwwroot/css/` - `global.css` (the shared design system: colours, type, layout, buttons, cards) plus one for each page |
| JavaScript | 15 scripts in `wwwroot/js/` - a shared `fetch` layer for the JSON endpoints (`api.js`), helpers (`common.js`, `forms.js`, `auth.js`) and one script per page; `tips.js` reads the XML tips feed with `XMLHttpRequest` |

The front end is plain HTML, CSS and JavaScript, served by ASP.NET Core MVC: the Razor views render the HTML, and the stylesheets and scripts live in `wwwroot/`. There is no CSS framework, no JavaScript framework and no build step.

## What it does

- **Destinations** - a catalogue of destinations with country, travel style, budget level,
  price range, a short description and highlights. Search by city or country and filter by
  style and budget.
- **Destination details** - one destination with its highlights and the activities it offers,
  each with a price.
- **Flights** - flight options with airline, route, times and price; filter by destination and
  sort by price or departure time.
- **Hotels** - hotels with rating, price per night and features; filter by destination and sort
  by price or rating, with a details page for each hotel.
- **Trip planner** - pick a destination, a flight, a hotel, activities, the number of days and
  the number of travellers. The server re-checks every value, re-checks that the flight, hotel
  and activities really belong to that destination, and recalculates the total from the
  database prices; the total the browser shows is never trusted.
- **Saved trips** - a trip can be saved to the account, reopened from the trip details page, and
  changed there (length and number of travellers), with the total recalculated on save.
- **Favourites** - save destinations to a list. A visitor who is not signed in gets the same
  list in the session, and it moves into the account when they log in or register.
- **Accounts** - register, log in and log out. Passwords are stored as bcrypt hashes; the browser
  only ever holds an encrypted authentication cookie.
- **Travel tips** - a tips feed answered as **XML** (built with `XDocument`, read in the browser
  with `XMLHttpRequest`), so the project shows both JSON and XML interchange.
- **Contact** - a contact form validated on the server and stored in `contact_messages`.
- **Photographs** - destination and attraction photos are loaded from Wikimedia Commons and
  Openverse at run time; if none can be found, a local fallback image is shown, so the layout
  never breaks. The sources used are listed in `IMAGE_SOURCES.txt`.

Every rule is checked twice: in the browser for an instant answer, and again on the server,
which is the authority (`Validation/GoTripValidator.cs`).

## How to run it locally

### 1. What you need

- **.NET 8 SDK** - <https://dotnet.microsoft.com/download/dotnet/8.0>
- **MySQL** - XAMPP is enough; only the MySQL service is needed, not Apache
- A browser

No Visual Studio, Composer, npm or PHP is needed for this version.

Check the SDK is installed:

```
dotnet --version
```

It must print something starting with `8.` (for example `8.0.404`). If it says "dotnet is not
recognized", open a new terminal after installing.

### 2. Create the database

The database script is **`database/gotrip.sql`** in this repository. It creates the database
`gotrip`, the eleven tables and the sample data (destinations, activities, flights, hotels) plus
a demo account.

1. Start **MySQL** in the XAMPP Control Panel.
2. Open <http://localhost/phpmyadmin>, go to **Import**, choose `database/gotrip.sql` and press
   **Import**.

### 3. Set the connection string

The connection string is `ConnectionStrings:GoTrip` in `appsettings.json`:

```json
"ConnectionStrings": {
  "GoTrip": "server=127.0.0.1;port=3306;database=gotrip;user=root;password=;Connection Timeout=5"
}
```

`server` and `port` are where MySQL listens (XAMPP uses `127.0.0.1:3306`), `database` is
`gotrip`, and `user` / `password` are MySQL's. XAMPP's `root` user has an empty password by
default, so `password=;` is correct there. If you set a root password, write it after
`password=`. This is the only setting that normally has to change, and it is the only place a
credential would live, so keep a personal copy out of the repository (`.gitignore` already
ignores `appsettings.Local.json`).

### 4. Run it

From the folder that contains `GoTrip.csproj`:

```
dotnet run
```

The first run restores the NuGet packages (needs the internet once). The site is then on
<http://localhost:5000/>.

Log in with the demo account if you want to see the account features:

- Email: `demo@gotrip.test`
- Password: `Demo1234`

### 5. If something does not work

| What you see | What it means | Fix |
|---|---|---|
| `dotnet: command not found` | the SDK is not installed, or the terminal predates the install | install the .NET 8 SDK and open a new terminal |
| "GoTrip could not complete the request. Check that MySQL is running..." | the server cannot reach MySQL | start MySQL and check the connection string |
| Lists are empty, console says `Table 'gotrip.destinations' doesn't exist` | the database was not imported | repeat step 2 |
| `Access denied for user 'root'@'localhost'` | MySQL has a root password | put it in `appsettings.json` after `password=` |
| `Address already in use` | another process (often an earlier `dotnet run`) holds port 5000 | close it, or run `dotnet run --urls http://localhost:5055` |
| Cards are empty but the pages load | the JSON endpoints failed | open <http://localhost:5000/api/init.php> and read the message it returns |

### Optional: Entity Framework Core commands

`Migrations/` already describes the eleven tables, so nothing has to be run when
`database/gotrip.sql` was imported. After changing the model, install the tool once
(`dotnet tool install --global dotnet-ef --version 8.0.11`) and use:

| Command | What it does |
|---|---|
| `dotnet ef migrations list` | lists the migrations the project knows about |
| `dotnet ef database update` | creates the tables from the migration (schema only, no sample data) |
| `dotnet ef migrations add Name` | adds a migration after a model change |
| `dotnet ef migrations script` | prints the SQL `database update` would run |

Use either `database/gotrip.sql` or `dotnet ef database update`, not both: the SQL file also
inserts the catalogue, and running the migration over an imported database stops with "table
already exists".

## Project structure

```
GoTrip.csproj                project file and NuGet packages
Program.cs                   start-up: database, session, cookie login, routes, JSON errors
appsettings.json             the connection string
Controllers/
  HomeController.cs          the home page
  PagesController.cs         the other twelve pages, at their original URLs
  Api/                       the JSON and XML endpoints (api/*.php paths)
Data/
  GoTripDbContext.cs         EF Core mapping of the eleven tables
  Entities/                  one class per table
Services/                    the queries, trip validation and saving, current user, guest data
Validation/GoTripValidator.cs  the server-side rules
Infrastructure/              JSON answer helpers, request body reading
Models/                      the payload and DTO shapes
Views/                       Razor views: layout, home page, the twelve pages
wwwroot/                     css/, js/, images, favicon
database/gotrip.sql          the database: schema and sample data
Migrations/                  the EF Core copy of the same schema
CONVERSION.md                PHP file -> C# file, for the port
AUDIT.md                     the review pass against the project rubric
IMAGE_SOURCES.txt            where the destination photographs come from
```

## Notes

- The pages keep their original URLs (`/index.html`, `/pages/destinations.html`, ...) and the
  endpoints keep their original paths (`/api/destinations.php`, ...), so the existing CSS and
  JavaScript work unchanged.
- Prices and totals are `decimal`, calculated on the server, never taken from the browser.
- The demo account in `database/gotrip.sql` exists so the marker can log in; it is sample data,
  not a real credential.
