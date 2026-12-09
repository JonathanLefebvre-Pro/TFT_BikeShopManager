using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Location;

namespace BikeShopManager.WebApi.Test;

public class StockLocationUpdateDtoValidatorTest
{
    private readonly StockLocationUpdateDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(StockLocationUpdateDtoTestData.ValidCases), MemberType = typeof(StockLocationUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockLocationUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(StockLocationUpdateDtoTestData.InvalidCases), MemberType = typeof(StockLocationUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockLocationUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockLocationUpdateDtoFactory
{
    public static StockLocationUpdateDto Valid(Action<StockLocationUpdateDto>? customize = null)
    {
        var dto = new StockLocationUpdateDto
        {
            Name = "Atelier"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockLocationUpdateDtoTestData
{
    public static TheoryData<string, StockLocationUpdateDto> ValidCases => new()
    {
        { "Nom valide", StockLocationUpdateDtoFactory.Valid() },
        { "Name de longueur minimale (5)", StockLocationUpdateDtoFactory.Valid(d => d.Name = new string('a', 5)) },
        { "Name de longueur maximale (50)", StockLocationUpdateDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    public static TheoryData<string, StockLocationUpdateDto> InvalidCases => new()
    {
        { "Name vide", StockLocationUpdateDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (4)", StockLocationUpdateDtoFactory.Valid(d => d.Name = "aaaa") },
        { "Name trop long (51)", StockLocationUpdateDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
