using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryResponseDtoMapper : StockDtoMapperBase<Category, StockCategoryResponseDto>
{
    public override StockCategoryResponseDto ToDto(Category entity)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
