using BikeShopManager.Domain.ValueObjects;

namespace BikeShopManager.Domain.Entities.Shared;

public sealed class ExistingUser : Entity
{
    private ExistingUser(int id, Person person, Contact contact)
        : base(id)
    {
        Person = person;
        Contact = contact;
    }

    public Person Person { get; private set; }
    public Contact Contact { get; private set; }

    public static ExistingUser Create(int id, Person person, Contact contact)
    {
        ExistingUser existingUser = new ExistingUser(id, person, contact);

        return existingUser;
    }
}
