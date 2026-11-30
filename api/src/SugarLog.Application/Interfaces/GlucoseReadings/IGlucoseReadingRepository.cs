using SugarLog.Domain.Entities;

namespace SugarLog.Application.Interfaces.GlucoseReadings;

public interface IGlucoseReadingRepository
{
    // A retry with the same client ID returns the existing reading.
    Task<GlucoseReading> AddOrGetByClientIdAsync(
        GlucoseReading reading,
        CancellationToken cancellationToken = default);

    // Returns active readings for this patient, newest first.
    Task<IReadOnlyList<GlucoseReading>> GetForPatientAsync(
        Guid patientProfileId,
        CancellationToken cancellationToken = default);

    // Returns an active reading only if it belongs to this patient.
    Task<GlucoseReading?> GetByIdForPatientAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default);

    // Returns false if it doesn't exist, is already deleted, or belongs to another patient.
    Task<bool> SoftDeleteAsync(
        Guid patientProfileId,
        Guid readingId,
        CancellationToken cancellationToken = default);
}
