using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_BikeUnitEntity_Test
{
    /// <summary>
    /// Checks that two BikeUnit instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_BikeUnitStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        BikeUnit BikeUnit1 = new BikeUnit()
        {
            Id = 1,
            BikeModelId = 1,
            SerialNumber = "SN123456",
            LocationId = 1,
            Status = "InStock",
            CreatedAt = now,
            UpdatedAt = now,
        };
        BikeUnit BikeUnit2 = new BikeUnit()
        {
            Id = 1,
            BikeModelId = 1,
            SerialNumber = "SN123456",
            LocationId = 1,
            Status = "InStock",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = BikeUnit1.Equals(BikeUnit2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two BikeUnit instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_BikeUnitStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        BikeUnit BikeUnit1 = new BikeUnit()
        {
            Id = 1,
            BikeModelId = 1,
            SerialNumber = "SN123456",
            LocationId = 1,
            Status = "InStock",
            CreatedAt = now,
            UpdatedAt = now,
        };
        BikeUnit BikeUnit2 = new BikeUnit()
        {
            Id = 2,
            BikeModelId = 2,
            SerialNumber = "SN123453",
            LocationId = 2,
            Status = "InStock",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = BikeUnit1.Equals(BikeUnit2);

        //Assert
        Assert.False(areEqual);
    }
}
