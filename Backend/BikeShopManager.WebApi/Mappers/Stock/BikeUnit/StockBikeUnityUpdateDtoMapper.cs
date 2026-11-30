using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnityUpdateDtoMapper : StockEntityMapperBase<BikeUnit, StockBikeUnitUpdateDto>
{
    public override BikeUnit ToEntity(StockBikeUnitUpdateDto dto)
    {
#warning : TODO : Implement
        throw new NotImplementedException();
    }
}
