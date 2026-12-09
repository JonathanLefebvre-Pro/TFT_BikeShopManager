using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Location;

public class StockLocationUpdateDtoValidator : AbstractValidator<StockLocationUpdateDto>
{
    public StockLocationUpdateDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(50);
    }
}
