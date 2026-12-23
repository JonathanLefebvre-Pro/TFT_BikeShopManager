using BikeShopManager.Domain.Interfaces;
using BikeShopManager.Domain.ValueObjects;

namespace BikeShopManager.Domain.Entities.Shared;

public sealed class User : Entity, IAudit
{
    private User(int id, Person person, Contact contact, Address address)
        : base(id)
    {
        Person = person;
        Contact = contact;
        Address = address;
    }

    public Person Person { get; private set; }
    public Contact Contact { get; private set; }
    public Address Address { get; private set; }
    public bool AllowMarketing { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static User Create(
        Person person,
        Contact contact,
        Address address,
        bool allowMarketing
    )
    {
        //TODO : Validate inputs
        User user = new User(0, person, contact, address);
        user.AllowMarketing = allowMarketing;
        //TODO : Raise domain event

        return user;
    }

    public void UpdatePerson(Person person)
    {
        Person = person;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateContact(Contact contact)
    {
        Contact = contact;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateAddress(Address address)
    {
        Address = address;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateAllowMarketing(bool allow)
    {
        AllowMarketing = allow;
        UpdatedAt = DateTime.UtcNow;
    }
}
