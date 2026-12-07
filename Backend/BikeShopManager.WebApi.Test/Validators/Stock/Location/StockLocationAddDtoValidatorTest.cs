using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Location;

namespace BikeShopManager.WebApi.Test;

public class StockLocationAddDtoValidatorTest
{
    private readonly StockLocationAddDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(StockLocationAddDtoTestData.ValidCases), MemberType = typeof(StockLocationAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockLocationAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(StockLocationAddDtoTestData.InvalidCases), MemberType = typeof(StockLocationAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockLocationAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockLocationAddDtoFactory
{
    public static StockLocationAddDto Valid(Action<StockLocationAddDto>? customize = null)
    {
        var dto = new StockLocationAddDto
        {
            Name = "Atelier"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockLocationAddDtoTestData
{
    public static TheoryData<string, StockLocationAddDto> ValidCases => new()
    {
        { "Nom valide", StockLocationAddDtoFactory.Valid() },
        { "Name de longueur minimale (5)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 5)) },
        { "Name de longueur maximale (50)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    public static TheoryData<string, StockLocationAddDto> InvalidCases => new()
    {
        { "Name vide", StockLocationAddDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (4)", StockLocationAddDtoFactory.Valid(d => d.Name = "aaaa") },
        { "Name trop long (51)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
