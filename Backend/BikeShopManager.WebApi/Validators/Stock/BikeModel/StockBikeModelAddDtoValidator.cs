using System;
using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.BikeModel;

public class StockBikeModelAddDtoValidator : AbstractValidator<StockBikeModelAddDto>
{
    public StockBikeModelAddDtoValidator() { }
}
