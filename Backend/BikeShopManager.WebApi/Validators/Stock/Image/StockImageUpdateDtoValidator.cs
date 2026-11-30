using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Image;

public class StockImageUpdateDtoValidator : AbstractValidator<StockImageUpdateDto>
{
    public StockImageUpdateDtoValidator() { }
}
