using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockBikeUnitResponseDto : IResponseDto<BikeUnit>
{
    public required int Id { get; set; }
    public required int BikeModelId { get; set; }
    public required string SerialNumber { get; set; } = string.Empty;
    public required int LocationId { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
