namespace BikeShopManager.Domain.Entities.Stock;

public class BikeUnit : StockEntityBase, IEquatable<BikeUnit>
{
    public required int BikeModelId { get; set; }
    public required string SerialNumber { get; set; } = string.Empty;
    public required int LocationId { get; set; }
    public string Status { get; set; } = "InStock";

    public override bool Equals(object? obj)
    {
        return Equals(obj as BikeUnit);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Id,
            BikeModelId,
            SerialNumber,
            LocationId,
            Status,
            CreatedAt,
            UpdatedAt
        );
    }

    public bool Equals(BikeUnit? other)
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
            && other.BikeModelId == BikeModelId
            && other.SerialNumber == SerialNumber
            && other.LocationId == LocationId
            && other.Status == Status
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(BikeUnit? left, BikeUnit? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(BikeUnit? left, BikeUnit? right)
    {
        return !(left == right);
    }
}

public enum EBikeUnitStatus
{
    InStock,
    Reserved,
    Sold,
}
