using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageAddDtoMapper : StockEntityMapperBase<Image, StockImageAddDto>
{
    public override Image ToEntity(StockImageAddDto dto)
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
