using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Image;

public class StockImageUpdateDtoValidator : AbstractValidator<StockImageUpdateDto>
{
    public StockImageUpdateDtoValidator()
    {
        When(dto => dto.ArticleId is null && dto.BikeModelId is null, () =>
        {
            RuleFor(dto => dto.ArticleId).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("ArticleId cannot be null or empty");
            RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("BikeModelId cannot be null or empty");
        });

        When(dto => dto.ArticleId is not null, () =>
        {
            RuleFor(dto => dto.ArticleId).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0);
            RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).Empty();
        });

        When(dto => dto.BikeModelId is not null, () =>
        {
            RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0);
            RuleFor(dto => dto.ArticleId).Cascade(CascadeMode.Stop).Empty();
        });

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
