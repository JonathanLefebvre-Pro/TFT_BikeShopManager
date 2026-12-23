using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects;

public class Contact : ValueObject
{
    public Contact() { }
    public Contact(Contact contact)
    {
        Email = contact.Email;
        PhoneNumber = contact.PhoneNumber;
    }

    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Email;
        yield return PhoneNumber;
    }
}
