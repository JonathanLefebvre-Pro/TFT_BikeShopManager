using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Extensions;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.AuthUser;

public class AuthUserUpdatePasswordDtoValidator : AbstractValidator<AuthUserUpdatePasswordDto>
{
    public AuthUserUpdatePasswordDtoValidator()
    {
        RuleFor(dto => dto.NewPassword)
            .Cascade(CascadeMode.Stop)
            .MustBeValidPassword();

        RuleFor(dto => dto.OldPassword)
            .Cascade(CascadeMode.Stop)
            .MustBeValidPassword();
    }
}
