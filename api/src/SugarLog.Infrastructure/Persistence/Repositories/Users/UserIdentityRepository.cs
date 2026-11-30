using Microsoft.EntityFrameworkCore;
using SugarLog.Application.Interfaces.Users;
using SugarLog.Domain.Entities;

namespace SugarLog.Infrastructure.Persistence.Repositories.Users;

public sealed class UserIdentityRepository(SugarLogDbContext dbContext)
    : IUserIdentityRepository
{
    public async Task<Guid> GetOrCreateUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        var existingUserId = await FindUserIdAsync(
            issuer,
            subject,
            cancellationToken);

        if (existingUserId.HasValue)
        {
            return existingUserId.Value;
        }

        var user = User.Create();
        var identity = UserIdentity.Create(user.Id, issuer, subject);

        dbContext.Users.Add(user);
        dbContext.UserIdentities.Add(identity);

        try
        {
            // SaveChanges writes both records in one database transaction.
            await dbContext.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
        catch (DbUpdateException)
        {
            // A simultaneous request might have created this identity first.
            dbContext.ChangeTracker.Clear();

            var userIdCreatedByAnotherRequest = await FindUserIdAsync(
                issuer,
                subject,
                cancellationToken);

            if (userIdCreatedByAnotherRequest.HasValue)
            {
                return userIdCreatedByAnotherRequest.Value;
            }

            throw;
        }
    }

    private Task<Guid?> FindUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken)
    {
        return dbContext.UserIdentities
            .Where(identity =>
                identity.Issuer == issuer &&
                identity.Subject == subject)
            .Select(identity => (Guid?)identity.UserId)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
