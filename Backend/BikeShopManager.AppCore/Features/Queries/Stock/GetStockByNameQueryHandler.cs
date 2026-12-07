using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Queries.Stock;

public class GetStockByNameQueryHandler<TEntity>(IStockRepository<TEntity> Repository)
    : IQueryHandlerAsync<GetStockByNameQuery<TEntity>, IEnumerable<TEntity>>
    where TEntity : StockEntityBase
{
    // The name is not unique for every entity (ex : Image.ImageName, Article.Name, Category.Name),
    // so the search returns every match instead of a single object
    public async Task<Result<IEnumerable<TEntity>>> HandleAsync(
        GetStockByNameQuery<TEntity> query,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<TEntity> objs = await Repository.GetByNameAsync(query.Name, cancellationToken);
        if (objs is null || !objs.Any())
            return Result<IEnumerable<TEntity>>.Failure(StockError<TEntity>.NotFound);

        return Result<IEnumerable<TEntity>>.Success(objs);
    }
}
