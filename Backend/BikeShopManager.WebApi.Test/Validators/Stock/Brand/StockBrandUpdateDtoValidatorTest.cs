using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Brand;

namespace BikeShopManager.WebApi.Test;

public class StockBrandUpdateDtoValidatorTest
{
    private readonly StockBrandUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockBrandUpdateDto</c> listed in
    /// <c>StockBrandUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBrandUpdateDtoTestData.ValidCases), MemberType = typeof(StockBrandUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBrandUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockBrandUpdateDto</c> listed in
    /// <c>StockBrandUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBrandUpdateDtoTestData.InvalidCases), MemberType = typeof(StockBrandUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBrandUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockBrandUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockBrandUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockBrandUpdateDto Valid(Action<StockBrandUpdateDto>? customize = null)
    {
        var dto = new StockBrandUpdateDto
        {
            Name = "Shimano"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockBrandUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockBrandUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockBrandUpdateDto> ValidCases => new()
    {
        { "Nom valide", StockBrandUpdateDtoFactory.Valid() },
        { "Name de longueur minimale (2)", StockBrandUpdateDtoFactory.Valid(d => d.Name = new string('a', 2)) },
        { "Name de longueur maximale (50)", StockBrandUpdateDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    /// <summary>
    /// Labelled <c>StockBrandUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockBrandUpdateDto> InvalidCases => new()
    {
        { "Name vide", StockBrandUpdateDtoFactory.Valid(d => d.Name = "") },
        { "Name trop court (1)", StockBrandUpdateDtoFactory.Valid(d => d.Name = "a") },
        { "Name trop long (51)", StockBrandUpdateDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
