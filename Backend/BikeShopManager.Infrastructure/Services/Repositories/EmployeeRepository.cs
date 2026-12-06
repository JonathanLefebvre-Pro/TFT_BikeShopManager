using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class EmployeeRepository(IDbSession DbSession) : IEmployeeRepository
{
    private const string _tableName = @"Persons.Employees";

    public async Task<int> CreateEmployee(int userId, Employee employee, CancellationToken cancellationToken)
    {
        string EmployeeSqlQuery =
            @$"INSERT INTO {_tableName} (UserId, PasswordHash, SecurityStamp, HiredAt, ContractEndAt) 
                    OUTPUT INSERTED.ID 
                    VALUES (@UserId, @PasswordHash, @SecurityStamp, @HiredAt, @ContractEndAt)";
        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@UserId", userId);
        employeeParameters.Add("@PasswordHash", employee.PasswordHash);
        employeeParameters.Add("@SecurityStamp", employee.SecurityStamp);
        employeeParameters.Add("@HiredAt", employee.HiredAt);
        employeeParameters.Add("@ContractEndAt", employee.ContractEndAt);

        return await DbSession.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            EmployeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> DisableEmployee(int id, CancellationToken cancellationToken)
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

    public async Task<bool> EnableEmployee(int id, CancellationToken cancellationToken)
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

    public async Task<int> GetEmployeeUserId(int id, CancellationToken cancellationToken)
    {
        string employeeSqlQuery = @$"SELECT UserId FROM {_tableName} WHERE {_tableName}.Id=@Id";

        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<int>(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<Employee?> GetEmployeeById(int id, CancellationToken cancellationToken)
    {
        string employeeSqlQuery =
            @$"SELECT Id, UserId, PasswordHash, SecurityStamp, AccessFailedCount, LockoutEnd, HiredAt, ContractEndAt, IsActive, CreatedAt, UpdatedAt
                FROM {_tableName} 
                WHERE {_tableName}.Id=@Id";

        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Employee>(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<Employee?> GetEmployeeByUserId(int id, CancellationToken cancellationToken)
    {
        string employeesSqlQuery =
            @$"SELECT Id, UserId, PasswordHash, SecurityStamp, AccessFailedCount, LockoutEnd, HiredAt, ContractEndAt, IsActive, CreatedAt, UpdatedAt 
                FROM {_tableName} 
                WHERE {_tableName}.UserId=@Id";

        DynamicParameters employeesParameters = new DynamicParameters();
        employeesParameters.Add("@Id", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<Employee>(new CommandDefinition(
            employeesSqlQuery,
            employeesParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<IEnumerable<Employee>> GetEmployees(int offset, int limit, CancellationToken cancellationToken)
    {
        string employeesSqlQuery =
            @$"SELECT Id, UserId, PasswordHash, SecurityStamp, AccessFailedCount, LockoutEnd, HiredAt, ContractEndAt, IsActive, CreatedAt, UpdatedAt  
                FROM {_tableName}
                ORDER BY Id
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY";

        DynamicParameters employeesParameters = new DynamicParameters();
        employeesParameters.Add("@Offset", offset);
        employeesParameters.Add("@Limit", limit);

        return await DbSession.Connection.QueryAsync<Employee>(new CommandDefinition(
            employeesSqlQuery,
            employeesParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<int> GetEmployeesCount(CancellationToken cancellationToken)
    {
        string employeesSqlQuery = @$"SELECT COUNT(*) FROM {_tableName}";
        return await DbSession.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            employeesSqlQuery,
            transaction: DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> IsEmployeeExist(int id, CancellationToken cancellationToken)
    {
        string employeeSqlQuery = @$"SELECT Id FROM {_tableName} WHERE {_tableName}.Id=@Id";

        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);

        int employeeId = await DbSession.Connection.QuerySingleOrDefaultAsync<int>(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return employeeId is not 0;
    }

    public async Task<bool> UpdateEmployee(int id, Employee employee, CancellationToken cancellationToken)
    {
        string employeeSqlQuery =
            @$"UPDATE {_tableName} 
                SET HiredAt=@HiredAt, ContractEndAt=@ContractEndAt, UpdatedAt=@UpdatedAt
                WHERE {_tableName}.Id=@Id";
        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);
        employeeParameters.Add("@HiredAt", employee.HiredAt);
        employeeParameters.Add("@ContractEndAt", employee.ContractEndAt);
        employeeParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }

    public async Task<bool> UpdateEmployeePassword(
        int id,
        string passwordHash,
        string securityStamp,
        CancellationToken cancellationToken
    )
    {
        string employeeSqlQuery =
            @$"UPDATE {_tableName} 
                SET PasswordHash=@PasswordHash, SecurityStamp=@SecurityStamp, UpdatedAt=@UpdatedAt
                WHERE {_tableName}.Id=@Id";
        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);
        employeeParameters.Add("@PasswordHash", passwordHash);
        employeeParameters.Add("@SecurityStamp", securityStamp);
        employeeParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }

    public async Task<bool> UpdateEmployeeSecurityStamp(int id, string securityStamp, CancellationToken cancellationToken)
    {
        string employeeSqlQuery =
            @$"UPDATE {_tableName} 
                SET SecurityStamp=@SecurityStamp, UpdatedAt=@UpdatedAt
                WHERE {_tableName}.Id=@Id";
        DynamicParameters employeeParameters = new DynamicParameters();
        employeeParameters.Add("@Id", id);
        employeeParameters.Add("@SecurityStamp", securityStamp);
        employeeParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            employeeSqlQuery,
            employeeParameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }
}
