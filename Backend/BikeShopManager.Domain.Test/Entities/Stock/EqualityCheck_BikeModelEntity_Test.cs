using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_BikeModelEntity_Test
{
    /// <summary>
    /// Checks that two BikeModel instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_BikeModelStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        BikeModel BikeModel1 = new BikeModel()
        {
            Id = 1,
            Name = "BikeModel1",
            BrandId = 1,
            Model = "Model1",
            Description = "Description1",
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
        BikeModel BikeModel2 = new BikeModel()
        {
            Id = 1,
            Name = "BikeModel1",
            BrandId = 1,
            Model = "Model1",
            Description = "Description1",
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = BikeModel1.Equals(BikeModel2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two BikeModel instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_BikeModelStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        BikeModel BikeModel1 = new BikeModel()
        {
            Id = 1,
            Name = "BikeModel1",
            BrandId = 1,
            Model = "Model1",
            Description = "Description1",
            CategoryId = 1,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
        BikeModel BikeModel2 = new BikeModel()
        {
            Id = 2,
            Name = "BikeModel2",
            BrandId = 2,
            Model = "Model2",
            Description = "Description2",
            CategoryId = 2,
            PurchasePriceExclVat = 100.00m,
            SalePriceInclVat = 120.00m,
            VatRateId = 1,
            EAN = "1234567890123",
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = BikeModel1.Equals(BikeModel2);

        //Assert
        Assert.False(areEqual);
    }
}
