namespace BikeShopManager.Domain.Entities.Stock;

public class VatRate : StockEntityBase, IEquatable<VatRate>
{
    private VatRate(int id, string label, decimal rate)
        : base(id)
    {
        Label = label;
        Rate = rate;
    }

    public string Label { get; private set; }
    public decimal Rate { get; private set; }

    public static VatRate Create(int id, string label, decimal rate)
    {
        VatRate vatRate = new VatRate(id, label, rate);

        return vatRate;
    }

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
