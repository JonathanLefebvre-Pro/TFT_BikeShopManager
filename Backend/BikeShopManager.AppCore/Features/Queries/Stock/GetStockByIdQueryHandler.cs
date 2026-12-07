using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Queries.Stock;

public class GetStockByIdQueryHandler<TEntity>(IStockRepository<TEntity> Repository)
    : IQueryHandlerAsync<GetStockByIdQuery<TEntity>, TEntity>
    where TEntity : StockEntityBase
{
    public async Task<Result<TEntity>> HandleAsync(
        GetStockByIdQuery<TEntity> query,
        CancellationToken cancellationToken
    )
    {
        TEntity? obj = await Repository.GetByIdAsync(query.Id, cancellationToken);
        if (obj is null)
            return Result<TEntity>.Failure(StockError<TEntity>.NotFound);

        return obj;
    }
}
