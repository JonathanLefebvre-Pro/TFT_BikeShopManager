using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Category;

namespace BikeShopManager.WebApi.Test;

public class StockCategoryAddDtoValidatorTest
{
    private readonly StockCategoryAddDtoValidator _validator = new();

    /// <summary>
    /// Checks that the validator accepts every <c>StockCategoryAddDto</c> listed in
    /// <c>StockCategoryAddDtoTestData.ValidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockCategoryAddDtoTestData.ValidCases), MemberType = typeof(StockCategoryAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockCategoryAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that the validator rejects every <c>StockCategoryAddDto</c> listed in
    /// <c>StockCategoryAddDtoTestData.InvalidCases</c>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StockCategoryAddDtoTestData.InvalidCases), MemberType = typeof(StockCategoryAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockCategoryAddDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockCategoryAddDtoFactory
{
    /// <summary>
    /// Builds a valid <c>StockCategoryAddDto</c>, then applies <paramref name="customize"/> to change one
    /// field for a test case.
    /// </summary>
    public static StockCategoryAddDto Valid(Action<StockCategoryAddDto>? customize = null)
    {
        var dto = new StockCategoryAddDto
        {
            Name = "VTT",
            Description = "Vélos tout terrain",
            ParentCategoryId = 1,
            Domain = "Bike"
        };

        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockCategoryAddDtoTestData
{
    /// <summary>
    /// Labelled <c>StockCategoryAddDto</c> cases that the validator must accept, including boundary values.
    /// </summary>
    public static TheoryData<string, StockCategoryAddDto> ValidCases => new()
    {
        { "DTO complet", StockCategoryAddDtoFactory.Valid() },
        { "Sans description", StockCategoryAddDtoFactory.Valid(d => d.Description = null) },
        { "Sans catégorie parente", StockCategoryAddDtoFactory.Valid(d => d.ParentCategoryId = null) },
        { "Name d'un caractère", StockCategoryAddDtoFactory.Valid(d => d.Name = "a") },
        { "Name de longueur maximale (50)", StockCategoryAddDtoFactory.Valid(d => d.Name = new string('a', 50)) },
        { "Description de longueur maximale (255)", StockCategoryAddDtoFactory.Valid(d => d.Description = new string('a', 255)) },
        { "Domain Article", StockCategoryAddDtoFactory.Valid(d => d.Domain = "Article") },
        { "Domain en minuscules", StockCategoryAddDtoFactory.Valid(d => d.Domain = "bike") },
        { "Domain en majuscules", StockCategoryAddDtoFactory.Valid(d => d.Domain = "ARTICLE") }
    };

    /// <summary>
    /// Labelled <c>StockCategoryAddDto</c> cases that the validator must reject.
    /// </summary>
    public static TheoryData<string, StockCategoryAddDto> InvalidCases => new()
    {
        { "Name vide", StockCategoryAddDtoFactory.Valid(d => d.Name = "") },
        { "Name espaces", StockCategoryAddDtoFactory.Valid(d => d.Name = "   ") },
        { "Name trop long (51)", StockCategoryAddDtoFactory.Valid(d => d.Name = new string('a', 51)) },

        { "Description trop longue (256)", StockCategoryAddDtoFactory.Valid(d => d.Description = new string('a', 256)) },

        { "ParentCategoryId à 0", StockCategoryAddDtoFactory.Valid(d => d.ParentCategoryId = 0) },
        { "ParentCategoryId négatif", StockCategoryAddDtoFactory.Valid(d => d.ParentCategoryId = -1) },

        { "Domain vide", StockCategoryAddDtoFactory.Valid(d => d.Domain = "") },
        { "Domain espaces", StockCategoryAddDtoFactory.Valid(d => d.Domain = "   ") },
        { "Domain inconnu", StockCategoryAddDtoFactory.Valid(d => d.Domain = "Velo") },
        { "Domain au pluriel", StockCategoryAddDtoFactory.Valid(d => d.Domain = "Bikes") },
        { "Domain valeur numérique de l'enum", StockCategoryAddDtoFactory.Valid(d => d.Domain = "1") }
    };
}
