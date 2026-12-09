using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Queries.Stock;

public class GetStockQueryHandler<TEntity>(IStockRepository<TEntity> Repository)
    : IQueryHandlerAsync<GetStockQuery<TEntity>, IEnumerable<TEntity>>
    where TEntity : StockEntityBase
{
    public async Task<Result<IEnumerable<TEntity>>> HandleAsync(
        GetStockQuery<TEntity> query,
        CancellationToken cancellationToken
    )
    {
        // An empty table is not an error : the API returns 200 with an empty list
        IEnumerable<TEntity> objs = await Repository.GetAsync(cancellationToken) ?? [];

        return Result<IEnumerable<TEntity>>.Success(objs);
    }
}
