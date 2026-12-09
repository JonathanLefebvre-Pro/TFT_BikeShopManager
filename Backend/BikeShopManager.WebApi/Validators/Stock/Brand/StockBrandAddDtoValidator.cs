using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Brand;

public class StockBrandAddDtoValidator : AbstractValidator<StockBrandAddDto>
{
    public StockBrandAddDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);
    }
}
