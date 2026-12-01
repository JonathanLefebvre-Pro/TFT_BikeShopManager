using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class CustomerRepository(IDbSession DbSession) : ICustomerRepository
{
    private const string _tableName = @"Persons.Customers";

    public async Task<int> CreateCustomer(int userId, string? vatNumber)
    {
        string insertCustomerSqlQuery =
            @$"INSERT INTO @TableName (UserId, VatNumber) 
                    OUTPUT INSERTED.ID 
                    VALUES (@UserId, @VatNumber)";
        DynamicParameters insertCustomerParameters = new DynamicParameters();
        insertCustomerParameters.Add("@TableName", _tableName);
        insertCustomerParameters.Add("@UserId", userId);
        insertCustomerParameters.Add("@VatNumber", vatNumber);

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            insertCustomerSqlQuery,
            insertCustomerParameters,
            DbSession.Transaction
        );
    }

    public async Task<bool> DisableCustomer(int id)
    {
        string sqlQuery =
            @$"UPDATE @TableName 
                SET IsActive=@IsActive, UpdatedAt=@UpdatedAt
                WHERE @TableName.Id = @Id
                AND @TableName.IsActive='true'";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@TableName", _tableName);
        parameters.Add("@Id", id);
        parameters.Add("@IsActive", false);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int row = await DbSession.Connection.ExecuteAsync(
            sqlQuery,
            parameters,
            DbSession.Transaction
        );

        return row is not 0;
    }

    public async Task<bool> EnableCustomer(int id)
    {
        string sqlQuery =
            @$"UPDATE @TableName 
                SET IsActive=@IsActive, UpdatedAt=@UpdatedAt
                WHERE @TableName.Id = @Id 
                AND @TableName.IsActive='false'";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@TableName", _tableName);
        parameters.Add("@Id", id);
        parameters.Add("@IsActive", true);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int row = await DbSession.Connection.ExecuteAsync(
            sqlQuery,
            parameters,
            DbSession.Transaction
        );

        return row is not 0;
    }

    public async Task<Customer?> GetCustomerById(int id)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM @TableName 
                WHERE @TableName.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Customer>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );
    }

    public async Task<Customer?> GetCustomerByUserId(int id)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM @TableName 
                WHERE @TableName.UserId=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Customer>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );
    }

    public async Task<IEnumerable<Customer>> GetCustomers(int offset, int limit)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM @TableName
                ORDER BY Id
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Offset", offset);
        customerParameters.Add("@Limit", limit);

        return await DbSession.Connection.QueryAsync<Customer>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );
    }

    public async Task<int> GetCustomersCount()
    {
        string customerSqlQuery = @$"SELECT COUNT(*) FROM @TableName";
        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        return await DbSession.Connection.ExecuteScalarAsync<int>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );
    }

    public async Task<int> GetCustomerUserId(int id)
    {
        string customerSqlQuery = @$"SELECT UserId FROM @TableName WHERE @TableName.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<int>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );
    }

    public async Task<bool> IsCustomerExist(int id)
    {
        string customerSqlQuery = @$"SELECT Id FROM @TableName WHERE @TableName.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Id", id);

        int customerId = await DbSession.Connection.QuerySingleOrDefaultAsync<int>(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );

        return customerId is not 0;
    }

    public async Task<bool> UpdateCustomer(int id, string? vatNumber)
    {
        string customerSqlQuery =
            @$"UPDATE @TableName 
                SET VatNumber=@VatNumber, UpdatedAt=@UpdatedAt 
                WHERE @TableName.Id=@Id";
        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@TableName", _tableName);
        customerParameters.Add("@Id", id);
        customerParameters.Add("@VatNumber", vatNumber);
        customerParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction
        );

        return rows is not 0;
    }
}
