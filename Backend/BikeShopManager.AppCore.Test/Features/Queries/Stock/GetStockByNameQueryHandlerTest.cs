using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Queries.Stock;
using BikeShopManager.AppCore.Interfaces.Repositories;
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
    public async Task HandleAsync_NoMatch_ShouldReturnNotFound()
    {
        var repository = new FakeImageRepository([NewImage(1, "Vue de face", 1)]);
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Inconnue"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(StockError<Image>.NotFound, result.Error);
    }

    [Fact]
    public async Task HandleAsync_SingleMatch_ShouldReturnOneItem()
    {
        var repository = new FakeImageRepository([NewImage(1, "Vue de face", 1), NewImage(2, "Vue de profil", 1)]);
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Vue de face"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, Assert.Single(result.Data).Id);
    }

    [Fact]
    public async Task HandleAsync_DuplicateNames_ShouldReturnAllMatches()
    {
        // Duplicate ImageName are allowed : two products can both have a "Vue de face" image
        var repository = new FakeImageRepository(
            [NewImage(1, "Vue de face", 1), NewImage(2, "Vue de face", 2), NewImage(3, "Vue de profil", 1)]
        );
        var handler = new GetStockByNameQueryHandler<Image>(repository);

        var result = await handler.HandleAsync(new GetStockByNameQuery<Image>("Vue de face"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal([1, 2], result.Data.Select(image => image.Id));
    }

    // Hand-written fake : only GetByNameAsync is used by the handler
    private sealed class FakeImageRepository(IEnumerable<Image> images) : IStockRepository<Image>
    {
        public Task<IEnumerable<Image>> GetByNameAsync(string name, CancellationToken cancellationToken) =>
            Task.FromResult(images.Where(image => image.ImageName == name).OrderBy(image => image.Id).AsEnumerable());

        public Task<Image?> GetAsync(int id, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<IEnumerable<Image>> GetAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<int> AddAsync(Image obj, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<bool> UpdateAsync(int id, Image obj, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<bool> ExistAsync(int id, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<bool> ExistAsync(Image obj, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<bool> ExistAndDifAsync(int id, Image obj, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<int> GetCount(CancellationToken cancellationToken) => throw new NotImplementedException();
    }
}
