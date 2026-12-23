using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects.Auth;
using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.Entities;

public sealed class AuthUser : ValueObject
{
    private AuthUser(int id, Role role, JwtAccessToken accessToken, JwtRefreshToken refreshToken)
    {
        EmployeeId = id;
        EmployeeRole = role;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public int EmployeeId { get; private init; }
    public Role EmployeeRole { get; private init; }
    public JwtAccessToken AccessToken { get; private init; }
    public JwtRefreshToken RefreshToken { get; private init; }

    public static AuthUser Create(
        int employeeId,
        Role employeeRole,
        JwtAccessToken accessToken,
        JwtRefreshToken refreshToken
    )
    {
        //TODO : Validate inputs
        AuthUser authUser = new AuthUser(employeeId, employeeRole, accessToken, refreshToken);

        //TODO : Raise domain event

        return authUser;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return EmployeeId;
        yield return EmployeeRole;
        yield return AccessToken;
        yield return RefreshToken;
    }
}
