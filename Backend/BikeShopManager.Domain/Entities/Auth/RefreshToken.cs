using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.Domain.Entities.Auth;

public sealed class RefreshToken : Entity
{
    private RefreshToken(
        int id,
        int employeeId,
        string tokenHash,
        DateTime expiresAt,
        DateTime createdAt
    )
        : base(id)
    {
        EmployeeId = employeeId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public int EmployeeId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // When this token is rotated, we record the token that replaced it.
    public string? ReplacedByTokenHash { get; private set; }

    // A token is only usable if it has not been revoked and has not expired.
    public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;

    public static RefreshToken Create(
        int id,
        int employeeId,
        string tokenHash,
        DateTime expiresAt,
        DateTime createdAt
    )
    {
        //TODO : Validate inputs

        RefreshToken refreshToken = new RefreshToken(
            id,
            employeeId,
            tokenHash,
            expiresAt,
            createdAt
        );

        //TODO : Raise domain event

        return refreshToken;
    }

    //TODO : Add Update methods ?
}
