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
            SslMode = SslMode.Require
        }.ConnectionString;
    }
}