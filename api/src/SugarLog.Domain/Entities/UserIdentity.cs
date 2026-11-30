namespace SugarLog.Domain.Entities;

public sealed class UserIdentity
{
    private UserIdentity()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    // Together, Issuer and Subject identify this login.
    public string Issuer { get; private set; } = string.Empty;

    public string Subject { get; private set; } = string.Empty;

    public static UserIdentity Create(
        Guid userId,
        string issuer,
        string subject)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user ID is required.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(issuer))
        {
            throw new ArgumentException("An issuer is required.", nameof(issuer));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("A subject is required.", nameof(subject));
        }

        return new UserIdentity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Issuer = issuer,
            Subject = subject
        };
    }
}
