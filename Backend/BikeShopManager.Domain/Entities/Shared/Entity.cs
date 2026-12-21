namespace BikeShopManager.Domain.Entities.Shared;

public abstract class Entity : IEquatable<Entity>
{
    protected Entity(int id)
    {
        Id = id;
    }

    public int Id { get; private init; }

    public bool Equals(Entity? other)
    {
        return other is not null && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is Entity entity && Equals(entity);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
