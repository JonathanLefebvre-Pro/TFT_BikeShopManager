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
            .MinimumLength(2)
            .MaximumLength(50);

        // SQL : CK_VatRates_Rate => 0 <= Rate <= 100 (0 is allowed, ex : 0% VAT exemption)
        RuleFor(dto => dto.Rate)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(0, 100)
            .PrecisionScale(5, 2, true);
    }
}
