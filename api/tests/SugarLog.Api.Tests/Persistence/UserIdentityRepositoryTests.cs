using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SugarLog.Api.Configuration;
using SugarLog.Infrastructure.Persistence;
using SugarLog.Infrastructure.Persistence.Repositories.Users;

namespace SugarLog.Api.Tests.Persistence;

[Collection("Database integration tests")]
public sealed class UserIdentityRepositoryTests
{
    [Fact]
    public async Task GetOrCreateUserIdAsync_SameIdentityReturnsSameUser()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var repository = new UserIdentityRepository(dbContext);

        var firstUserId = await repository.GetOrCreateUserIdAsync(
            "https://issuer.example/",
            "external-subject-123");

        dbContext.ChangeTracker.Clear();

        var secondUserId = await repository.GetOrCreateUserIdAsync(
            "https://issuer.example/",
            "external-subject-123");

        Assert.Equal(firstUserId, secondUserId);
        Assert.Equal(1, await dbContext.Users.CountAsync());
        Assert.Equal(1, await dbContext.UserIdentities.CountAsync());

        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task GetOrCreateUserIdAsync_SameSubjectFromDifferentIssuerCreatesDifferentUsers()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var repository = new UserIdentityRepository(dbContext);

        var firstUserId = await repository.GetOrCreateUserIdAsync(
            "https://issuer-one.example/",
            "same-subject");

        var secondUserId = await repository.GetOrCreateUserIdAsync(
            "https://issuer-two.example/",
            "same-subject");

        Assert.NotEqual(firstUserId, secondUserId);
        Assert.Equal(2, await dbContext.Users.CountAsync());
        Assert.Equal(2, await dbContext.UserIdentities.CountAsync());

        await transaction.RollbackAsync();
    }

    private static async Task<SugarLogDbContext> CreateMigratedContextAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionUrl =
            configuration.GetConnectionString("SugarLogTest")
            ?? throw new InvalidOperationException(
                "Connection string 'SugarLogTest' was not found in API User Secrets.");

        var connectionString =
            PostgresConnectionStringParser.ToNpgsql(connectionUrl);

        var options = new DbContextOptionsBuilder<SugarLogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var dbContext = new SugarLogDbContext(options);
        await dbContext.Database.MigrateAsync();

        return dbContext;
    }
}
