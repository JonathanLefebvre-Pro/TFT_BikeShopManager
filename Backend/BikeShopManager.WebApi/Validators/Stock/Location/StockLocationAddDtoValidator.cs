using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Location;

public class StockLocationAddDtoValidator : AbstractValidator<StockLocationAddDto>
{
    public StockLocationAddDtoValidator() { }
}
