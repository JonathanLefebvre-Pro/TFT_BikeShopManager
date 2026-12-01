namespace BikeShopManager.Domain.Entities.Stock;

public class BikeUnit : StockEntityBase
{
    public required int BikeModelId { get; set; }
    public required string SerialNumber { get; set; } = string.Empty;
    public required int LocationId { get; set; }
    public string Status { get; set; } = "InStock";
}

public enum EBikeUnitStatus
{
    InStock,
    Reserved,
    Sold,
}
