using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class DeleteStockCommandHandlerTest
{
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

    [Fact]
    public async Task Handle_NothingDeleted_ShouldReturnNotDeleted()
    {
        var handler = new DeleteStockCommandHandler<Brand>(new FakeStockRepository<Brand>());

        var result = await handler.HandleAsync(
            new DeleteStockCommand<Brand>(99),
            CancellationToken.None
        );

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Brand>.NotDeleted.Code, result.Error.Code);
    }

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
