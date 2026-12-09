using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockCategoryRepository : StockRepositoryBase<Category>
{
    private readonly IDbSession _dbSession;

    public StockCategoryRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "Categories";
    }

    public override async Task<int> AddAsync(Category obj, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (Name, Description, ParentCategoryId, Domain)
                OUTPUT INSERTED.ID
                VALUES(@Name, @Description, @ParentCategoryId, @Domain)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);
        parameters.Add("@Description", obj.Description);
        parameters.Add("@ParentCategoryId", obj.ParentCategoryId);
        parameters.Add("@Domain", obj.Domain);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, Description, ParentCategoryId, Domain, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Category>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Category>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, Name, Description, ParentCategoryId, Domain, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Name=@Name
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", name);

        return await _dbSession.Connection.QueryAsync<Category>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Category>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, Description, ParentCategoryId, Domain, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        DynamicParameters parameters = new DynamicParameters();

        return await _dbSession.Connection.QueryAsync<Category>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        Category obj,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET Name=@Name, Description=@Description, ParentCategoryId=@ParentCategoryId, Domain=@Domain, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@Name", obj.Name);
        parameters.Add("@Description", obj.Description);
        parameters.Add("@ParentCategoryId", obj.ParentCategoryId);
        parameters.Add("@Domain", obj.Domain);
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

    public override async Task<bool> ExistAsync(Category obj, CancellationToken cancellationToken)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        /*if (obj.Id != 0)
        {
            Category? category = await GetAsync(obj.Id);
            return obj.Equals(category);
        }*/

        //Check if another object with the same name and same domain already exists in the database
        string sqlQuery =
            @$"SELECT Id FROM {GetTableCompleteName()} 
            WHERE Name=@Name AND Domain=@Domain 
            AND (ParentCategoryId=@ParentCategoryId
             OR (ParentCategoryId IS NULL AND @ParentCategoryId IS NULL))";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);
        parameters.Add("@Domain", obj.Domain);
        parameters.Add("@ParentCategoryId", obj.ParentCategoryId, System.Data.DbType.Int32);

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
        Category obj,
        CancellationToken cancellationToken
    )
    {
        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery =
            @$"SELECT Id FROM {GetTableCompleteName()} 
            WHERE Name=@Name AND Domain=@Domain 
            AND (ParentCategoryId=@ParentCategoryId
             OR (ParentCategoryId IS NULL AND @ParentCategoryId IS NULL))";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);
        parameters.Add("@Domain", obj.Domain);
        parameters.Add("@ParentCategoryId", obj.ParentCategoryId, System.Data.DbType.Int32);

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
            @$"SELECT 'Categories' AS TableName, COUNT(*) AS Total
                    FROM {GetSchemaName()}.Categories
                    WHERE ParentCategoryId=@Id
                UNION ALL
                SELECT 'Articles', COUNT(*)
                    FROM {GetSchemaName()}.Articles
                    WHERE CategoryId=@Id
                UNION ALL
                SELECT 'BikeModels', COUNT(*)
                    FROM {GetSchemaName()}.BikeModels
                    WHERE CategoryId=@Id";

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
