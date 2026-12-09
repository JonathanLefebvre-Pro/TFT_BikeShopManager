using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_LocationStockEntity_Test
{
    [Fact]
    public void EqualityCheck_LocationStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Location location1 = new Location()
        {
            Id = 1,
            Name = "Location1",
            CreatedAt = now,
            UpdatedAt = now,
        };
        Location location2 = new Location()
        {
            Id = 1,
            Name = "Location1",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = location1.Equals(location2);

        //Assert
        Assert.True(areEqual);
    }

    [Fact]
    public void EqualityCheck_LocationStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Location location1 = new Location()
        {
            Id = 1,
            Name = "Location1",
            CreatedAt = now,
            UpdatedAt = now,
        };
        Location location2 = new Location()
        {
            Id = 2,
            Name = "Location2",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = location1.Equals(location2);

        //Assert
        Assert.False(areEqual);
    }
}
