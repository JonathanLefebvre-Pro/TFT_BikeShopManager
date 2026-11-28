using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.WebApi.Dtos.Stock;

public class StockVatRateUpdateDto : IUpdateDto<VatRate>
{
    public required string Label { get; set; }
    public required decimal Rate { get; set; }
}
