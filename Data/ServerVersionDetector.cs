using Microsoft.EntityFrameworkCore;

namespace GoTrip.Data;

/// <summary>
/// Pomelo needs to know which MySQL/MariaDB version it is talking to before it
/// can build the SQL. We ask the server itself (AutoDetect), which works for
/// XAMPP's MariaDB as well as for a standalone MySQL 8.
///
/// If the database is not running yet, AutoDetect would stop the whole
/// application from starting. In that case we fall back to a plain MySQL 8.0
/// version so the pages still open and show a readable error instead of the
/// process failing on start-up.
/// </summary>
public static class ServerVersionDetector
{
    public static ServerVersion Detect(string connectionString)
    {
        try
        {
            return ServerVersion.AutoDetect(connectionString);
        }
        catch (Exception)
        {
            return new MySqlServerVersion(new Version(8, 0, 0));
        }
    }
}
