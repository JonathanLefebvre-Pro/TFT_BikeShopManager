using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelAddDtoMapper : StockEntityMapperBase<BikeModel, StockBikeModelAddDto>
{
    public override BikeModel ToEntity(StockBikeModelAddDto dto)
    {
        BikeModel entity = new BikeModel()
        {
            Name = dto.Name,
            BrandId = dto.BrandId,
            Model = dto.Model,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            PurchasePriceExclVat = dto.PurchasePriceExclVat,
            SalePriceInclVat = dto.SalePriceInclVat,
            VatRateId = dto.VatRateId,
            EAN = dto.EAN,
        };

        return entity;
    }
}
