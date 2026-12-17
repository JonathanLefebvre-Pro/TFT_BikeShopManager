using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Validators.Customers;

namespace BikeShopManager.WebApi.Test;

public class CustomerUpdateDtoValidatorTest
{
    private readonly CustomerUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>CustomerUpdateDto</c> listed in
    /// <c>CustomerUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(CustomerUpdateDtoTestData.ValidCases), MemberType = typeof(CustomerUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, CustomerUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>CustomerUpdateDto</c> listed in
    /// <c>CustomerUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(CustomerUpdateDtoTestData.InvalidCases), MemberType = typeof(CustomerUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, CustomerUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class CustomerUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>CustomerUpdateDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static CustomerUpdateDto Valid(Action<CustomerUpdateDto>? customize = null)
    {
        var dto = new CustomerUpdateDto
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

public static class CustomerUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>CustomerUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, CustomerUpdateDto> ValidCases => new()
    {
        { "Client complet", CustomerUpdateDtoFactory.Valid() },
        // Email optional for a customer (SQL : Email NULL)
        { "Client sans email", CustomerUpdateDtoFactory.Valid(d => d.Email = null) },
        // Belgian and foreign phone numbers
        { "Téléphone mobile belge", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475123456") },
        { "Téléphone belge avec espaces", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 56") },
        { "Téléphone fixe belge avec / et .", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "02/123.45.67") },
        { "Téléphone belge format international", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56") },
        { "Téléphone belge préfixe 00", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "0032475123456") },
        { "Téléphone belge avec (0)", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 (0)2 123 45 67") },
        { "Téléphone français", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+33 6 12 34 56 78") },
        { "Téléphone britannique", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+44 20 7946 0958") },
        { "Téléphone américain", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+1 (555) 123-4567") },
        { "Sans téléphone", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = null) },
        { "Client minimal", CustomerUpdateDtoFactory.Valid(d => { d.Email = null; d.PhoneNumber = null; }) }
    };

    /// <summary>
    /// Labelled <c>CustomerUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, CustomerUpdateDto> InvalidCases => new()
    {
        { "Email vide (envoyer null pour aucun email)", CustomerUpdateDtoFactory.Valid(d => d.Email = "") },
        { "Email invalide", CustomerUpdateDtoFactory.Valid(d => d.Email = "pas-un-email") },
        { "Téléphone vide", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "") },
        { "Téléphone avec lettres", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 AB") },
        { "Téléphone double +", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "++32475123456") },
        { "Téléphone trop court (7 chiffres)", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "1234567") },
        { "Téléphone trop de chiffres (16)", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+1234567890123456") },
        { "Téléphone trop long (21 caractères)", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56 7 8 9") },
        { "Téléphone séparateurs consécutifs", CustomerUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 -- 12 34 56") },
        { "FirstName vide", CustomerUpdateDtoFactory.Valid(d => d.FirstName = "") }
    };
}
