using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Mappers.Stock;

namespace BikeShopManager.WebApi.Test;

// Response mappers : entity -> DTO
public class StockResponseDtoMapperTest
{
    private static readonly DateTime CreatedAt = new(2026, 1, 15, 9, 30, 0, DateTimeKind.Utc);
    private static readonly DateTime UpdatedAt = new(2026, 3, 2, 17, 45, 0, DateTimeKind.Utc);

    /// <summary>
    /// Checks that the Article response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void Article_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new Article
        {
            Id = 7,
            Name = "Chambre à air 700x25",
            BrandId = 2,
            Description = "Valve Presta 60 mm",
            CategoryId = 3,
            PurchasePriceExclVat = 4.50m,
            SalePriceInclVat = 9.90m,
            VatRateId = 4,
            AvailableQuantity = 20,
            MinQuantity = 5,
            MaxQuantity = 50,
            EAN = "4006381333931",
            IsActive = true,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockArticleResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the BikeModel response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void BikeModel_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new BikeModel
        {
            Id = 7,
            Name = "Rockrider",
            BrandId = 2,
            Model = "XC 500",
            Description = "VTT cross-country",
            CategoryId = 3,
            PurchasePriceExclVat = 650m,
            SalePriceInclVat = 1199.99m,
            VatRateId = 4,
            EAN = "4006381333931",
            IsActive = true,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(
            entity,
            new StockBikeModelResponseDtoMapper().ToDto(entity)
        );
    }

    /// <summary>
    /// Checks that the BikeUnit response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void BikeUnit_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new BikeUnit
        {
            Id = 7,
            BikeModelId = 2,
            SerialNumber = "WTU123456789X",
            LocationId = 3,
            Status = "Reserved",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockBikeUnitResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the Brand response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void Brand_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new Brand
        {
            Id = 7,
            Name = "Shimano",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockBrandResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the Category response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void Category_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new Category
        {
            Id = 7,
            Name = "VTT",
            Description = "Vélos tout terrain",
            ParentCategoryId = 1,
            Domain = "Bike",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockCategoryResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the Image response mapper copies every property, for an image owned by an article and for
    /// one owned by a bike model.
    /// </summary>
    [Theory]
    [InlineData(2, null)]
    [InlineData(null, 3)]
    public void Image_ToDto_ShouldCopyEveryProperty(int? articleId, int? bikeModelId)
    {
        var entity = new Image
        {
            Id = 7,
            ArticleId = articleId,
            BikeModelId = bikeModelId,
            Url = "https://www.example.com/images/chambre-a-air.jpg",
            ImageName = "Chambre à air",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(
            entity,
            new StockImageResponseDtoMapper().ToDto(entity),
            allowDefault: ["ArticleId", "BikeModelId"]
        );
    }

    /// <summary>
    /// Checks that the Location response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void Location_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new Location
        {
            Id = 7,
            Name = "Atelier",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockLocationResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the VatRate response mapper copies every property of the entity into the DTO.
    /// </summary>
    [Fact]
    public void VatRate_ToDto_ShouldCopyEveryProperty()
    {
        var entity = new VatRate
        {
            Id = 7,
            Label = "Taux normal",
            Rate = 21m,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };

        MappingAssert.EntityCopiedToDto(entity, new StockVatRateResponseDtoMapper().ToDto(entity));
    }

    /// <summary>
    /// Checks that the optional fields of an article (Description, MaxQuantity, EAN) stay null in the DTO.
    /// </summary>
    [Fact]
    public void Article_ToDto_OptionalFieldsNull_ShouldStayNull()
    {
        var entity = new Article
        {
            Id = 7,
            Name = "Rustine",
            Description = null,
            BrandId = 2,
            CategoryId = 3,
            PurchasePriceExclVat = 0.20m,
            SalePriceInclVat = 0.50m,
            AvailableQuantity = 100,
            MinQuantity = 10,
            VatRateId = 4,
        };

        var dto = new StockArticleResponseDtoMapper().ToDto(entity);

        Assert.Null(dto.Description);
        Assert.Null(dto.MaxQuantity);
        Assert.Null(dto.EAN);
    }

    /// <summary>
    /// Checks that mapping a list of entities keeps the number of items and their order.
    /// </summary>
    [Fact]
    public void ToDtos_ShouldKeepCountAndOrder()
    {
        var entities = new[]
        {
            new Brand { Id = 3, Name = "Shimano" },
            new Brand { Id = 1, Name = "Sram" },
            new Brand { Id = 2, Name = "Campagnolo" },
        };

        var dtos = new StockBrandResponseDtoMapper().ToDtos(entities);

        Assert.Equal([3, 1, 2], dtos.Select(dto => dto.Id));
    }

    /// <summary>
    /// Checks that mapping an empty list returns an empty list.
    /// </summary>
    [Fact]
    public void ToDtos_Empty_ShouldReturnEmptyList()
    {
        Assert.Empty(new StockBrandResponseDtoMapper().ToDtos([]));
    }
}
