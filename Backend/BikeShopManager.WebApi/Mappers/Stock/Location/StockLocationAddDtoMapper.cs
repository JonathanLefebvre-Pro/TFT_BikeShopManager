using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockLocationAddDtoMapper : StockEntityMapperBase<Location, StockLocationAddDto>
{
    public override Location ToEntity(StockLocationAddDto dto)
    {
        Location entity = new Location() { Name = dto.Name };
        return entity;
    }
}
