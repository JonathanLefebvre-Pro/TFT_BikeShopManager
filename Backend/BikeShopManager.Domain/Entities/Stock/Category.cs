namespace BikeShopManager.Domain.Entities.Stock;

public class Category : StockEntityBase, IEquatable<Category>
{
    public required string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public required string Domain { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        return Equals(obj as Category);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Id,
            Name,
            Description,
            ParentCategoryId,
            Domain,
            CreatedAt,
            UpdatedAt
        );
    }

    public bool Equals(Category? other)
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
            && other.Name == Name
            && other.Description == Description
            && other.ParentCategoryId == ParentCategoryId
            && other.Domain == Domain
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(Category? left, Category? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Category? left, Category? right)
    {
        return !(left == right);
    }
}

public enum ECategoryDomain
{
    Article,
    Bike,
}
