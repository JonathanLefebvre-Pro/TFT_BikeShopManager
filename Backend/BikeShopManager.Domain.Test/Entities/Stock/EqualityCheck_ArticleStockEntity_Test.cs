using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_ArticleStockEntity_Test
{
    /// <summary>
    /// Checks that two Article instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_ArticleStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Article article1 = new Article()
        {
            Id = 1,
            Name = "Article1",
            BrandId = 1,
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            AvailableQuantity = 5,
            MinQuantity = 1,
            MaxQuantity = 10,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
        Article article2 = new Article()
        {
            Id = 1,
            Name = "Article1",
            BrandId = 1,
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            AvailableQuantity = 5,
            MinQuantity = 1,
            MaxQuantity = 10,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = article1.Equals(article2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two Article instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_ArticleStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Article article1 = new Article()
        {
            Id = 1,
            Name = "Article1",
            BrandId = 1,
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            AvailableQuantity = 5,
            MinQuantity = 1,
            MaxQuantity = 10,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
        Article article2 = new Article()
        {
            Id = 2,
            Name = "Article2",
            BrandId = 2,
            CategoryId = 2,
            PurchasePriceExclVat = 150.00m,
            SalePriceInclVat = 180.00m,
            VatRateId = 1,
            AvailableQuantity = 5,
            MinQuantity = 1,
            MaxQuantity = 10,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = article1.Equals(article2);

        //Assert
        Assert.False(areEqual);
    }
}
