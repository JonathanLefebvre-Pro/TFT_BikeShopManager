using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnitResponseDtoMapper : StockDtoMapperBase<BikeUnit, StockBikeUnitResponseDto>
{
    public override StockBikeUnitResponseDto ToDto(BikeUnit entity)
    {
        StockBikeUnitResponseDto dto = new StockBikeUnitResponseDto()
        {
            Id = entity.Id,
            BikeModelId = entity.BikeModelId,
            SerialNumber = entity.SerialNumber,
            LocationId = entity.LocationId,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };

        return dto;
    }
}
