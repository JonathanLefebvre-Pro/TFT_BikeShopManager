using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Location;

public class StockLocationUpdateDtoValidator : AbstractValidator<StockLocationUpdateDto>
{
    public StockLocationUpdateDtoValidator() { }
}
