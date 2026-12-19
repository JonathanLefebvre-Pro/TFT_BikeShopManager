using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class DeleteStockCommandHandlerTest
{
    /// <summary>
    /// Checks that deleting an existing row succeeds and removes it.
    /// </summary>
    [Fact]
    public async Task Handle_ExistingRow_ShouldSucceed()
    {
        var repository = new FakeStockRepository<Brand>([TestEntities.Brand(1)]);
        var handler = new DeleteStockCommandHandler<Brand>(repository);

        var result = await handler.HandleAsync(
            new DeleteStockCommand<Brand>(1),
            CancellationToken.None
        );

        Assert.True(result.IsSuccess);
        Assert.Equal(0, await repository.GetCount(CancellationToken.None));
    }

    /// <summary>
    /// Checks that deleting an unknown id returns NotFound.
    /// </summary>
    [Fact]
    public async Task Handle_UnknownId_ShouldReturnNotFound()
    {
        var handler = new DeleteStockCommandHandler<Brand>(new FakeStockRepository<Brand>());

        var result = await handler.HandleAsync(
            new DeleteStockCommand<Brand>(99),
            CancellationToken.None
        );

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Brand>.NotFound.Code, result.Error.Code);
    }

    /// <summary>
    /// Checks that a row still used by other tables returns InUse with the counts, and is not deleted.
    /// </summary>
    [Fact]
    public async Task Handle_ReferencedRow_ShouldReturnInUseAndKeepTheRow()
    {
        // Simulates a Brand still used by 3 Articles (FK_Articles_Brands)
        var repository = new FakeStockRepository<Brand>([TestEntities.Brand(1)])
        {
            References = new Dictionary<string, int> { ["Articles"] = 3 },
        };
        var handler = new DeleteStockCommandHandler<Brand>(repository);

        var result = await handler.HandleAsync(
            new DeleteStockCommand<Brand>(1),
            CancellationToken.None
        );

        Assert.False(result.IsSuccess);
        Assert.Equal("StockBrandError.InUse", result.Error.Code);
        Assert.NotNull(result.Error.Errors);
        Assert.Equal(["3"], result.Error.Errors["Articles"]);
        // DeleteAsync was not called : the row is still there
        Assert.Equal(1, await repository.GetCount(CancellationToken.None));
    }

    /// <summary>
    /// Checks that a repository exception becomes a generic failure, with the exception kept for the logs and
    /// hidden from the client.
    /// </summary>
    [Fact]
    public async Task Handle_RepositoryThrows_ShouldReturnFailureInsteadOfThrowing()
    {
        // Simulates a SQL foreign key violation (ex : Brand still used by an Article)
        var repository = new FakeStockRepository<Brand>([TestEntities.Brand(1)])
        {
            DeleteException = new InvalidOperationException("FK_Articles_Brands"),
        };
        var handler = new DeleteStockCommandHandler<Brand>(repository);

        var result = await handler.HandleAsync(
            new DeleteStockCommand<Brand>(1),
            CancellationToken.None
        );

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Exception, result.Error);
        // The SQL message goes to the logs (through Result.Exception), never to the client
        Assert.DoesNotContain("FK_Articles_Brands", result.Error.Message);
        Assert.Same(repository.DeleteException, result.Exception);
    }
}
