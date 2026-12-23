using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities.Stock;

public class Article : StockEntityBase, IActivable, IEquatable<Article>
{
    private Article(
        int id,
        string name,
        int brandId,
        string? description,
        int categoryId,
        decimal purchasePriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        int availableQuantity,
        int minQuantity,
        int? maxQuantity,
        string? ean
    )
        : base(id)
    {
        Name = name;
        BrandId = brandId;
        Description = description;
        CategoryId = categoryId;
        PurchasePriceExclVat = purchasePriceExclVat;
        SalePriceInclVat = salePriceInclVat;
        VatRateId = vatRateId;
        AvailableQuantity = availableQuantity;
        MinQuantity = minQuantity;
        MaxQuantity = maxQuantity;
        EAN = ean;
    }

    public string Name { get; private set; }
    public int BrandId { get; private set; }
    public string? Description { get; private set; }
    public int CategoryId { get; private set; }
    public decimal PurchasePriceExclVat { get; private set; }
    public decimal SalePriceInclVat { get; private set; }
    public int VatRateId { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int MinQuantity { get; private set; }
    public int? MaxQuantity { get; private set; }
    public string? EAN { get; private set; }
    public bool IsActive { get; private set; }

    public static Article Create(
        int id,
        string name,
        int brandId,
        string? description,
        int categoryId,
        decimal purchasePriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        int availableQuantity,
        int minQuantity,
        int? maxQuantity,
        string? ean
    )
    {
        Article article = new Article(
            id,
            name,
            brandId,
            description,
            categoryId,
            purchasePriceExclVat,
            salePriceInclVat,
            vatRateId,
            availableQuantity,
            minQuantity,
            maxQuantity,
            ean
        );

        return article;
    }

    public void Update(
        string name,
        int brandId,
        string? description,
        int categoryId,
        decimal purchasePriceExclVat,
        decimal salePriceInclVat,
        int vatRateId,
        int availableQuantity,
        int minQuantity,
        int? maxQuantity,
        string? ean
    )
    {
        Name = name;
        BrandId = brandId;
        Description = description;
        CategoryId = categoryId;
        PurchasePriceExclVat = purchasePriceExclVat;
        SalePriceInclVat = salePriceInclVat;
        VatRateId = vatRateId;
        AvailableQuantity = availableQuantity;
        MinQuantity = minQuantity;
        MaxQuantity = maxQuantity;
        EAN = ean;
        UpdatedAt = DateTime.UtcNow;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Article);
    }

    public override int GetHashCode()
    {
        HashCode hashCode = new HashCode();
        hashCode.Add(Id);
        hashCode.Add(Name);
        hashCode.Add(BrandId);
        hashCode.Add(Description);
        hashCode.Add(CategoryId);
        hashCode.Add(PurchasePriceExclVat);
        hashCode.Add(SalePriceInclVat);
        hashCode.Add(VatRateId);
        hashCode.Add(AvailableQuantity);
        hashCode.Add(MinQuantity);
        hashCode.Add(MaxQuantity);
        hashCode.Add(EAN);
        hashCode.Add(IsActive);
        hashCode.Add(CreatedAt);
        hashCode.Add(UpdatedAt);

        return HashCode.Combine(hashCode);
    }

    public bool Equals(Article? other)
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
            && other.Description == Description
            && other.CategoryId == CategoryId
            && other.PurchasePriceExclVat == PurchasePriceExclVat
            && other.SalePriceInclVat == SalePriceInclVat
            && other.VatRateId == VatRateId
            && other.AvailableQuantity == AvailableQuantity
            && other.MinQuantity == MinQuantity
            && other.MaxQuantity == MaxQuantity
            && other.EAN == EAN
            && other.IsActive == IsActive
            && other.CreatedAt == CreatedAt
            && other.UpdatedAt == UpdatedAt;
    }

    public static bool operator ==(Article? left, Article? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Article? left, Article? right)
    {
        return !(left == right);
    }
}
