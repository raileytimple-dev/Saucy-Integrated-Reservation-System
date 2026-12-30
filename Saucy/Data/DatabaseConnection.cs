using Npgsql;

namespace SaucyMVC.Data;

/// <summary>
/// The database chosen at startup: the configured PostgreSQL server, or a temporary
/// built-in SQLite database (demo mode) when that server cannot be used.
/// </summary>
public sealed class DatabaseConnection
{
    private const int ConnectAttempts = 2;
    private const int ConnectTimeoutSeconds = 10;

    public required bool IsDemo { get; init; }
    public required string ConnectionString { get; init; }

    /// <summary>Why PostgreSQL is not in use. Safe to show publicly: never contains credentials or host names.</summary>
    public string? Problem { get; init; }

    public static async Task<DatabaseConnection> ResolveAsync(IConfiguration configuration, ILogger logger)
    {
        var allowDemo = configuration.GetValue("Database:DemoFallback", true);
        var configured = configuration.GetConnectionString("DefaultConnection");

        string problem;
        var connectionString = "";
        if (string.IsNullOrWhiteSpace(configured) || configured.Contains("YOUR_PASSWORD"))
        {
            problem = "not-configured";
        }
        else
        {
            try
            {
                connectionString = Normalize(configured);
                await ProbeAsync(connectionString, logger);
                return new DatabaseConnection { IsDemo = false, ConnectionString = connectionString };
            }
            catch (Exception exception)
            {
                problem = Describe(exception);
                logger.LogError("PostgreSQL cannot be used ({Problem}): {Message}", problem, exception.Message);
            }
        }

        if (!allowDemo)
            return new DatabaseConnection { IsDemo = false, ConnectionString = connectionString, Problem = problem };

        logger.LogWarning(
            "Starting in DEMO MODE with a temporary SQLite database because PostgreSQL is {Problem}. " +
            "Data is lost when the server restarts. Fix ConnectionStrings__DefaultConnection and restart to use PostgreSQL.", problem);
        var path = Path.Combine(Path.GetTempPath(), "saucy-demo.db");
        return new DatabaseConnection { IsDemo = true, ConnectionString = $"Data Source={path}", Problem = problem };
    }

    /// <summary>
    /// Accepts both "Host=...;Port=..." strings and the postgresql:// address that hosting dashboards show.
    /// </summary>
    public static string Normalize(string value)
    {
        value = value.Trim().Trim('"', '\'');
        if (!value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return new NpgsqlConnectionStringBuilder(value).ConnectionString;

        var uri = new Uri(value);
        var login = uri.UserInfo.Split(':', 2);
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/')),
            Username = Uri.UnescapeDataString(login[0]),
            Password = login.Length > 1 ? Uri.UnescapeDataString(login[1]) : "",
            SslMode = uri.Query.Contains("sslmode=require", StringComparison.OrdinalIgnoreCase)
                || uri.Query.Contains("sslmode=verify", StringComparison.OrdinalIgnoreCase)
                    ? SslMode.Require
                    : SslMode.Prefer
        }.ConnectionString;
    }

    private static async Task ProbeAsync(string connectionString, ILogger logger)
    {
        var probe = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Timeout = ConnectTimeoutSeconds,
            Pooling = false
        };

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var connection = new NpgsqlConnection(probe.ConnectionString);
                await connection.OpenAsync();
                return;
            }
            // The server answers wrong passwords and unknown databases with a PostgresException; retrying cannot help those.
            catch (NpgsqlException exception) when (attempt < ConnectAttempts && exception is not PostgresException)
            {
                logger.LogWarning("PostgreSQL connection attempt {Attempt} failed; trying again.", attempt);
                await Task.Delay(TimeSpan.FromSeconds(2));
            }
        }
    }

    private static string Describe(Exception exception) => exception switch
    {
        PostgresException { SqlState: PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification } => "access-denied",
        PostgresException { SqlState: PostgresErrorCodes.InvalidCatalogName } => "database-not-found",
        ArgumentException or FormatException => "invalid-connection-string",
        _ => "unreachable"
    };
}
