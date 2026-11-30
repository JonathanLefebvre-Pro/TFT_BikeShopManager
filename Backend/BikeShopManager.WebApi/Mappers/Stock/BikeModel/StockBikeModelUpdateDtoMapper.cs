using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelUpdateDtoMapper
    : StockEntityMapperBase<BikeModel, StockBikeModelUpdateDto>
{
    public override BikeModel ToEntity(StockBikeModelUpdateDto dto)
    {
#warning : TODO : Implement
        throw new NotImplementedException();
    }
}
