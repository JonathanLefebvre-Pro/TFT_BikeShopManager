using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IStockRepository<TEntity>
    where TEntity : StockEntityBase
{
    Task<TEntity?> GetAsync(int id, CancellationToken cancellationToken);
    Task<TEntity?> GetAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<TEntity>> GetAsync(CancellationToken cancellationToken);
    Task<int> AddAsync(TEntity obj, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, TEntity obj, CancellationToken cancellationToken);
    Task<bool> ExistAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExistAsync(TEntity obj, CancellationToken cancellationToken);
    Task<bool> ExistAndDifAsync(int id, TEntity obj, CancellationToken cancellationToken);
}
