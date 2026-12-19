using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.VatRate;

namespace BikeShopManager.WebApi.Test;

public class StockVatRateUpdateDtoValidatorTest
{
    private readonly StockVatRateUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockVatRateUpdateDto</c> listed in
    /// <c>StockVatRateUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockVatRateUpdateDtoTestData.ValidCases), MemberType = typeof(StockVatRateUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockVatRateUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockVatRateUpdateDto</c> listed in
    /// <c>StockVatRateUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockVatRateUpdateDtoTestData.InvalidCases), MemberType = typeof(StockVatRateUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockVatRateUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockVatRateUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockVatRateUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockVatRateUpdateDto Valid(Action<StockVatRateUpdateDto>? customize = null)
    {
        var dto = new StockVatRateUpdateDto
        {
            Label = "Taux normal",
            Rate = 20m
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockVatRateUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockVatRateUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockVatRateUpdateDto> ValidCases => new()
    {
        { "Taux normal", StockVatRateUpdateDtoFactory.Valid() },
        // CK_VatRates_Rate : 0 <= Rate <= 100
        { "Taux à 0 (exonération)", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = 0m) },
        { "Taux à 100", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = 100m) },
        { "Taux avec 2 décimales", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = 5.5m) },
        { "Label de longueur minimale (2)", StockVatRateUpdateDtoFactory.Valid(d => d.Label = "ab") },
        { "Label de longueur maximale (50)", StockVatRateUpdateDtoFactory.Valid(d => d.Label = new string('a', 50)) }
    };

    /// <summary>
    /// Labelled <c>StockVatRateUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockVatRateUpdateDto> InvalidCases => new()
    {
        { "Taux négatif", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = -1m) },
        { "Taux supérieur à 100", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = 100.01m) },
        { "Taux avec 3 décimales", StockVatRateUpdateDtoFactory.Valid(d => d.Rate = 5.555m) },

        { "Label vide", StockVatRateUpdateDtoFactory.Valid(d => d.Label = "") },
        { "Label trop court", StockVatRateUpdateDtoFactory.Valid(d => d.Label = "a") },
        { "Label trop long (51)", StockVatRateUpdateDtoFactory.Valid(d => d.Label = new string('a', 51)) }
    };
}
