using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock;

namespace BikeShopManager.WebApi.Test;

// The validator accepts the domain in any case : the mappers store the enum name
public class StockCategoryDtoMapperTest
{
    /// <summary>
    /// Checks that the add mapper stores the domain as the enum name ("Bike" or "Article"), whatever the case
    /// sent.
    /// </summary>
    [Theory]
    [InlineData("Bike", "Bike")]
    [InlineData("bike", "Bike")]
    [InlineData("ARTICLE", "Article")]
    [InlineData("aRtIcLe", "Article")]
    public void AddMapper_ToEntity_ShouldNormalizeDomain(string domain, string expected)
    {
        var dto = new StockCategoryAddDto { Name = "VTT", Domain = domain };

        var entity = new StockCategoryAddDtoMapper().ToEntity(dto);

        Assert.Equal(expected, entity.Domain);
    }

    /// <summary>
    /// Checks that the update mapper stores the domain as the enum name ("Bike" or "Article"), whatever the
    /// case sent.
    /// </summary>
    [Theory]
    [InlineData("Bike", "Bike")]
    [InlineData("bike", "Bike")]
    [InlineData("ARTICLE", "Article")]
    [InlineData("aRtIcLe", "Article")]
    public void UpdateMapper_ToEntity_ShouldNormalizeDomain(string domain, string expected)
    {
        var dto = new StockCategoryUpdateDto { Name = "VTT", Domain = domain };

        var entity = new StockCategoryUpdateDtoMapper().ToEntity(dto);

        Assert.Equal(expected, entity.Domain);
    }
}
