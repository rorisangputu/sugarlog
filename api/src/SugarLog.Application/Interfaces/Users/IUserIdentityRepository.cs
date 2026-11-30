namespace SugarLog.Application.Interfaces.Users;

public interface IUserIdentityRepository
{
    Task<Guid> GetOrCreateUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default);
}
