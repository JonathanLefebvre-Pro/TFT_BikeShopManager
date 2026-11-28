using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockImageResponseDtoMapper : StockDtoMapperBase<Image, StockImageResponseDto>
{
    public override StockImageResponseDto ToDto(Image entity)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
