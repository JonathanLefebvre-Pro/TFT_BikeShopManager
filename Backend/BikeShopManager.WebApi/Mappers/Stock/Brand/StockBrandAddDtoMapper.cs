using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBrandAddDtoMapper : StockEntityMapperBase<Brand, StockBrandAddDto>
{
    public override Brand ToEntity(StockBrandAddDto dto)
    {
        Brand entity = Brand.Create(0, dto.Name);
        return entity;
    }
}
