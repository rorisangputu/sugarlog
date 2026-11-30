using SugarLog.Application.Interfaces.GlucoseReadings;
using SugarLog.Domain;
using SugarLog.Domain.Entities;

namespace SugarLog.Application.Services.GlucoseReadings;

public sealed class GlucoseReadingService(
    IGlucoseReadingRepository repository)
{
    public Task<GlucoseReading> CreateAsync(
        Guid patientProfileId,
        Guid clientReadingId,
        GlucoseMeasurement measurement,
        GlucoseReadingTime readingTime,
        CancellationToken cancellationToken = default)
    {
        var reading = new GlucoseReading(
            patientProfileId,
            clientReadingId,
            measurement,
            readingTime);

        return repository.AddOrGetByClientIdAsync(
            reading,
            cancellationToken);
    }

    public Task<IReadOnlyList<GlucoseReading>> GetForPatientAsync(
        Guid patientProfileId,
        CancellationToken cancellationToken = default)
    {
        return repository.GetForPatientAsync(
            patientProfileId,
            cancellationToken);
    }

    public Task<GlucoseReading?> GetByIdForPatientAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default)
    {
        return repository.GetByIdForPatientAsync(
            patientProfileId,
            readingId,
            cancellationToken);
    }

    public Task<bool> SoftDeleteAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default)
    {
        return repository.SoftDeleteAsync(
            patientProfileId,
            readingId,
            cancellationToken);
    }
}
