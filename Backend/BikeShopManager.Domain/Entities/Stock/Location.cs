namespace BikeShopManager.Domain.Entities.Stock;

public class Location : StockEntityBase, IEquatable<Location>
{
    private Location(int id, string name)
        : base(id)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public static Location Create(int id, string name)
    {
        Location location = new Location(id, name);

        return location;
    }

    public void Update(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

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
