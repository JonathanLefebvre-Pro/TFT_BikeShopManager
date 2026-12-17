using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Validators.Employees;

namespace BikeShopManager.WebApi.Test;

public class EmployeeUpdateDtoValidatorTest
{
    private readonly EmployeeUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>EmployeeUpdateDto</c> listed in
    /// <c>EmployeeUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(EmployeeUpdateDtoTestData.ValidCases), MemberType = typeof(EmployeeUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, EmployeeUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>EmployeeUpdateDto</c> listed in
    /// <c>EmployeeUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(EmployeeUpdateDtoTestData.InvalidCases), MemberType = typeof(EmployeeUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, EmployeeUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class EmployeeUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>EmployeeUpdateDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static EmployeeUpdateDto Valid(Action<EmployeeUpdateDto>? customize = null)
    {
        var dto = new EmployeeUpdateDto
        {

            HiredAt = new DateOnly(2024, 1, 15),
            ContractEndAt = null,
            FirstName = "Marie",
            LastName = "Lambert",
            Email = "marie.lambert@example.com",
            PhoneNumber = "0475 12 34 56",
            RoleId = 1
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class EmployeeUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>EmployeeUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, EmployeeUpdateDto> ValidCases => new()
    {
        { "Employé en CDI", EmployeeUpdateDtoFactory.Valid() },
        // SQL : CK_Employees_Contract (ContractEndAt >= HiredAt)
        { "Contrat d'un seul jour", EmployeeUpdateDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt) },
        { "Contrat à durée déterminée", EmployeeUpdateDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt.AddMonths(6)) },

        // Belgian and foreign phone numbers
        { "Téléphone mobile belge", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475123456") },
        { "Téléphone belge avec espaces", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 56") },
        { "Téléphone fixe belge avec / et .", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "02/123.45.67") },
        { "Téléphone belge format international", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56") },
        { "Téléphone belge préfixe 00", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "0032475123456") },
        { "Téléphone belge avec (0)", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 (0)2 123 45 67") },
        { "Téléphone français", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+33 6 12 34 56 78") },
        { "Téléphone britannique", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+44 20 7946 0958") },
        { "Téléphone américain", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+1 (555) 123-4567") },
        { "Employé sans téléphone", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = null) }
    };

    /// <summary>
    /// Labelled <c>EmployeeUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, EmployeeUpdateDto> InvalidCases => new()
    {
        { "Fin de contrat avant l'embauche", EmployeeUpdateDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt.AddDays(-1)) },
        // Email required : it is the employee login
        { "Sans email", EmployeeUpdateDtoFactory.Valid(d => d.Email = null) },
        { "Email vide", EmployeeUpdateDtoFactory.Valid(d => d.Email = "") },

        { "Téléphone vide", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "") },
        { "Téléphone avec lettres", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 AB") },
        { "Téléphone double +", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "++32475123456") },
        { "Téléphone trop court (7 chiffres)", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "1234567") },
        { "Téléphone trop de chiffres (16)", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+1234567890123456") },
        { "Téléphone trop long (21 caractères)", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56 7 8 9") },
        { "Téléphone séparateurs consécutifs", EmployeeUpdateDtoFactory.Valid(d => d.PhoneNumber = "0475 -- 12 34 56") },
        { "RoleId à 0", EmployeeUpdateDtoFactory.Valid(d => d.RoleId = 0) }
    };
}
