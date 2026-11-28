using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelResponseDtoMapper
    : StockDtoMapperBase<BikeModel, StockBikeModelResponseDto>
{
    public override StockBikeModelResponseDto ToDto(BikeModel entity)
    {
#warning : TODO : Implement mappers
        throw new NotImplementedException();
    }
}
