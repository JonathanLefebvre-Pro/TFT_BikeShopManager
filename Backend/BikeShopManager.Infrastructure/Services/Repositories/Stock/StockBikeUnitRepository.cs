using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockBikeUnitRepository : StockRepositoryBase<BikeUnit>
{
    private readonly IDbSession _dbSession;

    public StockBikeUnitRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "BikeUnits";
    }

    public override async Task<int> AddAsync(BikeUnit obj, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (BikeModelId, SerialNumber, LocationId, Status)
                OUTPUT INSERTED.ID
                VALUES(@BikeModelId, @SerialNumber, @LocationId, @Status)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@BikeModelId", obj.BikeModelId);
        parameters.Add("@SerialNumber", obj.SerialNumber);
        parameters.Add("@LocationId", obj.LocationId);
        parameters.Add("@Status", obj.Status);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<BikeUnit?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, BikeModelId, SerialNumber, LocationId, Status, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        return await _dbSession.Connection.QuerySingleOrDefaultAsync<BikeUnit>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<IEnumerable<BikeUnit>> GetByNameAsync(
        string serialNumber,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, BikeModelId, SerialNumber, LocationId, Status, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.SerialNumber=@SerialNumber
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@SerialNumber", serialNumber);

        return await _dbSession.Connection.QueryAsync<BikeUnit>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<BikeUnit>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, BikeModelId, SerialNumber, LocationId, Status, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<BikeUnit>(
            sqlQuery,
            transaction: _dbSession.Transaction
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        BikeUnit obj,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET BikeModelId=@BikeModelId, SerialNumber=@SerialNumber, LocationId=@LocationId, Status=@Status, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@BikeModelId", obj.BikeModelId);
        parameters.Add("@SerialNumber", obj.SerialNumber);
        parameters.Add("@LocationId", obj.LocationId);
        parameters.Add("@Status", obj.Status);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await _dbSession.Connection.ExecuteAsync(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return rows is not 0;
    }

    public override async Task<bool> ExistAsync(BikeUnit obj, CancellationToken cancellationToken)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        /*if (obj.Id != 0)
        {
            BikeUnit? bikeUnit = await GetAsync(obj.Id);
            return obj.Equals(bikeUnit);
        }*/

        //Check if another object with the same serial number already exists in the database
        string sqlQuery =
            @$"SELECT Id FROM {GetTableCompleteName()} WHERE SerialNumber=@SerialNumber";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@SerialNumber", obj.SerialNumber);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return value is not 0;
    }

    public override async Task<bool> ExistAndDifAsync(
        int id,
        BikeUnit obj,
        CancellationToken cancellationToken
    )
    {
        //Check if another object with the same serial number already exists in the database
        string sqlQuery =
            @$"SELECT Id FROM {GetTableCompleteName()} WHERE SerialNumber=@SerialNumber";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@SerialNumber", obj.SerialNumber);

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
