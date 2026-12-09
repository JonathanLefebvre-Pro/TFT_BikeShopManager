using BikeShopManager.AppCore.Features.Queries.Stock;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class GetStockQueryHandlerTest
{
    [Fact]
    public async Task HandleAsync_EmptyTable_ShouldReturnEmptyList()
    {
        // An empty table is not an error : the API returns 200 [] instead of 404
        var handler = new GetStockQueryHandler<Brand>(new FakeStockRepository<Brand>());

        var result = await handler.HandleAsync(new GetStockQuery<Brand>(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
    }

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
