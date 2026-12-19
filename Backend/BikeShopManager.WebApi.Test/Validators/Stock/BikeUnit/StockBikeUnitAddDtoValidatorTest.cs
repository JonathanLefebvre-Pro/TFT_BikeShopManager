using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.BikeUnit;

namespace BikeShopManager.WebApi.Test;

public class StockBikeUnitAddDtoValidatorTest
{
    private readonly StockBikeUnitAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockBikeUnitAddDto</c> listed in
    /// <c>StockBikeUnitAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeUnitAddDtoTestData.ValidCases), MemberType = typeof(StockBikeUnitAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBikeUnitAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockBikeUnitAddDto</c> listed in
    /// <c>StockBikeUnitAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeUnitAddDtoTestData.InvalidCases), MemberType = typeof(StockBikeUnitAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBikeUnitAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockBikeUnitAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockBikeUnitAddDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockBikeUnitAddDto Valid(Action<StockBikeUnitAddDto>? customize = null)
    {
        var dto = new StockBikeUnitAddDto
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

public static class StockBikeUnitAddDtoTestData
{
    /// <summary>
    /// Labelled <c>StockBikeUnitAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockBikeUnitAddDto> ValidCases => new()
    {
        { "Vélo en stock", StockBikeUnitAddDtoFactory.Valid() },
        // CK_BikeUnits_Status : 'InStock', 'Reserved', 'Sold'
        { "Statut Reserved", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "Reserved") },
        { "Statut Sold", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "Sold") },
        { "SerialNumber de longueur maximale (100)", StockBikeUnitAddDtoFactory.Valid(d => d.SerialNumber = new string('A', 100)) }
    };

    /// <summary>
    /// Labelled <c>StockBikeUnitAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockBikeUnitAddDto> InvalidCases => new()
    {
        { "BikeModelId à 0", StockBikeUnitAddDtoFactory.Valid(d => d.BikeModelId = 0) },
        { "BikeModelId négatif", StockBikeUnitAddDtoFactory.Valid(d => d.BikeModelId = -1) },
        { "LocationId à 0", StockBikeUnitAddDtoFactory.Valid(d => d.LocationId = 0) },
        { "LocationId négatif", StockBikeUnitAddDtoFactory.Valid(d => d.LocationId = -1) },

        { "SerialNumber vide", StockBikeUnitAddDtoFactory.Valid(d => d.SerialNumber = "") },
        { "SerialNumber trop long (101)", StockBikeUnitAddDtoFactory.Valid(d => d.SerialNumber = new string('A', 101)) },

        { "Statut vide", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "") },
        { "Statut inconnu", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "Lost") },
        { "Statut avec mauvaise casse", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "instock") },
        { "Statut numérique", StockBikeUnitAddDtoFactory.Valid(d => d.Status = "0") }
    };
}
