using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockLocationRepository : StockRepositoryBase<Location>
{
    private readonly IDbSession _dbSession;

    public StockLocationRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "Locations";
    }

    public override async Task<int> AddAsync(Location obj)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (Name)
                OUTPUT INSERTED.ID
                VALUES(@Name)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<Location?> GetAsync(int id)
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Location>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<Location?> GetAsync(string name)
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Name=@Name";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", name);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Location>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<IEnumerable<Location>> GetAsync()
    {
        string sqlQuery =
            @$"SELECT Id, Name, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<Location>(
            sqlQuery,
            transaction: _dbSession.Transaction
        );
    }

    public override async Task<bool> UpdateAsync(int id, Location obj)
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
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return rows is not 0;
    }

    public override async Task<bool> ExistAsync(Location obj)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        /*if (obj.Id != 0)
        {
            Location? location = await GetAsync(obj.Id);
            return obj.Equals(location);
        }*/

        //Check if another object with the same name already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Name=@Name";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return value is not 0;
    }

    public override async Task<bool> ExistAndDifAsync(int id, Location obj)
    {
        //Check if another object with the same name already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE Name=@Name";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        if (value is not 0 && value != id)
            return true;

        return false;
    }
}
