using BikeShopManager.WebApi.Dtos.Auth;
using BikeShopManager.WebApi.Validators.Auth;

namespace BikeShopManager.WebApi.Test;

public class LoginRequestDtoValidatorTest
{
    private readonly LoginRequestDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>LoginRequestDto</c> listed in
    /// <c>LoginRequestDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(LoginRequestDtoTestData.ValidCases), MemberType = typeof(LoginRequestDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, LoginRequestDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>LoginRequestDto</c> listed in
    /// <c>LoginRequestDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(LoginRequestDtoTestData.InvalidCases), MemberType = typeof(LoginRequestDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, LoginRequestDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class LoginRequestDtoFactory
{
    /// <summary>
    /// Builds a valid <c>LoginRequestDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static LoginRequestDto Valid(Action<LoginRequestDto>? customize = null)
    {
        var dto = new LoginRequestDto { Login = "marie.lambert@example.com", Password = "Secret123" };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class LoginRequestDtoTestData
{
    /// <summary>
    /// Labelled <c>LoginRequestDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    // Same password rule as EmployeeAddDto : a password accepted at creation is accepted at login
    public static TheoryData<string, LoginRequestDto> ValidCases => new()
    {
        { "Password de longueur minimale (5)", LoginRequestDtoFactory.Valid(d => d.Password = "abcde") },
        { "Password de longueur maximale (100)", LoginRequestDtoFactory.Valid(d => d.Password = new string('a', 100)) },
        { "Identifiants valides", LoginRequestDtoFactory.Valid() }
    };

    /// <summary>
    /// Labelled <c>LoginRequestDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, LoginRequestDto> InvalidCases => new()
    {
        { "Password vide", LoginRequestDtoFactory.Valid(d => d.Password = "") },
        { "Password trop court (4)", LoginRequestDtoFactory.Valid(d => d.Password = "abcd") },
        { "Password trop long (101)", LoginRequestDtoFactory.Valid(d => d.Password = new string('a', 101)) },
        { "Login vide", LoginRequestDtoFactory.Valid(d => d.Login = "") }
    };
}
