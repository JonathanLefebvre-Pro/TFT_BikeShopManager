using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.Domain.Entities.Stock;

public class BikeModel : StockEntityBase, IActivable, IEquatable<BikeModel>
{
    public required string Name { get; set; } = string.Empty;
    public required int BrandId { get; set; }
    public required string Model { get; set; } = string.Empty;
    public string? Description { get; set; }
    public required int CategoryId { get; set; }
    public required decimal PurchasePriceExclVat { get; set; }
    public required decimal SalePriceInclVat { get; set; }
    public required int VatRateId { get; set; }
    public string? EAN { get; set; }
    public bool IsActive { get; set; } = true;

    public override bool Equals(object? obj)
    {
        return Equals(obj as BikeModel);
    }

    public override int GetHashCode()
    {
        HashCode hashCode = new HashCode();
        hashCode.Add(Id);
        hashCode.Add(Name);
        hashCode.Add(BrandId);
        hashCode.Add(Model);
        hashCode.Add(Description);
        hashCode.Add(CategoryId);
        hashCode.Add(PurchasePriceExclVat);
        hashCode.Add(SalePriceInclVat);
        hashCode.Add(VatRateId);
        hashCode.Add(EAN);
        hashCode.Add(IsActive);
        hashCode.Add(CreatedAt);
        hashCode.Add(UpdatedAt);

        return HashCode.Combine(hashCode);
    }

    public bool Equals(BikeModel? other)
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
            && other.BrandId == BrandId
            && other.Model == Model
            && other.Description == Description
            && other.CategoryId == CategoryId
            && other.PurchasePriceExclVat == PurchasePriceExclVat
            && other.SalePriceInclVat == SalePriceInclVat
            && other.VatRateId == VatRateId
            && other.EAN == EAN
            && other.IsActive == IsActive
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(BikeModel? left, BikeModel? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(BikeModel? left, BikeModel? right)
    {
        return !(left == right);
    }
}
