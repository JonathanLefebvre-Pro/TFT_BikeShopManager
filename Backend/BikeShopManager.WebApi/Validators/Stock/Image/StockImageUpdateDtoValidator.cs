using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Image;

public class StockImageUpdateDtoValidator : AbstractValidator<StockImageUpdateDto>
{
    public StockImageUpdateDtoValidator()
    {
        // SQL : CK_Images_SingleOwner => an image belongs to exactly one owner :
        // an Article OR a BikeModel (not both, not none)
        RuleFor(dto => dto.ArticleId)
            .Must((dto, articleId) => (articleId is null) != (dto.BikeModelId is null))
            .WithMessage("Exactly one of ArticleId or BikeModelId must be set.");

        // Ids must be positive when set (comparison validators skip null values)
        RuleFor(dto => dto.ArticleId).GreaterThan(0);

        RuleFor(dto => dto.BikeModelId).GreaterThan(0);

        RuleFor(dto => dto.Url)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(255)
            // Absolute url with an http or https scheme (ex : https://www.example.com/image.jpg)
            .Must(url =>
                Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            )
            .WithMessage("Url must be a valid http(s) url.");

        RuleFor(dto => dto.ImageName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}
