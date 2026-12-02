using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_BrandStockEntity_Test
{
    //[MethodName]_[Scenario]_[ExpectedBehavior]
    [Fact]
    public void EqualityCheck_BrandStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Brand brand1 = new Brand()
        {
            Id = 1,
            Name = "Brand1",
            CreatedAt = now,
            UpdatedAt = now,
        };
        Brand brand2 = new Brand()
        {
            Id = 1,
            Name = "Brand1",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = brand1.Equals(brand2);

        //Assert
        Assert.True(areEqual);
    }

    [Fact]
    public void EqualityCheck_BrandStockEntity_ReturnFalse()
    {
        //Arrange
        Brand brand1 = new Brand()
        {
            Id = 1,
            Name = "Brand1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(5)).UtcDateTime,
        };
        Brand brand2 = new Brand()
        {
            Id = 2,
            Name = "Brand2",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(10)).UtcDateTime,
        };

        //Act
        bool areEqual = brand1.Equals(brand2);

        //Assert
        Assert.False(areEqual);
    }
}
