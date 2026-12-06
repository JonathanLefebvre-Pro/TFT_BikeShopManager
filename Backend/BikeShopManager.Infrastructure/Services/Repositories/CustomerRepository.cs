using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class CustomerRepository(IDbSession DbSession) : ICustomerRepository
{
    private const string _tableName = @"Persons.Customers";

    public async Task<int> CreateCustomer(int userId, string? vatNumber, CancellationToken cancellationToken)
    {
        string insertCustomerSqlQuery =
            @$"INSERT INTO {_tableName} (UserId, VatNumber) 
                    OUTPUT INSERTED.ID 
                    VALUES (@UserId, @VatNumber)";
        DynamicParameters insertCustomerParameters = new DynamicParameters();
        insertCustomerParameters.Add("@UserId", userId);
        insertCustomerParameters.Add("@VatNumber", vatNumber);

        return await DbSession.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            insertCustomerSqlQuery,
            insertCustomerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> DisableCustomer(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"UPDATE {_tableName} 
                SET IsActive=@IsActive, UpdatedAt=@UpdatedAt
                WHERE {_tableName}.Id = @Id
                AND {_tableName}.IsActive='true'";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@IsActive", false);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int row = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return row is not 0;
    }

    public async Task<bool> EnableCustomer(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"UPDATE {_tableName} 
                SET IsActive=@IsActive, UpdatedAt=@UpdatedAt
                WHERE {_tableName}.Id = @Id 
                AND {_tableName}.IsActive='false'";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@IsActive", true);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int row = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return row is not 0;
    }

    public async Task<Customer?> GetCustomerById(int id, CancellationToken cancellationToken)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM {_tableName} 
                WHERE {_tableName}.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Customer>(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<Customer?> GetCustomerByUserId(int id, CancellationToken cancellationToken)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM {_tableName} 
                WHERE {_tableName}.UserId=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Customer>(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<IEnumerable<Customer>> GetCustomers(int offset, int limit, CancellationToken cancellationToken)
    {
        string customerSqlQuery =
            @$"SELECT Id, UserId, VatNumber, IsActive, CreatedAt, UpdatedAt 
                FROM {_tableName}
                ORDER BY Id
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Offset", offset);
        customerParameters.Add("@Limit", limit);

        return await DbSession.Connection.QueryAsync<Customer>(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<int> GetCustomersCount(CancellationToken cancellationToken)
    {
        string customerSqlQuery = @$"SELECT COUNT(*) FROM {_tableName}";
        return await DbSession.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            customerSqlQuery,
            transaction: DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<int> GetCustomerUserId(int id, CancellationToken cancellationToken)
    {
        string customerSqlQuery = @$"SELECT UserId FROM {_tableName} WHERE {_tableName}.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<int>(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> IsCustomerExist(int id, CancellationToken cancellationToken)
    {
        string customerSqlQuery = @$"SELECT Id FROM {_tableName} WHERE {_tableName}.Id=@Id";

        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Id", id);

        int customerId = await DbSession.Connection.QuerySingleOrDefaultAsync<int>(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return customerId is not 0;
    }

    public async Task<bool> UpdateCustomer(int id, string? vatNumber, CancellationToken cancellationToken)
    {
        string customerSqlQuery =
            @$"UPDATE {_tableName} 
                SET VatNumber=@VatNumber, UpdatedAt=@UpdatedAt 
                WHERE {_tableName}.Id=@Id";
        DynamicParameters customerParameters = new DynamicParameters();
        customerParameters.Add("@Id", id);
        customerParameters.Add("@VatNumber", vatNumber);
        customerParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            customerSqlQuery,
            customerParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }
}
