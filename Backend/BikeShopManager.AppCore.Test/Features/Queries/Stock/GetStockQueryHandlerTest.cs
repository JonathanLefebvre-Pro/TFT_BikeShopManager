using BikeShopManager.AppCore.Features.Queries.Stock;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class GetStockQueryHandlerTest
{
    /// <summary>
    /// Checks that an empty table returns a success with an empty list, not an error.
    /// </summary>
    [Fact]
    public async Task HandleAsync_EmptyTable_ShouldReturnEmptyList()
    {
        // An empty table is not an error : the API returns 200 [] instead of 404
        var handler = new GetStockQueryHandler<Brand>(new FakeStockRepository<Brand>());

        var result = await handler.HandleAsync(new GetStockQuery<Brand>(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
    }

    /// <summary>
    /// Checks that the handler returns every row of the table.
    /// </summary>
    [Fact]
    public async Task HandleAsync_FilledTable_ShouldReturnAllRows()
    {
        var repository = new FakeStockRepository<Brand>([
            TestEntities.Brand(1),
            TestEntities.Brand(2),
        ]);
        var handler = new GetStockQueryHandler<Brand>(repository);

        var result = await handler.HandleAsync(new GetStockQuery<Brand>(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal([1, 2], result.Data.Select(brand => brand.Id));
    }
}
