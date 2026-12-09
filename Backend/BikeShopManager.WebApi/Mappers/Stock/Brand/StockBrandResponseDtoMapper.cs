using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBrandResponseDtoMapper : StockDtoMapperBase<Brand, StockBrandResponseDto>
{
    public override StockBrandResponseDto ToDto(Brand entity)
    {
        StockBrandResponseDto dto = new StockBrandResponseDto()
        {
            Id = entity.Id,
            Name = entity.Name,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };
        return dto;
    }
}
