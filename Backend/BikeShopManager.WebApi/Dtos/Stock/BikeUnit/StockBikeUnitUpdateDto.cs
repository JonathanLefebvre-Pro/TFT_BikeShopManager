using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockBikeUnitUpdateDto : IUpdateDto<BikeUnit>
{
    public required int BikeModelId { get; set; }
    public required string SerialNumber { get; set; }
    public required int LocationId { get; set; }
    public required string Status { get; set; }
}
