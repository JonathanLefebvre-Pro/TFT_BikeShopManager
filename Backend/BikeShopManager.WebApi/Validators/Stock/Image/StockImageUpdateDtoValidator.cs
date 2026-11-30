using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Image;

public class StockImageUpdateDtoValidator : AbstractValidator<StockImageUpdateDto>
{
    public StockImageUpdateDtoValidator()
    {
        RuleFor(dto => dto.ArticleId).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0);

        RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0);

#warning //TODO : Implement url custom validator
        RuleFor(dto => dto.Url)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(255);

        RuleFor(dto => dto.ImageName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(10);
    }
}
