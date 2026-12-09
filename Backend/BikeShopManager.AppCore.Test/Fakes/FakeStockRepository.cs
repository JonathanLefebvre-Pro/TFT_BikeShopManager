using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IStockRepository{TEntity}"/> (the project has no mocking library).
/// Only the read methods used by handlers and entity validators, DeleteAsync, UpdateAsync and
/// ExistAndDifAsync are implemented :
/// the other write methods throw, so an unexpected call makes the test fail loudly.
/// </summary>
internal sealed class FakeStockRepository<TEntity> : IStockRepository<TEntity>
    where TEntity : StockEntityBase
{
    private readonly List<TEntity> _entities;
    private readonly Func<TEntity, string>? _nameSelector;

    /// <param name="entities">The rows "in the database".</param>
    /// <param name="nameSelector">The column used by GetByNameAsync (ex : image => image.ImageName).</param>
    public FakeStockRepository(
        IEnumerable<TEntity>? entities = null,
        Func<TEntity, string>? nameSelector = null
    )
    {
        _entities = entities?.ToList() ?? [];
        _nameSelector = nameSelector;
    }

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.FirstOrDefault(entity => entity.Id == id));

    public Task<IEnumerable<TEntity>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        if (_nameSelector is null)
            throw new InvalidOperationException("Pass a nameSelector to use GetByNameAsync.");

        return Task.FromResult(
            _entities
                .Where(entity => _nameSelector(entity) == name)
                .OrderBy(entity => entity.Id)
                .AsEnumerable()
        );
    }

    public Task<IEnumerable<TEntity>> GetAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_entities.AsEnumerable());

    public Task<bool> ExistAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.Any(entity => entity.Id == id));

    public Task<int> GetCount(CancellationToken cancellationToken) =>
        Task.FromResult(_entities.Count);

    public Task<int> AddAsync(TEntity obj, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>Thrown by DeleteAsync when set (ex : simulate a SQL foreign key violation).</summary>
    public Exception? DeleteException { get; init; }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (DeleteException is not null)
            throw DeleteException;

        return Task.FromResult(_entities.RemoveAll(entity => entity.Id == id) > 0);
    }

    /// <summary>Thrown by UpdateAsync when set (ex : simulate a SQL error).</summary>
    public Exception? UpdateException { get; init; }

    /// <summary>(Id, Entity) pairs received by UpdateAsync.</summary>
    public List<(int Id, TEntity Entity)> Updates { get; } = [];

    public Task<bool> UpdateAsync(int id, TEntity obj, CancellationToken cancellationToken)
    {
        if (UpdateException is not null)
            throw UpdateException;

        Updates.Add((id, obj));
        return Task.FromResult(_entities.Any(entity => entity.Id == id));
    }

    public Task<bool> ExistAsync(TEntity obj, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Result of ExistAndDifAsync : true simulates another row with the same unique fields.
    /// </summary>
    public bool ExistAndDifResult { get; init; }

    public Task<bool> ExistAndDifAsync(int id, TEntity obj, CancellationToken cancellationToken) =>
        Task.FromResult(ExistAndDifResult);

    /// <summary>Result of GetReferencesAsync : set it to simulate rows still using the entity.</summary>
    public IReadOnlyDictionary<string, int> References { get; init; } =
        new Dictionary<string, int>();

    public Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    ) => Task.FromResult(References);
}
