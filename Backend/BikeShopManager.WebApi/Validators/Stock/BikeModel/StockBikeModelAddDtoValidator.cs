using System;
using BikeShopManager.WebApi.Dtos.Stock;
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

#warning //TODO : Implement custom validation for EAN
        RuleFor(dto => dto.EAN).Cascade(CascadeMode.Stop).MaximumLength(13);
    }
}
