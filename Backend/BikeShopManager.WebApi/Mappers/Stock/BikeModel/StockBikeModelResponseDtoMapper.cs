using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockBikeModelResponseDtoMapper
    : StockDtoMapperBase<BikeModel, StockBikeModelResponseDto>
{
    public override StockBikeModelResponseDto ToDto(BikeModel entity)
    {
        StockBikeModelResponseDto dto = new StockBikeModelResponseDto()
        {
            Id = entity.Id,
            Name = entity.Name,
            BrandId = entity.BrandId,
            Model = entity.Model,
            Description = entity.Description,
            CategoryId = entity.CategoryId,
            PurchasePriceExclVat = entity.PurchasePriceExclVat,
            SalePriceInclVat = entity.SalePriceInclVat,
            VatRateId = entity.VatRateId,
            EAN = entity.EAN,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };

        return dto;
    }
}
