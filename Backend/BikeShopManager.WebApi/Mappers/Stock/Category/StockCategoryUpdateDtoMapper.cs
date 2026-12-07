using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Mappers.Stock;

public class StockCategoryUpdateDtoMapper : StockEntityMapperBase<Category, StockCategoryUpdateDto>
{
    public override Category ToEntity(StockCategoryUpdateDto dto)
    {
        Category entity = new Category()
        {
            Name = dto.Name,
            Description = dto.Description,
            ParentCategoryId = dto.ParentCategoryId,
            // Normalized to the enum name ("bike" => "Bike") : the validator ignores case,
            // the stored value must not (CK_Categories_Domain, comparisons in the front-end)
            Domain = NormalizeDomain(dto.Domain),
        };
        return entity;
    }

    private static string NormalizeDomain(string domain) =>
        Enum.TryParse(domain, ignoreCase: true, out ECategoryDomain value) ? value.ToString() : domain;
}
