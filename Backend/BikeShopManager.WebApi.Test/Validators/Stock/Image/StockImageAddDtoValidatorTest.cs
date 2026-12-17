using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Image;

namespace BikeShopManager.WebApi.Test;

public class StockImageAddDtoValidatorTest
{
    private readonly StockImageAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockImageAddDto</c> listed in
    /// <c>StockImageAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockImageAddDtoTestData.ValidCases), MemberType = typeof(StockImageAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockImageAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockImageAddDto</c> listed in
    /// <c>StockImageAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockImageAddDtoTestData.InvalidCases), MemberType = typeof(StockImageAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockImageAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockImageAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockImageAddDto</c>, then applies <paramref name="customize"/> to change one field
    /// for a test case.
    /// </summary>
    public static StockImageAddDto Valid(Action<StockImageAddDto>? customize = null)
    {
        var dto = new StockImageAddDto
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

public static class StockImageAddDtoTestData
{
    /// <summary>
    /// Labelled <c>StockImageAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockImageAddDto> ValidCases => new()
    {
        { "Image d'un article", StockImageAddDtoFactory.Valid() },
        { "Image d'un modèle de vélo", StockImageAddDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = 1; }) },
        { "Url http", StockImageAddDtoFactory.Valid(d => d.Url = "http://www.example.com/images/velo.jpg") },
        { "Url https", StockImageAddDtoFactory.Valid(d => d.Url = "https://www.example.com/images/velo.jpg") },
        { "ImageName de longueur maximale (100)", StockImageAddDtoFactory.Valid(d => d.ImageName = new string('a', 100)) }
    };

    /// <summary>
    /// Labelled <c>StockImageAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockImageAddDto> InvalidCases => new()
    {
        // CK_Images_SingleOwner
        { "Sans propriétaire", StockImageAddDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = null; }) },
        { "Deux propriétaires", StockImageAddDtoFactory.Valid(d => { d.ArticleId = 1; d.BikeModelId = 1; }) },

        { "ArticleId à 0", StockImageAddDtoFactory.Valid(d => d.ArticleId = 0) },
        { "ArticleId négatif", StockImageAddDtoFactory.Valid(d => d.ArticleId = -1) },
        { "BikeModelId à 0", StockImageAddDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = 0; }) },
        { "BikeModelId négatif", StockImageAddDtoFactory.Valid(d => { d.ArticleId = null; d.BikeModelId = -1; }) },

        { "Url vide", StockImageAddDtoFactory.Valid(d => d.Url = "") },
        { "Url sans protocole", StockImageAddDtoFactory.Valid(d => d.Url = "www.example.com/images/velo.jpg") },
        { "Url ftp", StockImageAddDtoFactory.Valid(d => d.Url = "ftp://www.example.com/images/velo.jpg") },
        { "Url sans domaine", StockImageAddDtoFactory.Valid(d => d.Url = "pas-une-url") },
        { "Url trop longue (256)", StockImageAddDtoFactory.Valid(d => d.Url = "https://www.example.com/" + new string('a', 232)) },

        { "ImageName vide", StockImageAddDtoFactory.Valid(d => d.ImageName = "") },
        { "ImageName trop court", StockImageAddDtoFactory.Valid(d => d.ImageName = "a") },
        { "ImageName trop long (101)", StockImageAddDtoFactory.Valid(d => d.ImageName = new string('a', 101)) }
    };
}
