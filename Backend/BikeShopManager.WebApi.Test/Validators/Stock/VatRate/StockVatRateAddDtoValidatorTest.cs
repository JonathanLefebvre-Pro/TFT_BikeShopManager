using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.VatRate;

namespace BikeShopManager.WebApi.Test;

public class StockVatRateAddDtoValidatorTest
{
    private readonly StockVatRateAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockVatRateAddDto</c> listed in
    /// <c>StockVatRateAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockVatRateAddDtoTestData.ValidCases), MemberType = typeof(StockVatRateAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockVatRateAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockVatRateAddDto</c> listed in
    /// <c>StockVatRateAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockVatRateAddDtoTestData.InvalidCases), MemberType = typeof(StockVatRateAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockVatRateAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockVatRateAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockVatRateAddDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockVatRateAddDto Valid(Action<StockVatRateAddDto>? customize = null)
    {
        var dto = new StockVatRateAddDto
        {
            Label = "Taux normal",
            Rate = 20m
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockVatRateAddDtoTestData
{
    /// <summary>
    /// Labelled <c>StockVatRateAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockVatRateAddDto> ValidCases => new()
    {
        { "Taux normal", StockVatRateAddDtoFactory.Valid() },
        // CK_VatRates_Rate : 0 <= Rate <= 100
        { "Taux à 0 (exonération)", StockVatRateAddDtoFactory.Valid(d => d.Rate = 0m) },
        { "Taux à 100", StockVatRateAddDtoFactory.Valid(d => d.Rate = 100m) },
        { "Taux avec 2 décimales", StockVatRateAddDtoFactory.Valid(d => d.Rate = 5.5m) },
        { "Label de longueur minimale (2)", StockVatRateAddDtoFactory.Valid(d => d.Label = "ab") },
        { "Label de longueur maximale (50)", StockVatRateAddDtoFactory.Valid(d => d.Label = new string('a', 50)) }
    };

    /// <summary>
    /// Labelled <c>StockVatRateAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockVatRateAddDto> InvalidCases => new()
    {
        { "Taux négatif", StockVatRateAddDtoFactory.Valid(d => d.Rate = -1m) },
        { "Taux supérieur à 100", StockVatRateAddDtoFactory.Valid(d => d.Rate = 100.01m) },
        { "Taux avec 3 décimales", StockVatRateAddDtoFactory.Valid(d => d.Rate = 5.555m) },

        { "Label vide", StockVatRateAddDtoFactory.Valid(d => d.Label = "") },
        { "Label trop court", StockVatRateAddDtoFactory.Valid(d => d.Label = "a") },
        { "Label trop long (51)", StockVatRateAddDtoFactory.Valid(d => d.Label = new string('a', 51)) }
    };
}
