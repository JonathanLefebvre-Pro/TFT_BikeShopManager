using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects;

public class Person : ValueObject
{
    public Person(string firstName, string lastname)
    {
        FirstName = firstName;
        LastName = lastname;
    }

    public Person(Person person)
    {
        FirstName = person.FirstName;
        LastName = person.LastName;
        BirthDate = person.BirthDate;
    }

    public string FirstName { get; private init; }
    public string LastName { get; private init; }
    public DateOnly? BirthDate { get; init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return FirstName;
        yield return LastName;
        yield return BirthDate;
    }
}
