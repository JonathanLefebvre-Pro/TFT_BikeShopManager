using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Auth;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class AuthRepository(IDbSession DbSession) : IAuthRepository
{
    private const string _tableName = @"Persons.RefreshTokens";

    /// <summary>
    /// Revoke all active refresh tokens from this employee
    /// </summary>
    /// <param name="employeeId"></param>
    /// <returns></returns>
    public async Task<bool> RevokeAllActiveTokensAsync(int employeeId, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"UPDATE {_tableName} SET RevokedAt=@RevokedAt 
                WHERE EmployeeId=@EmployeeId 
                AND RevokedAt IS NULL";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@RevokedAt", DateTime.UtcNow);
        parameters.Add("@EmployeeId", employeeId);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }

    /// <summary>
    /// Get this refresh token from DB
    /// </summary>
    /// <param name="refreshTokenHash"></param>
    /// <returns></returns>
    public async Task<RefreshToken?> GetRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, EmployeeId, TokenHash, ExpiresAt, RevokedAt, ReplacedByTokenHash, CreatedAt 
                FROM {_tableName} 
                WHERE TokenHash=@TokenHash";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@TokenHash", refreshTokenHash);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<RefreshToken>(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    /// <summary>
    /// Add a new refresh token in DB
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    public async Task<int> CreateRefreshToken(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {_tableName} (EmployeeId, TokenHash, ExpiresAt, CreatedAt) 
                OUTPUT INSERTED.ID 
                VALUES (@EmployeeId, @TokenHash, @ExpiresAt, @CreatedAt)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@EmployeeId", refreshToken.EmployeeId);
        parameters.Add("@TokenHash", refreshToken.TokenHash);
        parameters.Add("@ExpiresAt", refreshToken.ExpiresAt);
        parameters.Add("@CreatedAt", refreshToken.CreatedAt);

        return await DbSession.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );
    }

    /// <summary>
    /// Revoke the selected refresh token
    /// </summary>
    /// <param name="refreshTokenHash"></param>
    /// <returns></returns>
    public async Task<bool> RevokeRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"UPDATE {_tableName} SET RevokedAt=@RevokedAt WHERE TokenHash=@TokenHash";
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@RevokedAt", DateTime.UtcNow);
        parameters.Add("@TokenHash", refreshTokenHash);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }

    /// <summary>
    /// Replaced the old token hash by the new one for refresh token rotation
    /// </summary>
    /// <param name="oldTokenHash"></param>
    /// <param name="newTokenHash"></param>
    /// <returns></returns>
    public async Task<bool> ReplaceTokenHash(string oldTokenHash, string newTokenHash, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"UPDATE {_tableName} SET ReplacedByTokenHash=@ReplacedByTokenHash, RevokedAt=@RevokedAt WHERE TokenHash=@TokenHash";
        DynamicParameters parameters = new DynamicParameters();
        //Set the replacedByTokenHash from the old refresh token by the new token hash
        parameters.Add("@ReplacedByTokenHash", newTokenHash);
        //Set the revokedAt from the old refresh token to UtcNow
        parameters.Add("@RevokedAt", DateTime.UtcNow);
        parameters.Add("@TokenHash", oldTokenHash);

        int rows = await DbSession.Connection.ExecuteAsync(new CommandDefinition(
            sqlQuery,
            parameters,
            DbSession.Transaction,
            cancellationToken: cancellationToken)
        );

        return rows is not 0;
    }
}
