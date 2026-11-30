using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockBrandAddDto : IAddDto<Brand>
{
    public required string Name { get; set; }
}
