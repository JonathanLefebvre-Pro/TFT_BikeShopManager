using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.BikeModel;

namespace BikeShopManager.WebApi.Test;

public class StockBikeModelUpdateDtoValidatorTest
{
    private readonly StockBikeModelUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockBikeModelUpdateDto</c> listed in
    /// <c>StockBikeModelUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeModelUpdateDtoTestData.ValidCases), MemberType = typeof(StockBikeModelUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBikeModelUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockBikeModelUpdateDto</c> listed in
    /// <c>StockBikeModelUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockBikeModelUpdateDtoTestData.InvalidCases), MemberType = typeof(StockBikeModelUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBikeModelUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockBikeModelUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockBikeModelUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockBikeModelUpdateDto Valid(Action<StockBikeModelUpdateDto>? customize = null)
    {
        var dto = new StockBikeModelUpdateDto
        {
            Name = "Rockrider",
            BrandId = 1,
            Model = "XC 500",
            Description = "VTT cross-country",
            CategoryId = 1,
            PurchasePriceExclVat = 650.00m,
            SalePriceInclVat = 1199.99m,
            VatRateId = 1,
            EAN = "4006381333931"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockBikeModelUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockBikeModelUpdateDto</c> cases that the validator must accept, including boundary
    /// values.
    /// </summary>
    public static TheoryData<string, StockBikeModelUpdateDto> ValidCases => new()
    {
        { "Modèle complet", StockBikeModelUpdateDtoFactory.Valid() },
        { "Sans description", StockBikeModelUpdateDtoFactory.Valid(d => d.Description = null) },
        { "Sans EAN", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = null) },
        { "Name de longueur maximale (100)", StockBikeModelUpdateDtoFactory.Valid(d => d.Name = new string('a', 100)) },
        { "Model de longueur maximale (100)", StockBikeModelUpdateDtoFactory.Valid(d => d.Model = new string('a', 100)) },
        { "Description de longueur maximale (255)", StockBikeModelUpdateDtoFactory.Valid(d => d.Description = new string('a', 255)) },
        { "Prix d'achat avec 2 décimales", StockBikeModelUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 12345678.99m) },
        { "Prix de vente avec 2 décimales", StockBikeModelUpdateDtoFactory.Valid(d => d.SalePriceInclVat = 12345678.99m) },
        // CK_BikeModels_Prices : PurchasePriceExclVat >= 0
        { "Prix d'achat à 0", StockBikeModelUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 0m) }
    };

    /// <summary>
    /// Labelled <c>StockBikeModelUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockBikeModelUpdateDto> InvalidCases => new()
    {
        { "Name vide", StockBikeModelUpdateDtoFactory.Valid(d => d.Name = "") },
        { "Name trop long (101)", StockBikeModelUpdateDtoFactory.Valid(d => d.Name = new string('a', 101)) },
        { "Model vide", StockBikeModelUpdateDtoFactory.Valid(d => d.Model = "") },
        { "Model trop long (101)", StockBikeModelUpdateDtoFactory.Valid(d => d.Model = new string('a', 101)) },
        { "Description trop longue (256)", StockBikeModelUpdateDtoFactory.Valid(d => d.Description = new string('a', 256)) },

        { "BrandId à 0", StockBikeModelUpdateDtoFactory.Valid(d => d.BrandId = 0) },
        { "BrandId négatif", StockBikeModelUpdateDtoFactory.Valid(d => d.BrandId = -1) },
        { "CategoryId à 0", StockBikeModelUpdateDtoFactory.Valid(d => d.CategoryId = 0) },
        { "CategoryId négatif", StockBikeModelUpdateDtoFactory.Valid(d => d.CategoryId = -1) },
        { "VatRateId à 0", StockBikeModelUpdateDtoFactory.Valid(d => d.VatRateId = 0) },
        { "VatRateId négatif", StockBikeModelUpdateDtoFactory.Valid(d => d.VatRateId = -1) },

        { "Prix d'achat négatif", StockBikeModelUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = -1m) },
        // DECIMAL(10, 2)
        { "Prix d'achat avec 3 décimales", StockBikeModelUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 650.001m) },
        { "Prix d'achat trop grand (9 chiffres entiers)", StockBikeModelUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 123456789.00m) },
        { "Prix de vente à 0", StockBikeModelUpdateDtoFactory.Valid(d => d.SalePriceInclVat = 0m) },
        { "Prix de vente négatif", StockBikeModelUpdateDtoFactory.Valid(d => d.SalePriceInclVat = -1m) },
        { "Prix de vente avec 3 décimales", StockBikeModelUpdateDtoFactory.Valid(d => d.SalePriceInclVat = 1199.999m) },
        { "Prix de vente trop grand (9 chiffres entiers)", StockBikeModelUpdateDtoFactory.Valid(d => d.SalePriceInclVat = 123456789.00m) },

        { "EAN trop court", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = "400638133393") },
        { "EAN trop long", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = "40063813339310") },
        { "EAN non numérique", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = "40063813339AB") },
        { "EAN avec mauvaise clé de contrôle", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = "4006381333932") },
        { "EAN vide", StockBikeModelUpdateDtoFactory.Valid(d => d.EAN = "") }
    };
}
