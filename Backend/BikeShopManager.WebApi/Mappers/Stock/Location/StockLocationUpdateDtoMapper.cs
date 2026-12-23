using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockLocationUpdateDtoMapper : StockEntityMapperBase<Location, StockLocationUpdateDto>
{
    public override Location ToEntity(StockLocationUpdateDto dto)
    {
        Location entity = Location.Create(0, dto.Name);
        return entity;
    }
}
