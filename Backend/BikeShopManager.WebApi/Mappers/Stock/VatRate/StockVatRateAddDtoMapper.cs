using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockVatRateAddDtoMapper : StockEntityMapperBase<VatRate, StockVatRateAddDto>
{
    public override VatRate ToEntity(StockVatRateAddDto dto)
    {
        VatRate entity = VatRate.Create(0, dto.Label, dto.Rate);
        return entity;
    }
}
