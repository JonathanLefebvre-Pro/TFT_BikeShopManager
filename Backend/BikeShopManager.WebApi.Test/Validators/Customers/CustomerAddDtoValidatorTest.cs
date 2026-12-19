using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Validators.Customers;

namespace BikeShopManager.WebApi.Test;

public class CustomerAddDtoValidatorTest
{
    private readonly CustomerAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>CustomerAddDto</c> listed in
    /// <c>CustomerAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(CustomerAddDtoTestData.ValidCases), MemberType = typeof(CustomerAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, CustomerAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>CustomerAddDto</c> listed in
    /// <c>CustomerAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(CustomerAddDtoTestData.InvalidCases), MemberType = typeof(CustomerAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, CustomerAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class CustomerAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>CustomerAddDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static CustomerAddDto Valid(Action<CustomerAddDto>? customize = null)
    {
        var dto = new CustomerAddDto
        {
            FirstName = "Jean",
            LastName = "Dupont",
            Email = "jean.dupont@example.com",
            PhoneNumber = "0475 12 34 56"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class CustomerAddDtoTestData
{
    /// <summary>
    /// Labelled <c>CustomerAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, CustomerAddDto> ValidCases => new()
    {
        { "Client complet", CustomerAddDtoFactory.Valid() },
        // Email optional for a customer (SQL : Email NULL)
        { "Client sans email", CustomerAddDtoFactory.Valid(d => d.Email = null) },
        // Belgian and foreign phone numbers
        { "Téléphone mobile belge", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "0475123456") },
        { "Téléphone belge avec espaces", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 56") },
        { "Téléphone fixe belge avec / et .", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "02/123.45.67") },
        { "Téléphone belge format international", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56") },
        { "Téléphone belge préfixe 00", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "0032475123456") },
        { "Téléphone belge avec (0)", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+32 (0)2 123 45 67") },
        { "Téléphone français", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+33 6 12 34 56 78") },
        { "Téléphone britannique", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+44 20 7946 0958") },
        { "Téléphone américain", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+1 (555) 123-4567") },
        { "Sans téléphone", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = null) },
        { "Client minimal", CustomerAddDtoFactory.Valid(d => { d.Email = null; d.PhoneNumber = null; }) }
    };

    /// <summary>
    /// Labelled <c>CustomerAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, CustomerAddDto> InvalidCases => new()
    {
        { "Email vide (envoyer null pour aucun email)", CustomerAddDtoFactory.Valid(d => d.Email = "") },
        { "Email invalide", CustomerAddDtoFactory.Valid(d => d.Email = "pas-un-email") },
        { "Téléphone vide", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "") },
        { "Téléphone avec lettres", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 AB") },
        { "Téléphone double +", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "++32475123456") },
        { "Téléphone trop court (7 chiffres)", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "1234567") },
        { "Téléphone trop de chiffres (16)", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+1234567890123456") },
        { "Téléphone trop long (21 caractères)", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56 7 8 9") },
        { "Téléphone séparateurs consécutifs", CustomerAddDtoFactory.Valid(d => d.PhoneNumber = "0475 -- 12 34 56") },
        { "FirstName vide", CustomerAddDtoFactory.Valid(d => d.FirstName = "") }
    };
}
