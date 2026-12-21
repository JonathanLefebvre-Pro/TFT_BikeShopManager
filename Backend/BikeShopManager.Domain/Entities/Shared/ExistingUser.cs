using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.Domain.Entities.Shared;

public sealed class ExistingUser : Entity
{
    private ExistingUser(
        int id,
        string firstName,
        string lastName,
        string? email,
        DateOnly? birthDate
    )
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        BirthDate = birthDate;
    }

    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? Email { get; private set; }
    public DateOnly? BirthDate { get; private set; }

    public static ExistingUser Create(
        int id,
        string firstName,
        string lastName,
        string? email,
        DateOnly? birthDate
    )
    {
        ExistingUser existingUser = new ExistingUser(id, firstName, lastName, email, birthDate);

        return existingUser;
    }
}
