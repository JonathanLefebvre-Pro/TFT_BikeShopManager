using System;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Extensions;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.BikeModel;

public class StockBikeModelAddDtoValidator : AbstractValidator<StockBikeModelAddDto>
{
    public StockBikeModelAddDtoValidator()
    {
        RuleFor(dto => dto.Name).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100);

        RuleFor(dto => dto.BrandId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        RuleFor(dto => dto.Model).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100);

        RuleFor(dto => dto.Description).Cascade(CascadeMode.Stop).MaximumLength(255);

        RuleFor(dto => dto.CategoryId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        // SQL : CK_*_Prices (>= 0) => a purchase price of 0 is allowed (ex : free item from a supplier)
        RuleFor(dto => dto.PurchasePriceExclVat)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true);

        RuleFor(dto => dto.SalePriceInclVat)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(10, 2, true);

        RuleFor(dto => dto.VatRateId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);

        // SQL : NVARCHAR(13), CK_BikeModels_EAN (digits only) + EAN-13 check digit
        RuleFor(dto => dto.EAN).Cascade(CascadeMode.Stop).MustBeValidEan13();
    }
}
