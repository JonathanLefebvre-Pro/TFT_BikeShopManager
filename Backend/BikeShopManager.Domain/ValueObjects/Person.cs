namespace BikeShopManager.Domain.ValueObjects;

public class Person : ValueObject
{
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
