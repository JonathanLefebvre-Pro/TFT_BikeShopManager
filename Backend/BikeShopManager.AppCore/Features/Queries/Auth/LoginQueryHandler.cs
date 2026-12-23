using BikeShopManager.AppCore.Extensions;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.AppCore.Interfaces.Tokens;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Auth;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects.Auth;
using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Features.Queries.Auth;

public class LoginQueryHandler(
    IAuthRepository AuthRepository,
    IJwtProvider JwtProvider,
    IEmployeeRepository EmployeeRepository,
    IEmployeeRoleRepository EmployeeRoleRepository,
    IUserRepository UserRepository,
    IRoleRepository RoleRepository,
    ILogger<LoginQueryHandler> Logger
) : IQueryHandlerAsync<LoginQuery, AuthUser>
{
    public async Task<Result<AuthUser>> HandleAsync(
        LoginQuery query,
        CancellationToken cancellationToken
    )
    {
        Logger.LogInformation("Entering login query");
        try
        {
            //Try to authenticate user
            //Check if the user exist by email (login)
            ExistingUser? existingUser = await UserRepository.GetUserByMail(
                query.Login,
                cancellationToken
            );
            if (existingUser is null)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //Get employee data by user id
            Employee? employee = await EmployeeRepository.GetEmployeeByUserId(
                existingUser.Id,
                cancellationToken
            );
            if (employee is null)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //If employee account is disabled -> reject
            if (!employee.IsActive)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //Get user data by id
            User? user = await UserRepository.GetUserById(employee.UserId, cancellationToken);
            if (user is null)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //Set employer user data
            employee.UpdateUser(user);

            //Get employee role
            int roleId = await EmployeeRoleRepository.GetEmployeeRole(
                employee.Id,
                cancellationToken
            );
            Role? role = await RoleRepository.GetRoleById(roleId, cancellationToken);
            if (role is null)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //Set employee role data
            employee.UpdateRole(role);

            //Verify password (check given password with stored password hash in DB)
            bool isPasswordVerified = PasswordHashExtension.VerifyPassword(
                query.Password,
                employee.PasswordHash
            );

            //If password is not valid -> Reject
            if (!isPasswordVerified)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            //The user is authenticated -> generate a new AccessToken
            JwtAccessToken jwtAccessToken = await JwtProvider.GenerateAccessToken(employee);

            //Generate the refresh token
            JwtRefreshToken jwtRefreshToken = await JwtProvider.GenerateRefreshToken();

            //Create a new RefreshToken object from the one that is returned on the TokenResponse that also contains the AccessToken
            RefreshToken refreshToken = RefreshToken.Create(
                employee.Id,
                JwtProvider.HashRefreshToken(jwtRefreshToken.Token),
                jwtAccessToken.ExpireAt,
                DateTime.UtcNow
            );

            //Store the new RefreshToken object on DB
            int newRefreshTokenId = await AuthRepository.CreateRefreshToken(
                refreshToken,
                cancellationToken
            );
            if (newRefreshTokenId is 0)
                return Result<AuthUser>.Failure(AuthError.NotAuthorized);

            AuthUser result = AuthUser.Create(
                employee.Id,
                employee.Role,
                jwtAccessToken,
                jwtRefreshToken
            );

            //Return the token response object (contains Access/Refresh tokens)
            Logger.LogInformation("Exiting login query");
            return Result<AuthUser>.Success(result);
        }
        catch (Exception ex)
        {
            // Logged (with the stack trace) by the dispatcher, the client gets a generic message
            return ex;
        }
    }
}
