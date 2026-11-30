using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryResponseDtoMapper : StockDtoMapperBase<Category, StockCategoryResponseDto>
{
    public override StockCategoryResponseDto ToDto(Category entity)
    {
        StockCategoryResponseDto dto = new StockCategoryResponseDto()
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            ParentCategoryId = entity.ParentCategoryId,
            Domain = entity.Domain,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };
        return dto;
    }
}
