using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SugarLog.Api.Configuration;
using SugarLog.Infrastructure.Persistence;

namespace SugarLog.Api;

public sealed class SugarLogDbContextFactory
    : IDesignTimeDbContextFactory<SugarLogDbContext>
{
    public SugarLogDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionUrl =
            configuration.GetConnectionString("SugarLogMigrations")
            ?? throw new InvalidOperationException(
                "Connection string 'SugarLogMigrations' was not found.");

        var connectionString =
            PostgresConnectionStringParser.ToNpgsql(connectionUrl);

        var options = new DbContextOptionsBuilder<SugarLogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new SugarLogDbContext(options);
    }
}
