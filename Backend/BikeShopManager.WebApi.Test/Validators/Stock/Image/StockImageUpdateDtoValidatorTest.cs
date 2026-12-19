using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Image;

namespace BikeShopManager.WebApi.Test;

public class StockImageUpdateDtoValidatorTest
{
    private readonly StockImageUpdateDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockImageUpdateDto</c> listed in
    /// <c>StockImageUpdateDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockImageUpdateDtoTestData.ValidCases), MemberType = typeof(StockImageUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockImageUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockImageUpdateDto</c> listed in
    /// <c>StockImageUpdateDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockImageUpdateDtoTestData.InvalidCases), MemberType = typeof(StockImageUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockImageUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockImageUpdateDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockImageUpdateDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockImageUpdateDto Valid(Action<StockImageUpdateDto>? customize = null)
    {
        var dto = new StockImageUpdateDto
        {
            ArticleId = 1,
            BikeModelId = null,
            Url = "https://www.example.com/images/chambre-a-air.jpg",
            ImageName = "Chambre à air"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockImageUpdateDtoTestData
{
    /// <summary>
    /// Labelled <c>StockImageUpdateDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockImageUpdateDto> ValidCases => new()
    {
        { "Image d'un article", StockImageUpdateDtoFactory.Valid() },
        { "Image d'un modèle de vélo", StockImageUpdateDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = 1; }) },
        { "Url http", StockImageUpdateDtoFactory.Valid(d => d.Url = "http://www.example.com/images/velo.jpg") },
        { "Url https", StockImageUpdateDtoFactory.Valid(d => d.Url = "https://www.example.com/images/velo.jpg") },
        { "ImageName de longueur maximale (100)", StockImageUpdateDtoFactory.Valid(d => d.ImageName = new string('a', 100)) }
    };

    /// <summary>
    /// Labelled <c>StockImageUpdateDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockImageUpdateDto> InvalidCases => new()
    {
        // CK_Images_SingleOwner
        { "Sans propriétaire", StockImageUpdateDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = null; }) },
        { "Deux propriétaires", StockImageUpdateDtoFactory.Valid(d => { d.ArticleId = 1; d.BikeModelId = 1; }) },

        { "ArticleId à 0", StockImageUpdateDtoFactory.Valid(d => d.ArticleId = 0) },
        { "ArticleId négatif", StockImageUpdateDtoFactory.Valid(d => d.ArticleId = -1) },
        { "BikeModelId à 0", StockImageUpdateDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = 0; }) },
        { "BikeModelId négatif", StockImageUpdateDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = -1; }) },

        { "Url vide", StockImageUpdateDtoFactory.Valid(d => d.Url = "") },
        { "Url sans protocole", StockImageUpdateDtoFactory.Valid(d => d.Url = "www.example.com/images/velo.jpg") },
        { "Url ftp", StockImageUpdateDtoFactory.Valid(d => d.Url = "ftp://www.example.com/images/velo.jpg") },
        { "Url sans domaine", StockImageUpdateDtoFactory.Valid(d => d.Url = "pas-une-url") },
        { "Url trop longue (256)", StockImageUpdateDtoFactory.Valid(d => d.Url = "https://www.example.com/" + new string('a', 232)) },

        { "ImageName vide", StockImageUpdateDtoFactory.Valid(d => d.ImageName = "") },
        { "ImageName trop court", StockImageUpdateDtoFactory.Valid(d => d.ImageName = "a") },
        { "ImageName trop long (101)", StockImageUpdateDtoFactory.Valid(d => d.ImageName = new string('a', 101)) }
    };
}
