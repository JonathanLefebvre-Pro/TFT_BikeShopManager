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

    public int EmployeeId { get; private set; }
    public Role EmployeeRole { get; private set; }
    public JwtAccessToken AccessToken { get; private set; }
    public JwtRefreshToken RefreshToken { get; private set; }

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

    //TODO : Is Update methods usefull
    public void Update(Role role, JwtAccessToken accessToken, JwtRefreshToken refreshToken)
    {
        //TODO : Validate inputs
        EmployeeRole = role;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        throw new NotImplementedException();
    }
}
