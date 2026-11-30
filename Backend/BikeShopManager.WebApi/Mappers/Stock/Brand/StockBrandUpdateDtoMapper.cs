using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBrandUpdateDtoMapper : StockEntityMapperBase<Brand, StockBrandUpdateDto>
{
    public override Brand ToEntity(StockBrandUpdateDto dto)
    {
        Brand entity = new Brand() { Name = dto.Name };
        return entity;
    }
}
