using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Location;

namespace BikeShopManager.WebApi.Test;

public class StockLocationAddDtoValidatorTest
{
    private readonly StockLocationAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockLocationAddDto</c> listed in
    /// <c>StockLocationAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockLocationAddDtoTestData.ValidCases), MemberType = typeof(StockLocationAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockLocationAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockLocationAddDto</c> listed in
    /// <c>StockLocationAddDtoTestData.InvalidCases</c>.
    /// </summary>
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
    /// <summary>
    /// Builds a valid <c>StockLocationAddDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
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
    /// <summary>
    /// Labelled <c>StockLocationAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockLocationAddDto> ValidCases => new()
    {
        { "Nom valide", StockLocationAddDtoFactory.Valid() },
        { "Name de longueur minimale (5)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 5)) },
        { "Name de longueur maximale (50)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    /// <summary>
    /// Labelled <c>StockLocationAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockLocationAddDto> InvalidCases => new()
    {
        { "Name vide", StockLocationAddDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (4)", StockLocationAddDtoFactory.Valid(d => d.Name = "aaaa") },
        { "Name trop long (51)", StockLocationAddDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
