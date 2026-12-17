using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.Domain.Test.Entities.Stock;

public class EqualityCheck_ImageStockEntity_Test
{
    /// <summary>
    /// Checks that two Image instances with the same values are equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_ImageStockEntity_ReturnTrue()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Image Image1 = new Image()
        {
            Id = 1,
            ArticleId = 1,
            BikeModelId = 1,
            Url = "http://example.com/image1.jpg",
            ImageName = "Image1",
            CreatedAt = now,
            UpdatedAt = now,
        };
        Image Image2 = new Image()
        {
            Id = 1,
            ArticleId = 1,
            BikeModelId = 1,
            Url = "http://example.com/image1.jpg",
            ImageName = "Image1",
            CreatedAt = now,
            UpdatedAt = now,
        };

        //Act
        bool areEqual = Image1.Equals(Image2);

        //Assert
        Assert.True(areEqual);
    }

    /// <summary>
    /// Checks that two Image instances with different values are not equal.
    /// </summary>
    [Fact]
    public void EqualityCheck_ImageStockEntity_ReturnFalse()
    {
        DateTime now = DateTime.UtcNow;
        //Arrange
        Image Image1 = new Image()
        {
            Id = 1,
            ArticleId = 1,
            BikeModelId = 1,
            Url = "http://example.com/image1.jpg",
            ImageName = "Image1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(5)).UtcDateTime,
        };
        Image Image2 = new Image()
        {
            Id = 2,
            ArticleId = 2,
            BikeModelId = 2,
            Url = "http://example.com/image2.jpg",
            ImageName = "Image2",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = new DateTimeOffset(DateTime.UtcNow.AddMinutes(10)).UtcDateTime,
        };

        //Act
        bool areEqual = Image1.Equals(Image2);

        //Assert
        Assert.False(areEqual);
    }
}
