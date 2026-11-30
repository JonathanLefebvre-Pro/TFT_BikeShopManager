using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryAddDtoMapper : StockEntityMapperBase<Category, StockCategoryAddDto>
{
    public override Category ToEntity(StockCategoryAddDto dto)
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
