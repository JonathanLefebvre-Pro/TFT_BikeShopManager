using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnityUpdateDtoMapper : StockEntityMapperBase<BikeUnit, StockBikeUnitUpdateDto>
{
    public override BikeUnit ToEntity(StockBikeUnitUpdateDto dto)
    {
        BikeUnit entity = new BikeUnit()
        {
            BikeModelId = dto.BikeModelId,
            SerialNumber = dto.SerialNumber,
            LocationId = dto.LocationId,
            Status = dto.Status,
        };

        return entity;
    }
}
