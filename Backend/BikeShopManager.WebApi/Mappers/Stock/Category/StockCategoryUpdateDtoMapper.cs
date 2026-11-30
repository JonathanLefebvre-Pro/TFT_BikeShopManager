using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryUpdateDtoMapper : StockEntityMapperBase<Category, StockCategoryUpdateDto>
{
    public override Category ToEntity(StockCategoryUpdateDto dto)
    {
        Category entity = new Category()
        {
            Name = dto.Name,
            Description = dto.Description,
            ParentCategoryId = dto.ParentCategoryId,
            Domain = dto.Domain,
        };
        return entity;
    }
}
