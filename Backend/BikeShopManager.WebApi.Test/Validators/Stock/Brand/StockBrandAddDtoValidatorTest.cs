using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Brand;

namespace BikeShopManager.WebApi.Test;

public class StockBrandAddDtoValidatorTest
{
    private readonly StockBrandAddDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(StockBrandAddDtoTestData.ValidCases), MemberType = typeof(StockBrandAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBrandAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(StockBrandAddDtoTestData.InvalidCases), MemberType = typeof(StockBrandAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBrandAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockBrandAddDtoFactory
{
    public static StockBrandAddDto Valid(Action<StockBrandAddDto>? customize = null)
    {
        var dto = new StockBrandAddDto
        {
            Name = "Shimano"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockBrandAddDtoTestData
{
    public static TheoryData<string, StockBrandAddDto> ValidCases => new()
    {
        { "Nom valide", StockBrandAddDtoFactory.Valid() },
        { "Name de longueur minimale (2)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 2)) },
        { "Name de longueur maximale (50)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    public static TheoryData<string, StockBrandAddDto> InvalidCases => new()
    {
        { "Name vide", StockBrandAddDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (1)", StockBrandAddDtoFactory.Valid(d => d.Name = "a") },
        { "Name trop long (51)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
