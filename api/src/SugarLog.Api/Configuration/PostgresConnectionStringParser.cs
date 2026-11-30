using Npgsql;

namespace SugarLog.Api.Configuration;

public static class PostgresConnectionStringParser
{
    public static string ToNpgsql(string connectionUrl)
    {
        var uri = new Uri(connectionUrl, UriKind.Absolute);
        var credentials = uri.UserInfo.Split(':', 2);

        if (credentials.Length != 2)
        {
            throw new ArgumentException(
                "The PostgreSQL URL must include user and password credentials.",
                nameof(connectionUrl));
        }

        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = Uri.UnescapeDataString(credentials[1]),
            SslMode = uri.Query
                .TrimStart('?')
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(parameter => parameter.Split('=', 2))
                .Where(parts =>
                    parts.Length == 2
                    && parts[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase))
                .Select(parts => parts[1].ToLowerInvariant() switch
                {
                    "disable" => SslMode.Disable,
                    "prefer" => SslMode.Prefer,
                    "require" => SslMode.Require,
                    _ => throw new ArgumentException(
                        "The PostgreSQL URL contains an unsupported sslmode value.",
                        nameof(connectionUrl))
                })
                .FirstOrDefault(SslMode.Require)
        }.ConnectionString;
    }
}
