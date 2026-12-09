using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;

public abstract class StockRepositoryBase<TEntity> : IStockRepository<TEntity>
    where TEntity : StockEntityBase
{
    private readonly IDbSession _dbSession;

    protected StockRepositoryBase(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    private const string _schemaName = @"Stock";

    public abstract Task<int> AddAsync(TEntity obj, CancellationToken cancellationToken);

    public virtual async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"DELETE FROM {GetTableCompleteName()} WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        int rows = await _dbSession.Connection.ExecuteAsync(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return rows is not 0;
    }

    public virtual async Task<bool> ExistAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id FROM {GetTableCompleteName()} WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return value is not 0;
    }

    public virtual async Task<int> GetCount(CancellationToken cancellationToken)
    {
        string getUserSqlQuery = @$"SELECT COUNT(*) FROM {GetTableCompleteName()}";
        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                getUserSqlQuery,
                transaction: _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public abstract Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);
    public abstract Task<IEnumerable<TEntity>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken
    );
    public abstract Task<IEnumerable<TEntity>> GetAsync(CancellationToken cancellationToken);
    public abstract Task<bool> UpdateAsync(
        int id,
        TEntity obj,
        CancellationToken cancellationToken
    );
    public abstract Task<bool> ExistAsync(TEntity obj, CancellationToken cancellationToken);
    public abstract Task<bool> ExistAndDifAsync(
        int id,
        TEntity obj,
        CancellationToken cancellationToken
    );

    // Default : no table references this entity (Image, BikeUnit). Override when a foreign key points to the table.
    public virtual Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult<IReadOnlyDictionary<string, int>>(new Dictionary<string, int>());
    }

    protected string GetSchemaName()
    {
        return _schemaName;
    }

    protected string GetTableCompleteName()
    {
        return $"{_schemaName}.{GetTableName()}";
    }

    protected abstract string GetTableName();
}
