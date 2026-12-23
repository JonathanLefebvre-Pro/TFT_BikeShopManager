using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects.Auth;

public class JwtRefreshToken : ValueObject
{
    public JwtRefreshToken(string token, DateTime expireAt)
    {
        Token = token;
        ExpireAt = expireAt;
    }

    public string Token { get; private init; }
    public DateTime ExpireAt { get; private init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Token;
        yield return ExpireAt;
    }
}
