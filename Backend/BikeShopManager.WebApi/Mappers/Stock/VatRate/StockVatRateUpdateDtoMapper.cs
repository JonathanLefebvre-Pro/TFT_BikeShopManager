using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockVatRateUpdateDtoMapper : StockEntityMapperBase<VatRate, StockVatRateUpdateDto>
{
    public override VatRate ToEntity(StockVatRateUpdateDto dto)
    {
        VatRate entity = new VatRate() { Label = dto.Label, Rate = dto.Rate };
        return entity;
    }
}
