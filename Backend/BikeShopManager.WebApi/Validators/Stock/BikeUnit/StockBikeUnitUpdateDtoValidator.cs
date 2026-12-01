using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.BikeUnit;

public class StockBikeUnitUpdateDtoValidator : AbstractValidator<StockBikeUnitUpdateDto>
{
    public StockBikeUnitUpdateDtoValidator()
    {
        RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.SerialNumber).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100);

        RuleFor(dto => dto.LocationId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(50)
            .IsEnumName(typeof(EBikeUnitStatus), true);
    }
}
