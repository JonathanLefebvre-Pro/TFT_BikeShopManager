using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Brand;

public class StockBrandUpdateDtoValidator : AbstractValidator<StockBrandUpdateDto>
{
    public StockBrandUpdateDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(50);
    }
}
