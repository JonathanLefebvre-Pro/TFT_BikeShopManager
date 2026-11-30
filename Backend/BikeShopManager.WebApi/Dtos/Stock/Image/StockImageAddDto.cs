using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockImageAddDto : IAddDto<Image>
{
    public int? ArticleId { get; set; }
    public int? BikeModelId { get; set; }
    public required string Url { get; set; }
    public required string ImageName { get; set; }
}
