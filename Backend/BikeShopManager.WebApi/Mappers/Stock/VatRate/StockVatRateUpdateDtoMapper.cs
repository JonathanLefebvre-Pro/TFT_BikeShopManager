using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockVatRateUpdateDtoMapper : StockEntityMapperBase<VatRate, StockVatRateUpdateDto>
{
    public override VatRate ToEntity(StockVatRateUpdateDto dto)
    {
        VatRate entity = VatRate.Create(0, dto.Label, dto.Rate);
        return entity;
    }
}
