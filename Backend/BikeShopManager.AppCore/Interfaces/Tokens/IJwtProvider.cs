using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.ValueObjects.Auth;

namespace BikeShopManager.AppCore.Interfaces.Tokens;

public interface IJwtProvider
{
    Task<JwtAccessToken> GenerateAccessToken(Employee employee);
    Task<JwtRefreshToken> GenerateRefreshToken();
    string HashRefreshToken(string token);
}
