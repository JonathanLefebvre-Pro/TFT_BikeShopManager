using System;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_CategoryStockEntity_Test
{
    /// <summary>
    /// Checks that two Category instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_CategoryStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Category Category1 = new Category()
        {
            Id = 1,
            Name = "Category1",
            Description = "Description 1",
            ParentCategoryId = null,
            Domain = "Domain1",
            CreatedAt = now,
            UpdatedAt = now,
        };
        Category Category2 = new Category()
        {
            Id = 1,
            Name = "Category1",
            Description = "Description 1",
            ParentCategoryId = null,
            Domain = "Domain1",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = Category1.Equals(Category2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two Category instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_CategoryStockEntity_ReturnFalse()
    {
        //Arrange
        Category Category1 = new Category()
        {
            Id = 1,
            Name = "Category1",
            Description = "Description 1",
            ParentCategoryId = null,
            Domain = "Domain1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(5)).UtcDateTime,
        };
        Category Category2 = new Category()
        {
            Id = 2,
            Name = "Category2",
            Description = "Description 2",
            ParentCategoryId = null,
            Domain = "Domain2",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(10)).UtcDateTime,
        };

        //Act
        bool areEqual = Category1.Equals(Category2);

        //Assert
        Assert.False(areEqual);
    }
}
