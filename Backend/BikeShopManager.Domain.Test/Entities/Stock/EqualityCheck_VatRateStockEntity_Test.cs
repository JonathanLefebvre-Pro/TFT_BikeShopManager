using System;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_VatRateStockEntity_Test
{
    /// <summary>
    /// Checks that two VatRate instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_VatRateStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        VatRate VatRate1 = new VatRate()
        {
            Id = 1,
            Label = "VatRate1",
            Rate = 20.0m,
            CreatedAt = now,
            UpdatedAt = now,
        };
        VatRate VatRate2 = new VatRate()
        {
            Id = 1,
            Label = "VatRate1",
            Rate = 20.0m,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = VatRate1.Equals(VatRate2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two VatRate instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_VatRateStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        VatRate VatRate1 = new VatRate()
        {
            Id = 1,
            Label = "VatRate1",
            Rate = 20.0m,
            CreatedAt = now,
            UpdatedAt = now,
        };
        VatRate VatRate2 = new VatRate()
        {
            Id = 2,
            Label = "VatRate2",
            Rate = 22.0m,
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = VatRate1.Equals(VatRate2);

        //Assert
        Assert.False(areEqual);
    }
}
