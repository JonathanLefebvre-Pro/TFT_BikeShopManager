using BikeShopManager.WebApi.Dtos.Auth;
using BikeShopManager.WebApi.Validators.Auth;

namespace BikeShopManager.WebApi.Test;

public class LoginRequestDtoValidatorTest
{
    private readonly LoginRequestDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(LoginRequestDtoTestData.ValidCases), MemberType = typeof(LoginRequestDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, LoginRequestDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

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
    public static LoginRequestDto Valid(Action<LoginRequestDto>? customize = null)
    {
        var dto = new LoginRequestDto { Login = "marie.lambert@example.com", Password = "Secret123" };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class LoginRequestDtoTestData
{
    // Same password rule as EmployeeAddDto : a password accepted at creation is accepted at login
    public static TheoryData<string, LoginRequestDto> ValidCases => new()
    {
        { "Password de longueur minimale (5)", LoginRequestDtoFactory.Valid(d => d.Password = "abcde") },
        { "Password de longueur maximale (100)", LoginRequestDtoFactory.Valid(d => d.Password = new string('a', 100)) },
        { "Identifiants valides", LoginRequestDtoFactory.Valid() }
    };

    public static TheoryData<string, LoginRequestDto> InvalidCases => new()
    {
        { "Password vide", LoginRequestDtoFactory.Valid(d => d.Password = "") },
        { "Password trop court (4)", LoginRequestDtoFactory.Valid(d => d.Password = "abcd") },
        { "Password trop long (101)", LoginRequestDtoFactory.Valid(d => d.Password = new string('a', 101)) },
        { "Login vide", LoginRequestDtoFactory.Valid(d => d.Login = "") }
    };
}
