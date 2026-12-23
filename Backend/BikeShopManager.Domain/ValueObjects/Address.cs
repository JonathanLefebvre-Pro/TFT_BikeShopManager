using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects;

public sealed class Address : ValueObject
{
    public Address() { }

    public Address(Address address)
    {
        Street = address.Street;
        City = address.City;
        ZipCode = address.ZipCode;
        Country = address.Country;
    }

    public string? Street { get; init; }
    public string? City { get; init; }
    public string? ZipCode { get; init; }
    public string? Country { get; init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Street;
        yield return City;
        yield return ZipCode;
        yield return Country;
    }
}
