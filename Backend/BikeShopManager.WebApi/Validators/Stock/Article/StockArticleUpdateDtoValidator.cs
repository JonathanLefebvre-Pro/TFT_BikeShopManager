using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Article;

public class StockArticleUpdateDtoValidator : AbstractValidator<StockArticleUpdateDto>
{
    public StockArticleUpdateDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(dto => dto.BrandId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.Description).MaximumLength(255);

        RuleFor(dto => dto.CategoryId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.PurchasePriceExclVat)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true);

        RuleFor(dto => dto.SalePriceInclVat)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true);

        RuleFor(dto => dto.VatRateId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.AvailableQuantity)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0);

        RuleFor(dto => dto.MinQuantity)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0);

        RuleFor(dto => dto.MaxQuantity)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(0, 9999)
            .GreaterThan(dto => dto.MinQuantity);

        RuleFor(dto => new { dto.MinQuantity, dto.MaxQuantity })
            .Cascade(CascadeMode.Stop)
            .Must(q => q.MaxQuantity >= q.MinQuantity)
            .WithMessage("MaxQuantity must be greater than or equal to MinQuantity");

        RuleFor(dto => dto.EAN).Cascade(CascadeMode.Stop).MaximumLength(13).Matches(@"^[0-9]{13}$");
    }
}
