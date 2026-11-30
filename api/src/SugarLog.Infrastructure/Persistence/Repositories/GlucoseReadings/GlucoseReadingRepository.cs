using Microsoft.EntityFrameworkCore;
using Npgsql;
using SugarLog.Application.Interfaces.GlucoseReadings;
using SugarLog.Domain.Entities;
using SugarLog.Infrastructure.Persistence;

namespace SugarLog.Infrastructure.Persistence.Repositories.GlucoseReadings;

public sealed class GlucoseReadingRepository(SugarLogDbContext dbContext)
    : IGlucoseReadingRepository
{
    public async Task<GlucoseReading> AddOrGetByClientIdAsync(
        GlucoseReading reading,
        CancellationToken cancellationToken = default)
    {
        // Include soft-deleted readings here so a retry cannot recreate one.
        var existing = await dbContext.Readings
            .SingleOrDefaultAsync(
                item =>
                    item.PatientProfileId == reading.PatientProfileId &&
                    item.ClientReadingId == reading.ClientReadingId,
                cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        await dbContext.Readings.AddAsync(reading, cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return reading;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException postgresException &&
                  postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // Another request may have inserted this reading after our first lookup.
            dbContext.Entry(reading).State = EntityState.Detached;

            var insertedByOtherRequest = await dbContext.Readings
                .SingleOrDefaultAsync(
                    item =>
                        item.PatientProfileId == reading.PatientProfileId &&
                        item.ClientReadingId == reading.ClientReadingId,
                    cancellationToken);

            if (insertedByOtherRequest is not null)
            {
                return insertedByOtherRequest;
            }

            throw;
        }
    }

    public async Task<IReadOnlyList<GlucoseReading>> GetForPatientAsync(
        Guid patientProfileId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Readings
            .AsNoTracking()
            .Where(reading =>
                reading.PatientProfileId == patientProfileId &&
                !reading.IsDeleted)
            .OrderByDescending(reading => reading.MeasuredAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<GlucoseReading?> GetByIdForPatientAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Readings
            .AsNoTracking()
            .SingleOrDefaultAsync(
                reading =>
                    reading.Id == readingId &&
                    reading.PatientProfileId == patientProfileId &&
                    !reading.IsDeleted,
                cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default)
    {
        var reading = await dbContext.Readings
            .SingleOrDefaultAsync(
                item =>
                    item.Id == readingId &&
                    item.PatientProfileId == patientProfileId &&
                    !item.IsDeleted,
                cancellationToken);

        if (reading is null)
        {
            return false;
        }

        reading.SoftDelete();
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
