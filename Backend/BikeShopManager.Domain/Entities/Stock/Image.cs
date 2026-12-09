namespace BikeShopManager.Domain.Entities.Stock;

public class Image : StockEntityBase, IEquatable<Image>
{
    public int? ArticleId { get; set; }
    public int? BikeModelId { get; set; }
    public required string Url { get; set; } = string.Empty;
    public required string ImageName { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        return Equals(obj as Image);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt);
    }

    public bool Equals(Image? other)
    {
        if (other is null)
            return false;

        //Reference equality short-circuit (optional but fast).
        if (ReferenceEquals(this, other))
            return true;

        //Type check.
        if (other.GetType() != GetType())
            return false;

        return other.Id == Id
            && other.ArticleId == ArticleId
            && other.BikeModelId == BikeModelId
            && other.Url == Url
            && other.ImageName == ImageName
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(Image? left, Image? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Image? left, Image? right)
    {
        return !(left == right);
    }
}
