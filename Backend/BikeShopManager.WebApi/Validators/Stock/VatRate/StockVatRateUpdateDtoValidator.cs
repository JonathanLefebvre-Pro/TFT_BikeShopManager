using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.VatRate;

public class StockVatRateUpdateDtoValidator : AbstractValidator<StockVatRateUpdateDto>
{
    public StockVatRateUpdateDtoValidator()
    {
        RuleFor(dto => dto.Label)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(50);

        RuleFor(dto => dto.Rate)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .InclusiveBetween(0, 100)
            .PrecisionScale(5, 2, true);
        ;
    }
}
