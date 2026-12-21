namespace BikeShopManager.Domain.Entities.Stock;

public class Category : StockEntityBase, IEquatable<Category>
{
    private Category(int id, string name, string? description, int? parentCategoryId, string domain)
        : base(id)
    {
        Name = name;
        Description = description;
        ParentCategoryId = parentCategoryId;
        Domain = domain;
    }

    public string Name { get; private set; }
    public string? Description { get; private set; }
    public int? ParentCategoryId { get; private set; }
    public string Domain { get; private set; }

    public static Category Create(
        int id,
        string name,
        string? description,
        int? parentCategoryId,
        string domain
    )
    {
        Category category = new Category(id, name, description, parentCategoryId, domain);

        return category;
    }

    public void Update(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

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
