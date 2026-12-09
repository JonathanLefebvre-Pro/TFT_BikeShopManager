using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockBrandEntityValidator : AbstractValidator<Brand>
{
    public StockBrandEntityValidator()
    {

    }
}
