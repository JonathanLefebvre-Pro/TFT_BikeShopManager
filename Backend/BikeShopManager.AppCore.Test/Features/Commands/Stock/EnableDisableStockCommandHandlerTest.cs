using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class EnableDisableStockCommandHandlerTest
{
    /// <summary>Activable side of the repository : records the calls, returns the configured value.</summary>
    private sealed class FakeActivableRepository(bool result = true)
        : IStockActivableRepository<Article>
    {
        public List<string> Calls { get; } = [];

        /// <summary>
        /// Records the call and returns the configured result.
        /// </summary>
        public Task<bool> Enable(int id, CancellationToken cancellationToken)
        {
            Calls.Add($"Enable {id}");
            return Task.FromResult(result);
        }

        /// <summary>
        /// Records the call and returns the configured result.
        /// </summary>
        public Task<bool> Disable(int id, CancellationToken cancellationToken)
        {
            Calls.Add($"Disable {id}");
            return Task.FromResult(result);
        }
    }

    /// <summary>
    /// Returns a repository that holds one article, with id 1.
    /// </summary>
    private static FakeStockRepository<Article> ExistingArticles() =>
        new([TestEntities.Article(1)]);

    /// <summary>
    /// Checks that enabling an existing article succeeds and calls Enable once with its id.
    /// </summary>
    [Fact]
    public async Task Enable_ExistingId_ShouldSucceed()
    {
        var activable = new FakeActivableRepository();
        var handler = new EnableStockCommandHandler<Article>(activable, ExistingArticles());

        var result = await handler.HandleAsync(
            new EnableStockCommand<Article>(1),
            CancellationToken.None
        );

        Assert.True(result.IsSuccess);
        Assert.Equal(["Enable 1"], activable.Calls);
    }

    /// <summary>
    /// Checks that enabling an unknown id returns NotFound without calling the repository.
    /// </summary>
    [Fact]
    public async Task Enable_UnknownId_ShouldReturnNotFoundWithoutUpdating()
    {
        var activable = new FakeActivableRepository();
        var handler = new EnableStockCommandHandler<Article>(activable, ExistingArticles());

        var result = await handler.HandleAsync(
            new EnableStockCommand<Article>(99),
            CancellationToken.None
        );

        Assert.Equal(StockError<Article>.NotFound, result.Error);
        Assert.Empty(activable.Calls);
    }

    /// <summary>
    /// Checks that NotEnabled is returned when the repository reports that nothing was updated.
    /// </summary>
    [Fact]
    public async Task Enable_NothingUpdated_ShouldReturnNotEnabled()
    {
        var handler = new EnableStockCommandHandler<Article>(
            new FakeActivableRepository(result: false),
            ExistingArticles()
        );

        var result = await handler.HandleAsync(
            new EnableStockCommand<Article>(1),
            CancellationToken.None
        );

        Assert.Equal(StockError<Article>.NotEnabled, result.Error);
    }

    /// <summary>
    /// Checks that disabling an existing article succeeds and calls Disable once with its id.
    /// </summary>
    [Fact]
    public async Task Disable_ExistingId_ShouldSucceed()
    {
        var activable = new FakeActivableRepository();
        var handler = new DisableStockCommandHandler<Article>(activable, ExistingArticles());

        var result = await handler.HandleAsync(
            new DisableStockCommand<Article>(1),
            CancellationToken.None
        );

        Assert.True(result.IsSuccess);
        Assert.Equal(["Disable 1"], activable.Calls);
    }

    /// <summary>
    /// Checks that disabling an unknown id returns NotFound without calling the repository.
    /// </summary>
    [Fact]
    public async Task Disable_UnknownId_ShouldReturnNotFoundWithoutUpdating()
    {
        var activable = new FakeActivableRepository();
        var handler = new DisableStockCommandHandler<Article>(activable, ExistingArticles());

        var result = await handler.HandleAsync(
            new DisableStockCommand<Article>(99),
            CancellationToken.None
        );

        Assert.Equal(StockError<Article>.NotFound, result.Error);
        Assert.Empty(activable.Calls);
    }
}
