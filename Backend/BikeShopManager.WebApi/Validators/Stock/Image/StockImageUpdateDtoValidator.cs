using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Image;

public class StockImageUpdateDtoValidator : AbstractValidator<StockImageUpdateDto>
{
    public StockImageUpdateDtoValidator()
    {
        When(
            dto => dto.ArticleId is not null && dto.BikeModelId is null,
            () =>
            {
                RuleFor(dto => dto.ArticleId).Cascade(CascadeMode.Stop).GreaterThan(0);
            }
        );

        When(
            dto => dto.BikeModelId is not null && dto.ArticleId is null,
            () =>
            {
                RuleFor(dto => dto.BikeModelId).Cascade(CascadeMode.Stop).GreaterThan(0);
            }
        );

        RuleFor(dto => dto.Url)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(255)
            .Matches(
                @"^[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,63}\b(?:[-a-zA-Z0-9()@:%_\+.~#?&\/=]*)$"
            );

        RuleFor(dto => dto.ImageName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}
