using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageUpdateDtoMapper : StockEntityMapperBase<Image, StockImageUpdateDto>
{
    public override Image ToEntity(StockImageUpdateDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
