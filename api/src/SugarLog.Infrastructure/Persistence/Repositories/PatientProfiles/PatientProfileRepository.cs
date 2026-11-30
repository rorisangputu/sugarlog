using Microsoft.EntityFrameworkCore;
using SugarLog.Application.Interfaces.PatientProfiles;
using SugarLog.Domain.Entities;
using SugarLog.Infrastructure.Persistence;

namespace SugarLog.Infrastructure.Persistence.Repositories.PatientProfiles;

public sealed class PatientProfileRepository(SugarLogDbContext dbContext)
    : IPatientProfileRepository
{
    public async Task AddAsync(
        PatientProfile profile,
        CancellationToken cancellationToken = default)
    {
        await dbContext.PatientProfiles.AddAsync(profile, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<PatientProfile?> GetByOwnerUserIdAsync(
        Guid ownerUserId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.PatientProfiles
            .SingleOrDefaultAsync(
                profile => profile.OwnerUserId == ownerUserId,
                cancellationToken);
    }
}
