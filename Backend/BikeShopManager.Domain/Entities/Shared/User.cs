using BikeShopManager.Domain.Entities.Shared;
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

    public Person Person { get; private set; } = default!;
    public Contact Contact { get; private set; }
    public Address Address { get; private set; }
    public bool AllowMarketing { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static User Create(int id, Person person, Contact contact, Address address)
    {
        //TODO : Validate inputs
        User user = new User(id, person, contact, address);

        //TODO : Raise domain event

        return user;
    }

    public void Update()
    {
        throw new NotImplementedException();

        UpdatedAt = DateTime.UtcNow;
    }
}
