using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities.Stock;

public class BikeModel : StockEntityBase, IActivable, IEquatable<BikeModel>
{
    private BikeModel(
        int id,
        string name,
        int brandId,
        string model,
        string? description,
        int categoryId,
        decimal purchasedPriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        string? ean
    )
        : base(id)
    {
        Name = name;
        BrandId = brandId;
        Model = model;
        Description = description;
        CategoryId = categoryId;
        PurchasePriceExclVat = purchasedPriceExclVat;
        SalePriceInclVat = salePriceInclVat;
        VatRateId = vatRateId;
        EAN = ean;
    }

    public string Name { get; private set; }
    public int BrandId { get; private set; }
    public string Model { get; private set; }
    public string? Description { get; private set; }
    public int CategoryId { get; private set; }
    public decimal PurchasePriceExclVat { get; private set; }
    public decimal SalePriceInclVat { get; private set; }
    public int VatRateId { get; private set; }
    public string? EAN { get; private set; }
    public bool IsActive { get; private set; }

    public static BikeModel Create(
        int id,
        string name,
        int brandId,
        string model,
        string? description,
        int categoryId,
        decimal purchasedPriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        string? ean
    )
    {
        BikeModel bikeModel = new BikeModel(
            id,
            name,
            brandId,
            model,
            description,
            categoryId,
            purchasedPriceExclVat,
            salePriceInclVat,
            vatRateId,
            ean
        );

        return bikeModel;
    }

    public void Update(string name,
        int brandId,
        string model,
        string? description,
        int categoryId,
        decimal purchasedPriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        string? ean)
    {
        Name = name;
        BrandId = brandId;
        Model = model;
        Description = description;
        CategoryId = categoryId;
        PurchasePriceExclVat = purchasedPriceExclVat;
        SalePriceInclVat = salePriceInclVat;
        VatRateId = vatRateId;
        EAN = ean;
        UpdatedAt = DateTime.UtcNow;
    }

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
