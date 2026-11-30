using SugarLog.Application.Interfaces.PatientProfiles;
using SugarLog.Domain.Entities;

namespace SugarLog.Application.Services.PatientProfiles;

public sealed class PatientProfileService(
    IPatientProfileRepository repository)
{
    public async Task<PatientProfile> CreateAsync(
        Guid ownerUserId,
        string displayName,
        DateOnly dateOfBirth,
        CancellationToken cancellationToken = default)
    {
        var existingProfile = await repository.GetByOwnerUserIdAsync(
            ownerUserId,
            cancellationToken);

        if (existingProfile is not null)
        {
            throw new InvalidOperationException(
                "This account already has a patient profile.");
        }

        var profile = PatientProfile.Create(
            ownerUserId,
            displayName,
            dateOfBirth);

        await repository.AddAsync(profile, cancellationToken);

        return profile;
    }

    public Task<PatientProfile?> GetForOwnerAsync(
        Guid ownerUserId,
        CancellationToken cancellationToken = default)
    {
        return repository.GetByOwnerUserIdAsync(
            ownerUserId,
            cancellationToken);
    }
}
