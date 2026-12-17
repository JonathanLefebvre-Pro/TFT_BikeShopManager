using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.BikeUnit;

namespace BikeShopManager.WebApi.Test;

public class StockBikeUnitUpdateDtoValidatorTest
{
    private readonly StockBikeUnitUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockBikeUnitUpdateDto</c> listed in
    /// <c>StockBikeUnitUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeUnitUpdateDtoTestData.ValidCases), MemberType = typeof(StockBikeUnitUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBikeUnitUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockBikeUnitUpdateDto</c> listed in
    /// <c>StockBikeUnitUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeUnitUpdateDtoTestData.InvalidCases), MemberType = typeof(StockBikeUnitUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBikeUnitUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockBikeUnitUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockBikeUnitUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockBikeUnitUpdateDto Valid(Action<StockBikeUnitUpdateDto>? customize = null)
    {
        var dto = new StockBikeUnitUpdateDto
        {
            BikeModelId = 1,
            SerialNumber = "WTU123456789X",
            LocationId = 1,
            Status = "InStock"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockBikeUnitUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockBikeUnitUpdateDto</c> cases that the validator must accept, including boundary
    /// values.
    /// </summary>
    public static TheoryData<string, StockBikeUnitUpdateDto> ValidCases => new()
    {
        { "Vélo en stock", StockBikeUnitUpdateDtoFactory.Valid() },
        // CK_BikeUnits_Status : 'InStock', 'Reserved', 'Sold'
        { "Statut Reserved", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "Reserved") },
        { "Statut Sold", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "Sold") },
        { "SerialNumber de longueur maximale (100)", StockBikeUnitUpdateDtoFactory.Valid(d => d.SerialNumber = new string('A', 100)) }
    };

    /// <summary>
    /// Labelled <c>StockBikeUnitUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockBikeUnitUpdateDto> InvalidCases => new()
    {
        { "BikeModelId à 0", StockBikeUnitUpdateDtoFactory.Valid(d => d.BikeModelId = 0) },
        { "BikeModelId négatif", StockBikeUnitUpdateDtoFactory.Valid(d => d.BikeModelId = -1) },
        { "LocationId à 0", StockBikeUnitUpdateDtoFactory.Valid(d => d.LocationId = 0) },
        { "LocationId négatif", StockBikeUnitUpdateDtoFactory.Valid(d => d.LocationId = -1) },

        { "SerialNumber vide", StockBikeUnitUpdateDtoFactory.Valid(d => d.SerialNumber = "") },
        { "SerialNumber trop long (101)", StockBikeUnitUpdateDtoFactory.Valid(d => d.SerialNumber = new string('A', 101)) },

        { "Statut vide", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "") },
        { "Statut inconnu", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "Lost") },
        { "Statut avec mauvaise casse", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "instock") },
        { "Statut numérique", StockBikeUnitUpdateDtoFactory.Valid(d => d.Status = "0") }
    };
}
