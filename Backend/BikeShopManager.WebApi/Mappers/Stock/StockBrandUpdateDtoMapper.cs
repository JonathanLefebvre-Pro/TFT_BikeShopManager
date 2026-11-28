using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBrandUpdateDtoMapper : StockEntityMapperBase<Brand, StockBrandUpdateDto>
{
    public override Brand ToEntity(StockBrandUpdateDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
