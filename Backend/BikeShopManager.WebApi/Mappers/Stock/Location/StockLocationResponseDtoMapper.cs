using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockLocationResponseDtoMapper : StockDtoMapperBase<Location, StockLocationResponseDto>
{
    public override StockLocationResponseDto ToDto(Location entity)
    {
        StockLocationResponseDto dto = new StockLocationResponseDto()
        {
            Id = entity.Id,
            Name = entity.Name,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };
        return dto;
    }
}
