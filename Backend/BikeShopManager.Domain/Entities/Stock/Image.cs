namespace BikeShopManager.Domain.Entities.Stock;

public class Image : StockEntityBase, IEquatable<Image>
{
    private Image(int id, int? articleId, int? bikeModelId, string url, string imageName)
        : base(id)
    {
        ArticleId = articleId;
        BikeModelId = bikeModelId;
        Url = url;
        ImageName = imageName;
    }

    public int? ArticleId { get; private set; }
    public int? BikeModelId { get; private set; }
    public string Url { get; private set; }
    public string ImageName { get; private set; }

    public static Image Create(
        int id,
        int? articleId,
        int? bikeModelId,
        string url,
        string imageName
    )
    {
        Image image = new Image(id, articleId, bikeModelId, url, imageName);

        return image;
    }

    public void Update(int? articleId, int? bikeModelId, string url, string imageName)
    {
        ArticleId = articleId;
        BikeModelId = bikeModelId;
        Url = url;
        ImageName = imageName;
        UpdatedAt = DateTime.UtcNow;
    }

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
