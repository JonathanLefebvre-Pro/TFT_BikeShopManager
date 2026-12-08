using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockBrandRepository : StockRepositoryBase<Brand>
{
    private readonly IDbSession _dbSession;

    public StockBrandRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "Brands";
    }

    public override async Task<int> AddAsync(Brand obj, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (Name)
                OUTPUT INSERTED.ID
                VALUES(@Name)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<Brand?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Brand>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Brand>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Name=@Name
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", name);

        return await _dbSession.Connection.QueryAsync<Brand>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Brand>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<Brand>(
            new CommandDefinition(
                sqlQuery,
                transaction: _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        Brand obj,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET Name=@Name, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@Name", obj.Name);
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

    public override async Task<bool> ExistAsync(Brand obj, CancellationToken cancellationToken)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        /*if (obj.Id != 0)
        {
            Brand? brand = await GetAsync(obj.Id);
            return obj.Equals(brand);
        }*/

        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Name=@Name";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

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
        Brand obj,
        CancellationToken cancellationToken
    )
    {
        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Name=@Name";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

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
                    WHERE BrandId=@Id
                UNION ALL
                SELECT 'BikeModels', COUNT(*)
                    FROM {GetSchemaName()}.BikeModels
                    WHERE BrandId=@Id";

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
