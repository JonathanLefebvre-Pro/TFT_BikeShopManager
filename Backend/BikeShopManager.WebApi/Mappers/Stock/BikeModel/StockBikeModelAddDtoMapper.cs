using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelAddDtoMapper : StockEntityMapperBase<BikeModel, StockBikeModelAddDto>
{
    public override BikeModel ToEntity(StockBikeModelAddDto dto)
    {
        BikeModel entity = BikeModel.Create(
            0,
            dto.Name,
            dto.BrandId,
            dto.Model,
            dto.Description,
            dto.CategoryId,
            dto.PurchasePriceExclVat,
            dto.SalePriceInclVat,
            dto.VatRateId,
            dto.EAN);

        return entity;
    }
}
