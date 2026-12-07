using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Extensions;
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

        // SQL : CK_*_Prices (>= 0) => a purchase price of 0 is allowed (ex : free item from a supplier)
        RuleFor(dto => dto.PurchasePriceExclVat)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true);

        // SQL : CK_Articles_Prices (>= 0), DECIMAL(10, 2)
        // Business rule : no sale at a loss => the sale price (incl. VAT) must be greater than
        // or equal to the purchase price (excl. VAT). Simple comparison, VAT is not deducted.
        RuleFor(dto => dto.SalePriceInclVat)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true)
            .GreaterThanOrEqualTo(dto => dto.PurchasePriceExclVat)
            .WithMessage("SalePriceInclVat must be greater than or equal to PurchasePriceExclVat.");

        RuleFor(dto => dto.VatRateId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        // SQL : DEFAULT 0 and CK_Articles_Quantities (>= 0) => 0 is a valid quantity
        // Business rule : the available stock cannot exceed the maximum quantity (when defined)
        RuleFor(dto => dto.AvailableQuantity)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(dto => dto.MaxQuantity!.Value)
            .When(dto => dto.MaxQuantity is not null, ApplyConditionTo.CurrentValidator)
            .WithMessage("AvailableQuantity must be less than or equal to MaxQuantity.");

        // SQL : DEFAULT 0 and CK_Articles_Quantities (>= 0) => 0 is a valid quantity
        RuleFor(dto => dto.MinQuantity).GreaterThanOrEqualTo(0);

        // SQL : CK_Articles_Quantities (MaxQuantity IS NULL OR MaxQuantity >= MinQuantity)
        // A null MaxQuantity means "no maximum" : comparison validators skip null values
        RuleFor(dto => dto.MaxQuantity)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(0, 9999)
            .GreaterThanOrEqualTo(dto => dto.MinQuantity)
            .WithMessage("MaxQuantity must be greater than or equal to MinQuantity.");

        // SQL : NVARCHAR(13), CK_Articles_EAN (digits only) + EAN-13 check digit
        RuleFor(dto => dto.EAN).Cascade(CascadeMode.Stop).MustBeValidEan13();
    }
}
