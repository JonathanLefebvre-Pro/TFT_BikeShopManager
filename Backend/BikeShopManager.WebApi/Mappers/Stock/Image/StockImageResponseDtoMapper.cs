using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageResponseDtoMapper : StockDtoMapperBase<Image, StockImageResponseDto>
{
    public override StockImageResponseDto ToDto(Image entity)
    {
        StockImageResponseDto dto = new StockImageResponseDto()
        {
            Id = entity.Id,
            ArticleId = entity.ArticleId,
            BikeModelId = entity.BikeModelId,
            Url = entity.Url,
            ImageName = entity.ImageName,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };
        return dto;
    }
}
