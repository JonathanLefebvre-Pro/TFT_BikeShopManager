using System;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_VatRateStockEntity_Test
{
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
