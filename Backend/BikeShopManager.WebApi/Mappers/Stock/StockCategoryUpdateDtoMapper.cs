using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryUpdateDtoMapper : StockEntityMapperBase<Category, StockCategoryUpdateDto>
{
    public override Category ToEntity(StockCategoryUpdateDto dto)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
