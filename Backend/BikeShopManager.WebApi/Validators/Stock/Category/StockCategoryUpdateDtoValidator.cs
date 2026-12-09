using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Category;

public class StockCategoryUpdateDtoValidator : AbstractValidator<StockCategoryUpdateDto>
{
    public StockCategoryUpdateDtoValidator()
    {
        RuleFor(dto => dto.Name).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(50);

        RuleFor(dto => dto.Description).Cascade(CascadeMode.Stop).MaximumLength(255);

        RuleFor(dto => dto.ParentCategoryId).Cascade(CascadeMode.Stop).GreaterThan(0);

        RuleFor(dto => dto.Domain)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(50)
            .IsEnumName(typeof(ECategoryDomain), false)
            .WithMessage("Domain must be Article | Bike.");
    }
}
