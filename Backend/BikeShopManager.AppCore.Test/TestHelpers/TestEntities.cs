using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// Valid stock entities for the fakes and the validators under test.
/// Foreign keys default to 1 : the "existing" row of each fake repository.
/// </summary>
internal static class TestEntities
{
    /// <summary>
    /// Returns a valid article with the given id and references.
    /// </summary>
    public static Article Article(int id, int brandId = 1, int categoryId = 1, int vatRateId = 1) =>
        new()
        {
            Id = id,
            Name = "Chambre à air",
            BrandId = brandId,
            CategoryId = categoryId,
            PurchasePriceExclVat = 4.50m,
            SalePriceInclVat = 9.90m,
            VatRateId = vatRateId,
            AvailableQuantity = 10,
            MinQuantity = 2,
        };

    /// <summary>
    /// Returns a valid bike model with the given id and references.
    /// </summary>
    public static BikeModel BikeModel(int id, int brandId = 1, int categoryId = 1, int vatRateId = 1) =>
        new()
        {
            Id = id,
            Name = "Rockrider",
            BrandId = brandId,
            Model = "XC 500",
            CategoryId = categoryId,
            PurchasePriceExclVat = 650m,
            SalePriceInclVat = 1199.99m,
            VatRateId = vatRateId,
        };

    /// <summary>
    /// Returns a valid brand with the given id.
    /// </summary>
    public static Brand Brand(int id) => new() { Id = id, Name = "Shimano" };

    /// <summary>
    /// Returns a valid category with the given id and domain (Bike by default).
    /// </summary>
    public static Category Category(int id, string domain = "Bike") =>
        new() { Id = id, Name = "VTT", Domain = domain };

    /// <summary>
    /// Returns a valid 21 % VAT rate with the given id.
    /// </summary>
    public static VatRate VatRate(int id) => new() { Id = id, Label = "Taux normal", Rate = 21m };
}
