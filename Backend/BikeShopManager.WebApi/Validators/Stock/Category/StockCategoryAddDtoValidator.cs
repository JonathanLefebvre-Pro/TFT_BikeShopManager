using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Category;

public class StockCategoryAddDtoValidator : AbstractValidator<StockCategoryAddDto>
{
    public StockCategoryAddDtoValidator() { }
}
