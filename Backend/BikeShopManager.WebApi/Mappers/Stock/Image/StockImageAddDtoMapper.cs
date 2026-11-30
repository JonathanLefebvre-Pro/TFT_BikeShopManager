using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageAddDtoMapper : StockEntityMapperBase<Image, StockImageAddDto>
{
    public override Image ToEntity(StockImageAddDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
