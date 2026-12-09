using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockBikeModelResponseDto : IResponseDto<BikeModel>
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required int BrandId { get; set; }
    public required string Model { get; set; }
    public string? Description { get; set; }
    public required int CategoryId { get; set; }
    public required decimal PurchasePriceExclVat { get; set; }
    public required decimal SalePriceInclVat { get; set; }
    public required int VatRateId { get; set; }
    public string? EAN { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
