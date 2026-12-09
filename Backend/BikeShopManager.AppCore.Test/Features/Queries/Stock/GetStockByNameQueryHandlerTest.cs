using BikeShopManager.AppCore.Features.Queries.Stock;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class GetStockByNameQueryHandlerTest
{
    private static Image NewImage(int id, string imageName, int articleId) =>
        new()
        {
            Id = id,
            ArticleId = articleId,
            Url = $"https://www.example.com/images/{id}.jpg",
            ImageName = imageName
        };

    [Fact]
    public async Task HandleAsync_NoMatch_ShouldReturnEmptyList()
    {
        // No match is not an error : the API returns 200 [] (same as GetAsync on an empty table)
        var repository = new FakeStockRepository<Image>([NewImage(1, "Vue de face", 1)], image => image.ImageName);
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Inconnue"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task HandleAsync_SingleMatch_ShouldReturnOneItem()
    {
        var repository = new FakeStockRepository<Image>([NewImage(1, "Vue de face", 1), NewImage(2, "Vue de profil", 1)], image => image.ImageName);
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Vue de face"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, Assert.Single(result.Data).Id);
    }

    [Fact]
    public async Task HandleAsync_DuplicateNames_ShouldReturnAllMatches()
    {
        // Duplicate ImageName are allowed : two products can both have a "Vue de face" image
        var repository = new FakeStockRepository<Image>([NewImage(1, "Vue de face", 1), NewImage(2, "Vue de face", 2), NewImage(3, "Vue de profil", 1)], image => image.ImageName);
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Vue de face"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal([1, 2], result.Data.Select(image => image.Id));
    }
}
