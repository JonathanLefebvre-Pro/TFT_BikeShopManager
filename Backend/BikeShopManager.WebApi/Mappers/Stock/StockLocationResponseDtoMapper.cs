using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockLocationResponseDtoMapper : StockDtoMapperBase<Location, StockLocationResponseDto>
{
    public override StockLocationResponseDto ToDto(Location entity)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
