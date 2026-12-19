using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Validators.Employees;

namespace BikeShopManager.WebApi.Test;

public class EmployeeAddDtoValidatorTest
{
    private readonly EmployeeAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>EmployeeAddDto</c> listed in
    /// <c>EmployeeAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(EmployeeAddDtoTestData.ValidCases), MemberType = typeof(EmployeeAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, EmployeeAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>EmployeeAddDto</c> listed in
    /// <c>EmployeeAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(EmployeeAddDtoTestData.InvalidCases), MemberType = typeof(EmployeeAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, EmployeeAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class EmployeeAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>EmployeeAddDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static EmployeeAddDto Valid(Action<EmployeeAddDto>? customize = null)
    {
        var dto = new EmployeeAddDto
        {
            Password = "Secret123",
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

public static class EmployeeAddDtoTestData
{
    /// <summary>
    /// Labelled <c>EmployeeAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, EmployeeAddDto> ValidCases => new()
    {
        { "Employé en CDI", EmployeeAddDtoFactory.Valid() },
        // SQL : CK_Employees_Contract (ContractEndAt >= HiredAt)
        { "Contrat d'un seul jour", EmployeeAddDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt) },
        { "Contrat à durée déterminée", EmployeeAddDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt.AddMonths(6)) },
        { "Password de longueur minimale (5)", EmployeeAddDtoFactory.Valid(d => d.Password = "abcde") },
        { "Password de longueur maximale (100)", EmployeeAddDtoFactory.Valid(d => d.Password = new string('a', 100)) },
        // Belgian and foreign phone numbers
        { "Téléphone mobile belge", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "0475123456") },
        { "Téléphone belge avec espaces", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 56") },
        { "Téléphone fixe belge avec / et .", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "02/123.45.67") },
        { "Téléphone belge format international", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56") },
        { "Téléphone belge préfixe 00", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "0032475123456") },
        { "Téléphone belge avec (0)", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+32 (0)2 123 45 67") },
        { "Téléphone français", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+33 6 12 34 56 78") },
        { "Téléphone britannique", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+44 20 7946 0958") },
        { "Téléphone américain", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+1 (555) 123-4567") },
        { "Employé sans téléphone", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = null) }
    };

    /// <summary>
    /// Labelled <c>EmployeeAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, EmployeeAddDto> InvalidCases => new()
    {
        { "Fin de contrat avant l'embauche", EmployeeAddDtoFactory.Valid(d => d.ContractEndAt = d.HiredAt.AddDays(-1)) },
        // Email required : it is the employee login
        { "Sans email", EmployeeAddDtoFactory.Valid(d => d.Email = null) },
        { "Email vide", EmployeeAddDtoFactory.Valid(d => d.Email = "") },
        { "Password vide", EmployeeAddDtoFactory.Valid(d => d.Password = "") },
        { "Password trop court (4)", EmployeeAddDtoFactory.Valid(d => d.Password = "abcd") },
        { "Password trop long (101)", EmployeeAddDtoFactory.Valid(d => d.Password = new string('a', 101)) },
        { "Téléphone vide", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "") },
        { "Téléphone avec lettres", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "0475 12 34 AB") },
        { "Téléphone double +", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "++32475123456") },
        { "Téléphone trop court (7 chiffres)", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "1234567") },
        { "Téléphone trop de chiffres (16)", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+1234567890123456") },
        { "Téléphone trop long (21 caractères)", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "+32 475 12 34 56 7 8 9") },
        { "Téléphone séparateurs consécutifs", EmployeeAddDtoFactory.Valid(d => d.PhoneNumber = "0475 -- 12 34 56") },
        { "RoleId à 0", EmployeeAddDtoFactory.Valid(d => d.RoleId = 0) }
    };
}
