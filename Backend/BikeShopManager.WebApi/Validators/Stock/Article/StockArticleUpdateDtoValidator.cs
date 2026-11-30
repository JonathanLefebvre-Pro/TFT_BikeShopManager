using BikeShopManager.WebApi.Dtos.Stock;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Stock.Article;

public class StockArticleUpdateDtoValidator : AbstractValidator<StockArticleUpdateDto>
{
    public StockArticleUpdateDtoValidator() { }
}
