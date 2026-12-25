using System.Text.Json;
using System.Text.Json.Serialization;
using GoTrip.Data;
using GoTrip.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

/*
  GoTrip - application start-up.

  This file replaces api/bootstrap.php: it opens the database connection, sets
  up the session that holds a visitor's unsaved places and trips, sets up the
  authentication cookie that replaces the PHP session login, and maps the
  controllers that answer the same URLs the PHP files used to answer.
*/

var builder = WebApplication.CreateBuilder(args);

/* --------------------------------------------------------------------------
   Database
   The connection string lives in appsettings.json ("ConnectionStrings:GoTrip").
   It is the only setting that usually needs changing: it holds the MySQL host,
   port, database name, user and password.
   -------------------------------------------------------------------------- */
var connectionString = builder.Configuration.GetConnectionString("GoTrip")
    ?? "server=127.0.0.1;port=3306;database=gotrip;user=root;password=;Connection Timeout=5";

builder.Services.AddDbContext<GoTripDbContext>(options =>
    options.UseMySql(connectionString, ServerVersionDetector.Detect(connectionString)));

/* --------------------------------------------------------------------------
   Session
   The PHP version used $_SESSION to keep a visitor's saved places and unsaved
   trips. The ASP.NET Core session does the same job, in memory on the server,
   with the browser holding only a session cookie.
   -------------------------------------------------------------------------- */
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "GoTrip.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromHours(2);
});

builder.Services.AddHttpContextAccessor();

/* --------------------------------------------------------------------------
   Authentication
   Cookie authentication replaces $_SESSION['user_id']. The cookie is encrypted
   and signed by ASP.NET Core, marked HttpOnly, and holds only the user id, the
   name and the email. The password never leaves the server.
   -------------------------------------------------------------------------- */
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "GoTrip.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/pages/login.html";
        options.LogoutPath = "/api/auth/logout.php";
        options.AccessDeniedPath = "/pages/login.html";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;

        /* An API call must never be answered with an HTML login page: it gets
           the same JSON error the PHP endpoints sent. */
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.CacheControl = "no-store";
                return context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Please log in to continue.",
                });
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

/* --------------------------------------------------------------------------
   MVC + the services that hold the queries
   -------------------------------------------------------------------------- */
builder.Services
    .AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        /* The pages expect camelCase keys (dailyBudget, isGuest, ...), which is
           also what PHP's json_encode produced for the associative arrays. */
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

        /* Keep Arabic and other non-English text readable in the JSON answer,
           like json_encode(..., JSON_UNESCAPED_UNICODE) did. */
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

        /* Numbers keep their exact decimal value (prices are decimal, not double). */
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
    });

builder.Services.AddScoped<CatalogueService>();
builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<GuestDataService>();

var app = builder.Build();

/* --------------------------------------------------------------------------
   Errors
   The PHP version turned any unexpected error into a JSON answer
   (set_exception_handler in api/bootstrap.php) so the browser never received an
   HTML error page in the middle of an AJAX call. The same rule applies here.
   -------------------------------------------------------------------------- */
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var feature = context.Features.Get<IExceptionHandlerFeature>();
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogError(feature?.Error, "[GoTrip] the request could not be completed");

    context.Response.StatusCode = StatusCodes.Status500InternalServerError;

    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            success = false,
            message = "The server could not complete the request. Check that MySQL is running and that gotrip.sql has been imported.",
        });
    }
    else
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(
            "GoTrip could not complete the request. Check that MySQL is running and that gotrip.sql has been imported.");
    }
}));

/* css/, js/ and assets/ are served straight from wwwroot, so the existing
   stylesheets and page scripts are used exactly as they are. */
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Logger.LogInformation("GoTrip is starting. Database: {Database}", "gotrip");

app.Run();
