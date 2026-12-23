using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockArticleUpdateDtoMapper : StockEntityMapperBase<Article, StockArticleUpdateDto>
{
    public override Article ToEntity(StockArticleUpdateDto dto)
    {
        Article entity = Article.Create(
            0,
            dto.Name,
            dto.BrandId,
            dto.Description,
            dto.CategoryId,
            dto.PurchasePriceExclVat,
            dto.SalePriceInclVat,
            dto.VatRateId,
            dto.AvailableQuantity,
            dto.MinQuantity,
            dto.MaxQuantity,
            dto.EAN
        );

        return entity;
    }
}
