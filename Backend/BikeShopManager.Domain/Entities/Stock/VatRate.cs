namespace BikeShopManager.Domain.Entities.Stock;

public class VatRate : StockEntityBase, IEquatable<VatRate>
{
    public required string Label { get; set; } = string.Empty;
    public required decimal Rate { get; set; }

    public override bool Equals(object? obj)
    {
        return Equals(obj as VatRate);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Label, Rate, CreatedAt, UpdatedAt);
    }

    public bool Equals(VatRate? other)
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
            && other.Label == Label
            && other.Rate == Rate
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(VatRate? left, VatRate? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(VatRate? left, VatRate? right)
    {
        return !(left == right);
    }
}
