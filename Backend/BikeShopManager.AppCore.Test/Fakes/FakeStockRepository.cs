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

    /// <summary>
    /// Returns the row with the given id, or null.
    /// </summary>
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.FirstOrDefault(entity => entity.Id == id));

    /// <summary>
    /// Returns the rows whose name column equals <paramref name="name"/>, sorted by id. Throws when no name
    /// selector was given.
    /// </summary>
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

    /// <summary>
    /// Returns every row.
    /// </summary>
    public Task<IEnumerable<TEntity>> GetAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_entities.AsEnumerable());

    /// <summary>
    /// Returns true when a row has the given id.
    /// </summary>
    public Task<bool> ExistAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.Any(entity => entity.Id == id));

    /// <summary>
    /// Returns the number of rows.
    /// </summary>
    public Task<int> GetCount(CancellationToken cancellationToken) =>
        Task.FromResult(_entities.Count);

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<int> AddAsync(TEntity obj, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>Thrown by DeleteAsync when set (ex : simulate a SQL foreign key violation).</summary>
    public Exception? DeleteException { get; init; }

    /// <summary>
    /// Throws <see cref="DeleteException"/> when set, otherwise removes the row and returns true if it
    /// existed.
    /// </summary>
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

    /// <summary>
    /// Throws <see cref="UpdateException"/> when set, otherwise records the update and returns true if the
    /// row exists.
    /// </summary>
    public Task<bool> UpdateAsync(int id, TEntity obj, CancellationToken cancellationToken)
    {
        if (UpdateException is not null)
            throw UpdateException;

        Updates.Add((id, obj));
        return Task.FromResult(_entities.Any(entity => entity.Id == id));
    }

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> ExistAsync(TEntity obj, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Result of ExistAndDifAsync : true simulates another row with the same unique fields.
    /// </summary>
    public bool ExistAndDifResult { get; init; }

    /// <summary>
    /// Returns <see cref="ExistAndDifResult"/>.
    /// </summary>
    public Task<bool> ExistAndDifAsync(int id, TEntity obj, CancellationToken cancellationToken) =>
        Task.FromResult(ExistAndDifResult);

    /// <summary>Result of GetReferencesAsync : set it to simulate rows still using the entity.</summary>
    public IReadOnlyDictionary<string, int> References { get; init; } =
        new Dictionary<string, int>();

    /// <summary>
    /// Returns <see cref="References"/>, whatever the id.
    /// </summary>
    public Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    ) => Task.FromResult(References);
}
