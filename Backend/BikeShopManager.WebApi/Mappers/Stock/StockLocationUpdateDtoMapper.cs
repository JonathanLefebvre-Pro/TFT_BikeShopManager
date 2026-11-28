using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockLocationUpdateDtoMapper : StockEntityMapperBase<Location, StockLocationUpdateDto>
{
    public override Location ToEntity(StockLocationUpdateDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
