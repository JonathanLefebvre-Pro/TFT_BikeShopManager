using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IStockRepository<TEntity>
    where TEntity : StockEntityBase
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<TEntity>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<TEntity>> GetAsync(CancellationToken cancellationToken);
    Task<int> AddAsync(TEntity obj, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, TEntity obj, CancellationToken cancellationToken);
    Task<bool> ExistAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExistAsync(TEntity obj, CancellationToken cancellationToken);
    Task<bool> ExistAndDifAsync(int id, TEntity obj, CancellationToken cancellationToken);
    Task<int> GetCount(CancellationToken cancellationToken);

    /// Rows still using this entity, per table (ex : "Articles" => 3). Empty = the row can be deleted.
    Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    );
}
