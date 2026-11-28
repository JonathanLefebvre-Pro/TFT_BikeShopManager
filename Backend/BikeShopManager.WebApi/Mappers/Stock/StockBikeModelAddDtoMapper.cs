using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelAddDtoMapper : StockEntityMapperBase<BikeModel, StockBikeModelAddDto>
{
    public override BikeModel ToEntity(StockBikeModelAddDto dto)
    {
#warning : TODO : Implement
        throw new NotImplementedException();
    }
}
