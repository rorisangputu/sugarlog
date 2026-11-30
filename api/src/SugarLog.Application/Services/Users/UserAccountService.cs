using SugarLog.Application.Interfaces.Users;

namespace SugarLog.Application.Services.Users;

public sealed class UserAccountService(
    IUserIdentityRepository repository)
{
    public Task<Guid> ResolveUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issuer))
        {
            throw new ArgumentException("An issuer is required.", nameof(issuer));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("A subject is required.", nameof(subject));
        }

        return repository.GetOrCreateUserIdAsync(
            issuer,
            subject,
            cancellationToken);
    }
}
