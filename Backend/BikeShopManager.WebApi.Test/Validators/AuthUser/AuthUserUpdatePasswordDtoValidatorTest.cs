using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Validators.AuthUser;

namespace BikeShopManager.WebApi.Test;

public class AuthUserUpdatePasswordDtoValidatorTest
{
    private readonly AuthUserUpdatePasswordDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(AuthUserUpdatePasswordDtoTestData.ValidCases), MemberType = typeof(AuthUserUpdatePasswordDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, AuthUserUpdatePasswordDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(AuthUserUpdatePasswordDtoTestData.InvalidCases), MemberType = typeof(AuthUserUpdatePasswordDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, AuthUserUpdatePasswordDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class AuthUserUpdatePasswordDtoFactory
{
    public static AuthUserUpdatePasswordDto Valid(Action<AuthUserUpdatePasswordDto>? customize = null)
    {
        var dto = new AuthUserUpdatePasswordDto { OldPassword = "Secret123", NewPassword = "NewSecret456" };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class AuthUserUpdatePasswordDtoTestData
{
    // Same password rule as EmployeeAddDto and LoginRequestDto
    public static TheoryData<string, AuthUserUpdatePasswordDto> ValidCases => new()
    {
        { "OldPassword de longueur minimale (5)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.OldPassword = "abcde") },
        { "OldPassword de longueur maximale (100)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.OldPassword = new string('a', 100)) },
        { "NewPassword de longueur minimale (5)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.NewPassword = "abcde") },
        { "NewPassword de longueur maximale (100)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.NewPassword = new string('a', 100)) },
        { "Changement de mot de passe", AuthUserUpdatePasswordDtoFactory.Valid() }
    };

    public static TheoryData<string, AuthUserUpdatePasswordDto> InvalidCases => new()
    {
        { "OldPassword vide", AuthUserUpdatePasswordDtoFactory.Valid(d => d.OldPassword = "") },
        { "OldPassword trop court (4)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.OldPassword = "abcd") },
        { "OldPassword trop long (101)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.OldPassword = new string('a', 101)) },
        { "NewPassword vide", AuthUserUpdatePasswordDtoFactory.Valid(d => d.NewPassword = "") },
        { "NewPassword trop court (4)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.NewPassword = "abcd") },
        { "NewPassword trop long (101)", AuthUserUpdatePasswordDtoFactory.Valid(d => d.NewPassword = new string('a', 101)) }
    };
}
