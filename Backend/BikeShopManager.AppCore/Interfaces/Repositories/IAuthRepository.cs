using BikeShopManager.Domain.Entities.Auth;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IAuthRepository
{
    Task<bool> RevokeAllActiveTokensAsync(int employeeId, CancellationToken cancellationToken);

    Task<bool> RevokeRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken);

    Task<RefreshToken?> GetRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken);

    Task<int> CreateRefreshToken(RefreshToken refreshToken, CancellationToken cancellationToken);

    Task<bool> ReplaceTokenHash(string oldTokenHash, string newTokenHash, CancellationToken cancellationToken);
}
