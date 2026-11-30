namespace SugarLog.Domain.Entities;

public sealed class User
{
    private User()
    {
    }

    public Guid Id { get; private set; }

    public static User Create()
    {
        return new User
        {
            Id = Guid.NewGuid()
        };
    }
}
