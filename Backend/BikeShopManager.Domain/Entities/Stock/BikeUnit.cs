namespace BikeShopManager.Domain.Entities.Stock;

public class BikeUnit : StockEntityBase, IEquatable<BikeUnit>
{
    private BikeUnit(int id, int bikeModelId, string serialNumber, int locationId, string status)
        : base(id)
    {
        BikeModelId = bikeModelId;
        SerialNumber = serialNumber;
        LocationId = locationId;
        Status = status;
    }

    public int BikeModelId { get; private set; }
    public string SerialNumber { get; private set; }
    public int LocationId { get; private set; }
    public string Status { get; private set; } = "InStock";

    public static BikeUnit Create(
        int id,
        int bikeModelId,
        string serialNumber,
        int locationId,
        string status
    )
    {
        BikeUnit bikeUnit = new BikeUnit(id, bikeModelId, serialNumber, locationId, status);

        return bikeUnit;
    }

    public void Update(int bikeModelId, string serialNumber, int locationId, string status)
    {
        BikeModelId = bikeModelId;
        SerialNumber = serialNumber;
        LocationId = locationId;
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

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
