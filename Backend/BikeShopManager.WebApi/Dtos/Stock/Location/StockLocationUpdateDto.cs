using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockLocationUpdateDto : IUpdateDto<Location>
{
    public required string Name { get; set; }
}
