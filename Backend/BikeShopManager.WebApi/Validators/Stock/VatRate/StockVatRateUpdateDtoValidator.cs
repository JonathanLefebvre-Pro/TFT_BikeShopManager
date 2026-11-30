using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.VatRate;

public class StockVatRateUpdateDtoValidator : AbstractValidator<StockVatRateUpdateDto>
{
    public StockVatRateUpdateDtoValidator() { }
}
