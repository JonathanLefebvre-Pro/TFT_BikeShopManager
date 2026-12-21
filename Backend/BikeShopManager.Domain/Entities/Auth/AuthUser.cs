using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.Domain.Entities;

public sealed class AuthUser : Entity
{
    private AuthUser(int id, Role role, JwtAccessToken accessToken, JwtRefreshToken refreshToken)
        : base(id)
    {
        Role = role;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public Role Role { get; private set; }
    public JwtAccessToken AccessToken { get; private set; }
    public JwtRefreshToken RefreshToken { get; private set; }

    public static AuthUser Create(
        int id,
        Role role,
        JwtAccessToken accessToken,
        JwtRefreshToken refreshToken
    )
    {
        //TODO : Validate inputs
        AuthUser authUser = new AuthUser(id, role, accessToken, refreshToken);

        //TODO : Raise domain event

        return authUser;
    }

    //TODO : Is Update methods usefull
    public void Update(Role role, JwtAccessToken accessToken, JwtRefreshToken refreshToken)
    {
        //TODO : Validate inputs
        Role = role;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }
}
