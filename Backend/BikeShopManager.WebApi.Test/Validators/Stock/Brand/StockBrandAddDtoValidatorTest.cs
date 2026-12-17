using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Brand;

namespace BikeShopManager.WebApi.Test;

public class StockBrandAddDtoValidatorTest
{
    private readonly StockBrandAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockBrandAddDto</c> listed in
    /// <c>StockBrandAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBrandAddDtoTestData.ValidCases), MemberType = typeof(StockBrandAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBrandAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockBrandAddDto</c> listed in
    /// <c>StockBrandAddDtoTestData.InvalidCases</c>.
    /// </summary>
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
    /// <summary>
    /// Builds a valid <c>StockBrandAddDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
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
    /// <summary>
    /// Labelled <c>StockBrandAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockBrandAddDto> ValidCases => new()
    {
        { "Nom valide", StockBrandAddDtoFactory.Valid() },
        { "Name de longueur minimale (2)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 2)) },
        { "Name de longueur maximale (50)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    /// <summary>
    /// Labelled <c>StockBrandAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockBrandAddDto> InvalidCases => new()
    {
        { "Name vide", StockBrandAddDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (1)", StockBrandAddDtoFactory.Valid(d => d.Name = "a") },
        { "Name trop long (51)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
