namespace BikeShopManager.Domain.Entities.Stock;

public class Location : StockEntityBase, IEquatable<Location>
{
    public required string Name { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        return Equals(obj as Location);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, CreatedAt, UpdatedAt);
    }

    public bool Equals(Location? other)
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

    public static bool operator ==(Location? left, Location? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Location? left, Location? right)
    {
        return !(left == right);
    }
}
