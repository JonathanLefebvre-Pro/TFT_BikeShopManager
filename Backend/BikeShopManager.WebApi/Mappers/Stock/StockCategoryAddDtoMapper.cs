using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryAddDtoMapper : StockEntityMapperBase<Category, StockCategoryAddDto>
{
    public override Category ToEntity(StockCategoryAddDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
