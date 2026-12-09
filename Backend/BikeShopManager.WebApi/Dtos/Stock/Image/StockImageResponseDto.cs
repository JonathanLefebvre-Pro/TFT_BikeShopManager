using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockImageResponseDto : IResponseDto<Image>
{
    public required int Id { get; set; }
    public int? ArticleId { get; set; }
    public int? BikeModelId { get; set; }
    public required string Url { get; set; }
    public required string ImageName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
