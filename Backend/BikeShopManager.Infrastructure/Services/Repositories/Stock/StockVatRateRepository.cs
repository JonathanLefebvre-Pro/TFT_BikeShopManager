using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockVatRateRepository : StockRepositoryBase<VatRate>
{
    private readonly IDbSession _dbSession;

    public StockVatRateRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "VatRates";
    }

    public override async Task<int> AddAsync(VatRate obj, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (Label, Rate)
                OUTPUT INSERTED.ID
                VALUES(@Label, @Rate)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Label", obj.Label);
        parameters.Add("@Rate", obj.Rate);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<VatRate?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Label, Rate, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<VatRate>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<VatRate>> GetByNameAsync(
        string label,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, Label, Rate, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Label=@Label
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Label", label);

        return await _dbSession.Connection.QueryAsync<VatRate>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<VatRate>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Label, Rate, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<VatRate>(
            new CommandDefinition(
                sqlQuery,
                transaction: _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        VatRate obj,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET Label=@Label, Rate=@Rate, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@Label", obj.Label);
        parameters.Add("@Rate", obj.Rate);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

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

    public override async Task<bool> ExistAsync(VatRate obj, CancellationToken cancellationToken)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        /*if (obj.Id != 0)
        {
            VatRate? vatRate = await GetAsync(obj.Id);
            return obj.Equals(vatRate);
        }*/

        //Check if another object with the same Label already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Label=@Label";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Label", obj.Label);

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

    public override async Task<bool> ExistAndDifAsync(
        int id,
        VatRate obj,
        CancellationToken cancellationToken
    )
    {
        //Check if another object with the same Label already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Label=@Label";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Label", obj.Label);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        if (value is not 0 && value != id)
            return true;

        return false;
    }

    public override async Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT 'Articles' AS TableName, COUNT(*) AS Total
                    FROM {GetSchemaName()}.Articles
                    WHERE VatRateId=@Id
                UNION ALL
                SELECT 'BikeModels', COUNT(*)
                    FROM {GetSchemaName()}.BikeModels
                    WHERE VatRateId=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        IEnumerable<(string TableName, int Total)> rows = await _dbSession.Connection.QueryAsync<(
            string TableName,
            int Total
        )>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return rows.Where(row => row.Total > 0)
            .ToDictionary(row => row.TableName, row => row.Total);
    }
}
