using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeUnitResponseDtoMapper : StockDtoMapperBase<BikeUnit, StockBikeUnitResponseDto>
{
    public override StockBikeUnitResponseDto ToDto(BikeUnit entity)
    {
#warning : TODO : Implement
        throw new NotImplementedException();
    }
}
