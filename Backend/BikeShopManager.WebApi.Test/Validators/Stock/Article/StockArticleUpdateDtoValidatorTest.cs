using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Article;

namespace BikeShopManager.WebApi.Test;

public class StockArticleUpdateDtoValidatorTest
{
    private readonly StockArticleUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockArticleUpdateDto</c> listed in
    /// <c>StockArticleUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockArticleUpdateDtoTestData.ValidCases), MemberType = typeof(StockArticleUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockArticleUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockArticleUpdateDto</c> listed in
    /// <c>StockArticleUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockArticleUpdateDtoTestData.InvalidCases), MemberType = typeof(StockArticleUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockArticleUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockArticleUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockArticleUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockArticleUpdateDto Valid(Action<StockArticleUpdateDto>? customize = null)
    {
        var dto = new StockArticleUpdateDto
        {
            Name = "Chambre à air 700x25",
            BrandId = 1,
            Description = "Chambre à air valve Presta 60 mm",
            CategoryId = 1,
            PurchasePriceExclVat = 4.50m,
            SalePriceInclVat = 9.90m,
            VatRateId = 1,
            AvailableQuantity = 20,
            MinQuantity = 5,
            MaxQuantity = 50,
            EAN = "4006381333931"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockArticleUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockArticleUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockArticleUpdateDto> ValidCases => new()
    {
        { "DTO complet", StockArticleUpdateDtoFactory.Valid() },
        { "Sans description", StockArticleUpdateDtoFactory.Valid(d => d.Description = null) },
        { "Sans EAN", StockArticleUpdateDtoFactory.Valid(d => d.EAN = null) },
        { "Sans quantité max", StockArticleUpdateDtoFactory.Valid(d => d.MaxQuantity = null) },
        { "Quantité min à 0", StockArticleUpdateDtoFactory.Valid(d => d.MinQuantity = 0) },
        { "Quantité disponible à 0", StockArticleUpdateDtoFactory.Valid(d => d.AvailableQuantity = 0) },
        { "Quantité max égale à la min", StockArticleUpdateDtoFactory.Valid(d => { d.MinQuantity = 5; d.MaxQuantity = 5; d.AvailableQuantity = 5; }) },
        { "Prix de vente égal au prix d'achat TTC", StockArticleUpdateDtoFactory.Valid(d => { d.PurchasePriceExclVat = 10m; d.SalePriceInclVat = 10m; }) },
        { "Nom de longueur maximale plausible", StockArticleUpdateDtoFactory.Valid(d => d.Name = new string('a', 100)) },
        { "Prix avec 2 décimales", StockArticleUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 0.01m) },
        // CK_Articles_Prices : PurchasePriceExclVat >= 0
        { "Prix d'achat à 0", StockArticleUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 0m) }
    };

    /// <summary>
    /// Labelled <c>StockArticleUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockArticleUpdateDto> InvalidCases => new()
    {
        { "Name vide", StockArticleUpdateDtoFactory.Valid(d => d.Name = "") },
        { "Name espaces", StockArticleUpdateDtoFactory.Valid(d => d.Name = "   ") },
        { "Name trop long", StockArticleUpdateDtoFactory.Valid(d => d.Name = new string('a', 1001)) },

        { "BrandId à 0", StockArticleUpdateDtoFactory.Valid(d => d.BrandId = 0) },
        { "BrandId négatif", StockArticleUpdateDtoFactory.Valid(d => d.BrandId = -1) },
        { "CategoryId à 0", StockArticleUpdateDtoFactory.Valid(d => d.CategoryId = 0) },
        { "CategoryId négatif", StockArticleUpdateDtoFactory.Valid(d => d.CategoryId = -1) },
        { "VatRateId à 0", StockArticleUpdateDtoFactory.Valid(d => d.VatRateId = 0) },
        { "VatRateId négatif", StockArticleUpdateDtoFactory.Valid(d => d.VatRateId = -1) },

        { "Prix d'achat négatif", StockArticleUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = -0.01m) },
        { "Prix de vente négatif", StockArticleUpdateDtoFactory.Valid(d => d.SalePriceInclVat = -0.01m) },
        { "Prix de vente à 0", StockArticleUpdateDtoFactory.Valid(d => d.SalePriceInclVat = 0m) },
        { "Prix d'achat avec trop de décimales", StockArticleUpdateDtoFactory.Valid(d => d.PurchasePriceExclVat = 1.123m) },
        { "Prix de vente inférieur au prix d'achat", StockArticleUpdateDtoFactory.Valid(d => { d.PurchasePriceExclVat = 20m; d.SalePriceInclVat = 5m; }) },

        { "Quantité disponible négative", StockArticleUpdateDtoFactory.Valid(d => d.AvailableQuantity = -1) },
        { "Quantité min négative", StockArticleUpdateDtoFactory.Valid(d => d.MinQuantity = -1) },
        { "Quantité max négative", StockArticleUpdateDtoFactory.Valid(d => d.MaxQuantity = -1) },
        { "Quantité max inférieure à la min", StockArticleUpdateDtoFactory.Valid(d => { d.MinQuantity = 10; d.MaxQuantity = 5; }) },
        { "Quantité disponible supérieure à la max", StockArticleUpdateDtoFactory.Valid(d => { d.AvailableQuantity = 100; d.MaxQuantity = 50; }) },

        { "EAN trop court", StockArticleUpdateDtoFactory.Valid(d => d.EAN = "400638133393") },
        { "EAN trop long", StockArticleUpdateDtoFactory.Valid(d => d.EAN = "40063813339310") },
        { "EAN non numérique", StockArticleUpdateDtoFactory.Valid(d => d.EAN = "40063813339AB") },
        { "EAN avec mauvaise clé de contrôle", StockArticleUpdateDtoFactory.Valid(d => d.EAN = "4006381333932") },
        { "EAN vide", StockArticleUpdateDtoFactory.Valid(d => d.EAN = "") }
    };
}