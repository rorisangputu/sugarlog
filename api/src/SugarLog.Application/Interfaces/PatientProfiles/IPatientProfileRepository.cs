using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SugarLog.Domain.Entities;

namespace SugarLog.Application.Interfaces.PatientProfiles
{

    public interface IPatientProfileRepository
    {
        Task AddAsync(
            PatientProfile profile,
            CancellationToken cancellationToken = default);

        Task<PatientProfile?> GetByOwnerUserIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken = default);
    }
}
