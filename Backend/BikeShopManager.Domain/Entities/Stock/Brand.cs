namespace BikeShopManager.Domain.Entities.Stock;

public class Brand : StockEntityBase, IEquatable<Brand>
{
    private Brand(int id, string name)
        : base(id)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public static Brand Create(int id, string name)
    {
        Brand brand = new Brand(id, name);

        return brand;
    }

    public void Update(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Brand);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, CreatedAt, UpdatedAt);
    }

    public bool Equals(Brand? other)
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
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(Brand? left, Brand? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Brand? left, Brand? right)
    {
        return !(left == right);
    }
}
