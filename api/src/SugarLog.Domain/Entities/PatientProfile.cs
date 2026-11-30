namespace SugarLog.Domain.Entities;

public sealed class PatientProfile
{
    private PatientProfile()
    {
    }

    public Guid Id { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public DateOnly DateOfBirth { get; private set; }

    public static PatientProfile Create(
        Guid ownerUserId,
        string displayName,
        DateOnly dateOfBirth)
    {
        if (ownerUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "An owner user ID is required.",
                nameof(ownerUserId));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException(
                "A patient name is required.",
                nameof(displayName));
        }

        if (dateOfBirth == default)
        {
            throw new ArgumentException(
                "A date of birth is required.",
                nameof(dateOfBirth));
        }

        return new PatientProfile
        {
            Id = Guid.NewGuid(),
            OwnerUserId = ownerUserId,
            DisplayName = displayName.Trim(),
            DateOfBirth = dateOfBirth
        };
    }

    public int GetAge(DateOnly asOfDate)
    {
        var age = asOfDate.Year - DateOfBirth.Year;

        if (DateOfBirth > asOfDate.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
