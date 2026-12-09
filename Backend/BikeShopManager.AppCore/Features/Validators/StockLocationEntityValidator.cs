using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockLocationEntityValidator : AbstractValidator<Location>
{
    public StockLocationEntityValidator() { }
}
