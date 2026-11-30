using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageUpdateDtoMapper : StockEntityMapperBase<Image, StockImageUpdateDto>
{
    public override Image ToEntity(StockImageUpdateDto dto)
    {
        Image entity = new Image()
        {
            ArticleId = dto.ArticleId,
            BikeModelId = dto.BikeModelId,
            Url = dto.Url,
            ImageName = dto.ImageName,
        };
        return entity;
    }
}
