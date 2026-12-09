using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.Mappers.Stock;
using BikeShopManager.WebApi.Mappers.Stock.Abstraction;

namespace BikeShopManager.WebApi.Test;

// Add / Update mappers : DTO -> entity
public class StockEntityMapperTest
{
    [Theory]
    [MemberData(
        nameof(StockEntityMapperTestData.Cases),
        MemberType = typeof(StockEntityMapperTestData)
    )]
    public void ToEntity_ShouldCopyEveryDtoProperty(string label, MappingCase mappingCase)
    {
        _ = label;
        var (dto, entity) = mappingCase.Map();

        MappingAssert.DtoCopiedToEntity(dto, entity, allowDefault: mappingCase.AllowDefault);
    }

    [Theory]
    [MemberData(
        nameof(StockEntityMapperTestData.Cases),
        MemberType = typeof(StockEntityMapperTestData)
    )]
    public void ToEntity_ShouldNotSetTheId(string label, MappingCase mappingCase)
    {
        _ = label;
        var (_, entity) = mappingCase.Map();

        // The id comes from the route (update) or from the database (add), never from the body
        Assert.Equal(0, entity.Id);
    }

    [Theory]
    [MemberData(
        nameof(StockEntityMapperTestData.OptionalNullCases),
        MemberType = typeof(StockEntityMapperTestData)
    )]
    public void ToEntity_OptionalFieldsNull_ShouldStayNull(string label, MappingCase mappingCase)
    {
        _ = label;
        var (dto, entity) = mappingCase.Map();

        MappingAssert.DtoCopiedToEntity(dto, entity, allowDefault: mappingCase.AllowDefault);
    }

    [Fact]
    public void ToEntities_ShouldKeepCountAndOrder()
    {
        var dtos = new[]
        {
            StockBrandAddDtoFactory.Valid(d => d.Name = "Shimano"),
            StockBrandAddDtoFactory.Valid(d => d.Name = "Sram"),
            StockBrandAddDtoFactory.Valid(d => d.Name = "Campagnolo"),
        };

        var entities = new StockBrandAddDtoMapper().ToEntities(dtos);

        Assert.Equal(["Shimano", "Sram", "Campagnolo"], entities.Select(entity => entity.Name));
    }
}

/// <summary>One mapping to test : runs the mapper and returns the DTO and the entity it produced.</summary>
public sealed class MappingCase(
    Func<(object Dto, EntityBase Entity)> map,
    string[]? allowDefault = null
)
{
    public string[] AllowDefault { get; } = allowDefault ?? [];

    public (object Dto, EntityBase Entity) Map() => map();

    public static MappingCase For<TEntity, TDto>(
        StockEntityMapperBase<TEntity, TDto> mapper,
        TDto dto,
        params string[] allowDefault
    )
        where TEntity : EntityBase
        where TDto : IDto<TEntity> => new(() => (dto!, mapper.ToEntity(dto)), allowDefault);
}

public static class StockEntityMapperTestData
{
    public static TheoryData<string, MappingCase> Cases =>
        new()
        {
            {
                "Article - ajout",
                MappingCase.For(new StockArticleAddDtoMapper(), StockArticleAddDtoFactory.Valid())
            },
            {
                "Article - modification",
                MappingCase.For(
                    new StockArticleUpdateDtoMapper(),
                    StockArticleUpdateDtoFactory.Valid()
                )
            },
            {
                "Modèle de vélo - ajout",
                MappingCase.For(
                    new StockBikeModelAddDtoMapper(),
                    StockBikeModelAddDtoFactory.Valid()
                )
            },
            {
                "Modèle de vélo - modification",
                MappingCase.For(
                    new StockBikeModelUpdateDtoMapper(),
                    StockBikeModelUpdateDtoFactory.Valid()
                )
            },
            {
                "Exemplaire de vélo - ajout",
                MappingCase.For(new StockBikeUnitAddDtoMapper(), StockBikeUnitAddDtoFactory.Valid())
            },
            {
                "Exemplaire de vélo - modification",
                MappingCase.For(
                    new StockBikeUnityUpdateDtoMapper(),
                    StockBikeUnitUpdateDtoFactory.Valid()
                )
            },
            {
                "Marque - ajout",
                MappingCase.For(new StockBrandAddDtoMapper(), StockBrandAddDtoFactory.Valid())
            },
            {
                "Marque - modification",
                MappingCase.For(new StockBrandUpdateDtoMapper(), StockBrandUpdateDtoFactory.Valid())
            },
            {
                "Catégorie - ajout",
                MappingCase.For(new StockCategoryAddDtoMapper(), StockCategoryAddDtoFactory.Valid())
            },
            {
                "Catégorie - modification",
                MappingCase.For(
                    new StockCategoryUpdateDtoMapper(),
                    StockCategoryUpdateDtoFactory.Valid()
                )
            },
            // An image has exactly one owner : each owner is tested in its own case
            {
                "Image d'article - ajout",
                MappingCase.For(
                    new StockImageAddDtoMapper(),
                    StockImageAddDtoFactory.Valid(),
                    "BikeModelId"
                )
            },
            {
                "Image de modèle - ajout",
                MappingCase.For(
                    new StockImageAddDtoMapper(),
                    StockImageAddDtoFactory.Valid(d =>
                    {
                        d.ArticleId = null;
                        d.BikeModelId = 2;
                    }),
                    "ArticleId"
                )
            },
            {
                "Image d'article - modification",
                MappingCase.For(
                    new StockImageUpdateDtoMapper(),
                    StockImageUpdateDtoFactory.Valid(),
                    "BikeModelId"
                )
            },
            {
                "Image de modèle - modification",
                MappingCase.For(
                    new StockImageUpdateDtoMapper(),
                    StockImageUpdateDtoFactory.Valid(d =>
                    {
                        d.ArticleId = null;
                        d.BikeModelId = 2;
                    }),
                    "ArticleId"
                )
            },
            {
                "Emplacement - ajout",
                MappingCase.For(new StockLocationAddDtoMapper(), StockLocationAddDtoFactory.Valid())
            },
            {
                "Emplacement - modification",
                MappingCase.For(
                    new StockLocationUpdateDtoMapper(),
                    StockLocationUpdateDtoFactory.Valid()
                )
            },
            {
                "Taux de TVA - ajout",
                MappingCase.For(new StockVatRateAddDtoMapper(), StockVatRateAddDtoFactory.Valid())
            },
            {
                "Taux de TVA - modification",
                MappingCase.For(
                    new StockVatRateUpdateDtoMapper(),
                    StockVatRateUpdateDtoFactory.Valid()
                )
            },
        };

    public static TheoryData<string, MappingCase> OptionalNullCases =>
        new()
        {
            {
                "Article sans description, maximum ni EAN",
                MappingCase.For(
                    new StockArticleAddDtoMapper(),
                    StockArticleAddDtoFactory.Valid(d =>
                    {
                        d.Description = null;
                        d.MaxQuantity = null;
                        d.EAN = null;
                    }),
                    "Description",
                    "MaxQuantity",
                    "EAN"
                )
            },
            {
                "Modèle de vélo sans description ni EAN",
                MappingCase.For(
                    new StockBikeModelUpdateDtoMapper(),
                    StockBikeModelUpdateDtoFactory.Valid(d =>
                    {
                        d.Description = null;
                        d.EAN = null;
                    }),
                    "Description",
                    "EAN"
                )
            },
            {
                "Catégorie racine sans description",
                MappingCase.For(
                    new StockCategoryAddDtoMapper(),
                    StockCategoryAddDtoFactory.Valid(d =>
                    {
                        d.Description = null;
                        d.ParentCategoryId = null;
                    }),
                    "Description",
                    "ParentCategoryId"
                )
            },
        };
}
