using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockImageEntityValidatorTest
{
    private const string SingleOwnerMessage = "Exactly one of ArticleId or BikeModelId must be set.";
    private const string ArticleNotFoundMessage = "Article id does not exists.";
    private const string BikeModelNotFoundMessage = "BikeModel id does not exists.";

    // Existing rows : Article 1, BikeModel 1
    private readonly StockImageEntityValidator _validator = new(
        new FakeStockRepository<Article>([TestEntities.Article(1)]),
        new FakeStockRepository<BikeModel>([TestEntities.BikeModel(1)])
    );

    private static Image NewImage(int? articleId, int? bikeModelId) =>
        new()
        {
            ArticleId = articleId,
            BikeModelId = bikeModelId,
            Url = "https://www.example.com/images/velo.jpg",
            ImageName = "Vue de face",
        };

    [Fact]
    public async Task Validate_ImageOfExistingArticle_ShouldPass()
    {
        var result = await _validator.ValidateAsync(NewImage(articleId: 1, bikeModelId: null));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_ImageOfExistingBikeModel_ShouldPass()
    {
        var result = await _validator.ValidateAsync(NewImage(articleId: null, bikeModelId: 1));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_ImageOfUnknownArticle_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewImage(articleId: 99, bikeModelId: null));

        ValidationAssert.SingleError(result, ArticleNotFoundMessage);
    }

    [Fact]
    public async Task Validate_ImageOfUnknownBikeModel_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewImage(articleId: null, bikeModelId: 99));

        ValidationAssert.SingleError(result, BikeModelNotFoundMessage);
    }

    // SQL : CK_Images_SingleOwner. Only the owner rule fails : no existence check is made
    [Theory]
    [InlineData(null, null)]
    [InlineData(1, 1)]
    [InlineData(99, 99)]
    public async Task Validate_NoneOrBothOwners_ShouldFailOnSingleOwnerRule(int? articleId, int? bikeModelId)
    {
        var result = await _validator.ValidateAsync(NewImage(articleId, bikeModelId));

        ValidationAssert.SingleError(result, SingleOwnerMessage);
    }
}
