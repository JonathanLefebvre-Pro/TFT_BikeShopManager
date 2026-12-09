using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Validators.Stock.Category;

namespace BikeShopManager.WebApi.Test;

public class StockCategoryUpdateDtoValidatorTest
{
    private readonly StockCategoryUpdateDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(StockCategoryUpdateDtoTestData.ValidCases), MemberType = typeof(StockCategoryUpdateDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockCategoryUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(StockCategoryUpdateDtoTestData.InvalidCases), MemberType = typeof(StockCategoryUpdateDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockCategoryUpdateDto dto)
    {
        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}

public static class StockCategoryUpdateDtoFactory
{
    public static StockCategoryUpdateDto Valid(Action<StockCategoryUpdateDto>? customize = null)
    {
        var dto = new StockCategoryUpdateDto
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

public static class StockCategoryUpdateDtoTestData
{
    public static TheoryData<string, StockCategoryUpdateDto> ValidCases => new()
    {
        { "DTO complet", StockCategoryUpdateDtoFactory.Valid() },
        { "Sans description", StockCategoryUpdateDtoFactory.Valid(d => d.Description = null) },
        { "Sans catégorie parente", StockCategoryUpdateDtoFactory.Valid(d => d.ParentCategoryId = null) },
        { "Name d'un caractère", StockCategoryUpdateDtoFactory.Valid(d => d.Name = "a") },
        { "Name de longueur maximale (50)", StockCategoryUpdateDtoFactory.Valid(d => d.Name = new string('a', 50)) },
        { "Description de longueur maximale (255)", StockCategoryUpdateDtoFactory.Valid(d => d.Description = new string('a', 255)) },
        { "Domain Article", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "Article") },
        { "Domain en minuscules", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "bike") },
        { "Domain en majuscules", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "ARTICLE") }
    };

    public static TheoryData<string, StockCategoryUpdateDto> InvalidCases => new()
    {
        { "Name vide", StockCategoryUpdateDtoFactory.Valid(d => d.Name = "") },
        { "Name espaces", StockCategoryUpdateDtoFactory.Valid(d => d.Name = "   ") },
        { "Name trop long (51)", StockCategoryUpdateDtoFactory.Valid(d => d.Name = new string('a', 51)) },

        { "Description trop longue (256)", StockCategoryUpdateDtoFactory.Valid(d => d.Description = new string('a', 256)) },

        { "ParentCategoryId à 0", StockCategoryUpdateDtoFactory.Valid(d => d.ParentCategoryId = 0) },
        { "ParentCategoryId négatif", StockCategoryUpdateDtoFactory.Valid(d => d.ParentCategoryId = -1) },

        { "Domain vide", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "") },
        { "Domain espaces", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "   ") },
        { "Domain inconnu", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "Velo") },
        { "Domain au pluriel", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "Bikes") },
        { "Domain valeur numérique de l'enum", StockCategoryUpdateDtoFactory.Valid(d => d.Domain = "1") }
    };
}
