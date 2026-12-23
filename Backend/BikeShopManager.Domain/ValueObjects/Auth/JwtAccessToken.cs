using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.Domain.ValueObjects.Auth;

public enum TokenType
{
    Bearer,
}

public class JwtAccessToken : ValueObject
{
    public JwtAccessToken(string token, DateTime expireAt)
    {
        Token = token;
        ExpireAt = expireAt;
    }

    public string Token { get; private init; }
    public DateTime ExpireAt { get; private init; }
    public TokenType Type { get; init; } = TokenType.Bearer;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Token;
        yield return ExpireAt;
        yield return Type;
    }
}
