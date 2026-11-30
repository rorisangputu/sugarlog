using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SugarLog.Api.Configuration;
using SugarLog.Domain;
using SugarLog.Domain.Entities;
using SugarLog.Infrastructure.Persistence;
using SugarLog.Infrastructure.Persistence.Repositories.GlucoseReadings;

namespace SugarLog.Api.Tests.Persistence;

[Collection("Database integration tests")]
public sealed class GlucoseReadingRepositoryTests
{
    [Fact]
    public async Task AddOrGetByClientIdAsync_ReadingCanBeReadBackWithSameValues()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var user = User.Create();
        var profile = PatientProfile.Create(
            user.Id,
            "Integration Test Patient",
            new DateOnly(1990, 1, 1));

        dbContext.Users.Add(user);
        dbContext.PatientProfiles.Add(profile);
        await dbContext.SaveChangesAsync();

        var measuredAt = new DateTimeOffset(
            2026, 11, 22, 10, 30, 0, TimeSpan.Zero);

        var reading = new GlucoseReading(
            profile.Id,
            Guid.NewGuid(),
            GlucoseMeasurement.FromEnteredValue(
                6.5m,
                GlucoseUnit.MmolPerLitre),
            new GlucoseReadingTime(measuredAt, measuredAt));

        var repository = new GlucoseReadingRepository(dbContext);

        var saved = await repository.AddOrGetByClientIdAsync(reading);

        var loaded = await repository.GetByIdForPatientAsync(
            profile.Id,
            saved.Id);

        Assert.NotNull(loaded);
        Assert.Equal(saved.Id, loaded.Id);
        Assert.Equal(6.5m, loaded.EnteredValue);
        Assert.Equal(GlucoseUnit.MmolPerLitre, loaded.EnteredUnit);
        Assert.Equal(117, loaded.CanonicalValueMgDl);
        Assert.Equal(measuredAt, loaded.MeasuredAtUtc);
        Assert.Equal(measuredAt, loaded.RecordedAtUtc);

        // The transaction rolls back so test data is not retained.
        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task AddOrGetByClientIdAsync_SameClientIdReturnsExistingReading()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var user = User.Create();
        var profile = PatientProfile.Create(
            user.Id,
            "Integration Test Patient",
            new DateOnly(1990, 1, 1));

        dbContext.Users.Add(user);
        dbContext.PatientProfiles.Add(profile);
        await dbContext.SaveChangesAsync();

        var clientReadingId = Guid.NewGuid();
        var measuredAt = new DateTimeOffset(
            2026, 11, 22, 10, 30, 0, TimeSpan.Zero);

        var firstReading = new GlucoseReading(
            profile.Id,
            clientReadingId,
            GlucoseMeasurement.FromEnteredValue(
                6.5m,
                GlucoseUnit.MmolPerLitre),
            new GlucoseReadingTime(measuredAt, measuredAt));

        var retryReading = new GlucoseReading(
            profile.Id,
            clientReadingId,
            GlucoseMeasurement.FromEnteredValue(
                7.1m,
                GlucoseUnit.MmolPerLitre),
            new GlucoseReadingTime(measuredAt, measuredAt));

        var repository = new GlucoseReadingRepository(dbContext);

        var original = await repository.AddOrGetByClientIdAsync(firstReading);
        var retryResult = await repository.AddOrGetByClientIdAsync(retryReading);

        Assert.Equal(original.Id, retryResult.Id);
        Assert.Equal(6.5m, retryResult.EnteredValue);

        var patientReadings = await repository.GetForPatientAsync(profile.Id);
        Assert.Single(patientReadings);

        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task SoftDeleteAsync_DeletedReadingIsExcludedFromNormalQueries()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var user = User.Create();
        var profile = PatientProfile.Create(
            user.Id,
            "Integration Test Patient",
            new DateOnly(1990, 1, 1));

        dbContext.Users.Add(user);
        dbContext.PatientProfiles.Add(profile);
        await dbContext.SaveChangesAsync();

        var measuredAt = new DateTimeOffset(
            2026, 11, 22, 10, 30, 0, TimeSpan.Zero);

        var reading = new GlucoseReading(
            profile.Id,
            Guid.NewGuid(),
            GlucoseMeasurement.FromEnteredValue(
                6.5m,
                GlucoseUnit.MmolPerLitre),
            new GlucoseReadingTime(measuredAt, measuredAt));

        var repository = new GlucoseReadingRepository(dbContext);
        await repository.AddOrGetByClientIdAsync(reading);

        var deleted = await repository.SoftDeleteAsync(profile.Id, reading.Id);

        Assert.True(deleted);
        Assert.Empty(await repository.GetForPatientAsync(profile.Id));
        Assert.Null(await repository.GetByIdForPatientAsync(profile.Id, reading.Id));

        var storedReading = await dbContext.Readings
            .AsNoTracking()
            .SingleAsync(item => item.Id == reading.Id);

        Assert.True(storedReading.IsDeleted);

        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task RepositoryOperations_DoNotExposeAnotherPatientsReading()
    {
        await using var dbContext = await CreateMigratedContextAsync();
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var patientAUser = User.Create();
        var patientA = PatientProfile.Create(
            patientAUser.Id,
            "Integration Test Patient A",
            new DateOnly(1990, 1, 1));

        var patientBUser = User.Create();
        var patientB = PatientProfile.Create(
            patientBUser.Id,
            "Integration Test Patient B",
            new DateOnly(1992, 2, 2));

        dbContext.Users.AddRange(patientAUser, patientBUser);
        dbContext.PatientProfiles.AddRange(patientA, patientB);
        await dbContext.SaveChangesAsync();

        var measuredAt = new DateTimeOffset(
            2026, 11, 22, 10, 30, 0, TimeSpan.Zero);

        var reading = new GlucoseReading(
            patientA.Id,
            Guid.NewGuid(),
            GlucoseMeasurement.FromEnteredValue(
                6.5m,
                GlucoseUnit.MmolPerLitre),
            new GlucoseReadingTime(measuredAt, measuredAt));

        var repository = new GlucoseReadingRepository(dbContext);
        await repository.AddOrGetByClientIdAsync(reading);

        Assert.Empty(await repository.GetForPatientAsync(patientB.Id));
        Assert.Null(await repository.GetByIdForPatientAsync(patientB.Id, reading.Id));
        Assert.False(await repository.SoftDeleteAsync(patientB.Id, reading.Id));

        Assert.NotNull(await repository.GetByIdForPatientAsync(patientA.Id, reading.Id));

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
