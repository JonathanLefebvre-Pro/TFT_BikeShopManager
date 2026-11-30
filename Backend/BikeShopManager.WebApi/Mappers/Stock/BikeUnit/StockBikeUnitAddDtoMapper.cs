using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnitAddDtoMapper : StockEntityMapperBase<BikeUnit, StockBikeUnitAddDto>
{
    public override BikeUnit ToEntity(StockBikeUnitAddDto dto)
    {
#warning : TODO : Implement
        throw new NotImplementedException();
    }
}
