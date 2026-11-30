using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockVatRateResponseDtoMapper : StockDtoMapperBase<VatRate, StockVatRateResponseDto>
{
    public override StockVatRateResponseDto ToDto(VatRate entity)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
