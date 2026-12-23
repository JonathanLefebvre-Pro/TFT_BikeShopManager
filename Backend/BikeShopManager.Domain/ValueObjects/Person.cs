using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects;

public class Person : ValueObject
{
    public Person(string firstName, string lastname)
    {
        FirstName = firstName;
        LastName = lastname;
    }

    public string FirstName { get; init; }
    public string LastName { get; init; }
    public DateOnly? BirthDate { get; init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return FirstName;
        yield return LastName;
        yield return BirthDate;
    }
}
