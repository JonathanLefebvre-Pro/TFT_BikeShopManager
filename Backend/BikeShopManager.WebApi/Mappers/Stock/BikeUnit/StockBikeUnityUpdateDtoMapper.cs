using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnityUpdateDtoMapper : StockEntityMapperBase<BikeUnit, StockBikeUnitUpdateDto>
{
    public override BikeUnit ToEntity(StockBikeUnitUpdateDto dto)
    {
        BikeUnit entity = BikeUnit.Create(
            0,
            dto.BikeModelId,
            dto.SerialNumber,
            dto.LocationId,
            dto.Status
        );

        return entity;
    }
}
