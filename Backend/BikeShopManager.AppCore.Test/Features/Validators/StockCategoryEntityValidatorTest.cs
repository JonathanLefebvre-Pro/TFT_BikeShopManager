using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockCategoryEntityValidatorTest
{
    private const string OwnParentMessage = "ParentCategoryId must be different from Category Id.";
    private const string ParentNotFoundMessage = "ParentCategory id does not exists.";
    private const string ParentOtherDomainMessage =
        "ParentCategory must belong to the same domain.";
    private const string CycleMessage =
        "ParentCategoryId would create a cycle in the category hierarchy.";
    private const string ChildrenDomainMessage =
        "Domain cannot be changed : some child categories belong to another domain.";
    private const string AttachedItemsMessage =
        "Domain cannot be changed : some Articles or BikeModels are attached to this category.";

    // Id = 0 => add, Id != 0 => update (UpdateStockCommandHandler sets the Id before validation)
    private static Category NewCategory(
        int id,
        string name,
        int? parentId = null,
        string domain = "Bike"
    ) =>
        new()
        {
            Id = id,
            Name = name,
            ParentCategoryId = parentId,
            Domain = domain,
        };

    // Existing hierarchy (Bike) : 1 Vélos > 2 VTT > 3 VTT électriques. Article : 10 Accessoires
    private static List<Category> ExistingCategories() =>
        [
            NewCategory(1, "Vélos"),
            NewCategory(2, "VTT", parentId: 1),
            NewCategory(3, "VTT électriques", parentId: 2),
            NewCategory(10, "Accessoires", domain: "Article"),
        ];

    private static Task<FluentValidation.Results.ValidationResult> ValidateAsync(
        Category category,
        IEnumerable<Category>? existing = null,
        IEnumerable<Article>? articles = null,
        IEnumerable<BikeModel>? bikeModels = null
    )
    {
        var validator = new StockCategoryEntityValidator(
            new FakeStockRepository<Category>(existing ?? ExistingCategories()),
            new FakeStockRepository<Article>(articles),
            new FakeStockRepository<BikeModel>(bikeModels)
        );
        return validator.ValidateAsync(category, CancellationToken.None);
    }

    // ---------- Add (Id = 0) ----------

    [Fact]
    public async Task Validate_AddRootCategory_ShouldPass()
    {
        var result = await ValidateAsync(NewCategory(0, "Route"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AddWithExistingParentSameDomain_ShouldPass()
    {
        var result = await ValidateAsync(NewCategory(0, "Gravel", parentId: 1));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AddWithParentDomainInOtherCase_ShouldPass()
    {
        // The domain comparison ignores case ("bike" == "Bike")
        var result = await ValidateAsync(NewCategory(0, "Gravel", parentId: 1, domain: "bike"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AddWithUnknownParent_ShouldFail()
    {
        var result = await ValidateAsync(NewCategory(0, "Gravel", parentId: 99));

        ValidationAssert.SingleError(result, ParentNotFoundMessage);
    }

    [Fact]
    public async Task Validate_AddWithParentInOtherDomain_ShouldFail()
    {
        // 10 Accessoires is an Article category
        var result = await ValidateAsync(NewCategory(0, "VTT enfants", parentId: 10));

        ValidationAssert.SingleError(result, ParentOtherDomainMessage);
    }

    // ---------- Update (Id != 0) : parent ----------

    [Fact]
    public async Task Validate_UpdateWithOwnIdAsParent_ShouldFail()
    {
        // SQL : CK_Categories_NotOwnParent
        var result = await ValidateAsync(NewCategory(2, "VTT", parentId: 2));

        ValidationAssert.SingleError(result, OwnParentMessage);
    }

    [Fact]
    public async Task Validate_UpdateMoveUnderOtherBranch_ShouldPass()
    {
        // 3 VTT électriques moves directly under 1 Vélos : no cycle
        var result = await ValidateAsync(NewCategory(3, "VTT électriques", parentId: 1));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateParentIsDirectChild_ShouldFail()
    {
        // 2 VTT under its own child 3 => 2 > 3 > 2
        var result = await ValidateAsync(NewCategory(2, "VTT", parentId: 3));

        ValidationAssert.SingleError(result, CycleMessage);
    }

    [Fact]
    public async Task Validate_UpdateParentIsDescendant_ShouldFail()
    {
        // 1 Vélos under its grand-child 3 => 1 > 3 > 2 > 1
        var result = await ValidateAsync(NewCategory(1, "Vélos", parentId: 3));

        ValidationAssert.SingleError(result, CycleMessage);
    }

    [Fact]
    public async Task Validate_UpdateWithParentInExistingLoop_ShouldFailWithoutInfiniteLoop()
    {
        // Corrupted data : 5 and 6 already point to each other
        List<Category> existing =
        [
            NewCategory(1, "Vélos"),
            NewCategory(5, "A", parentId: 6),
            NewCategory(6, "B", parentId: 5),
        ];

        var result = await ValidateAsync(NewCategory(1, "Vélos", parentId: 5), existing);

        ValidationAssert.SingleError(result, CycleMessage);
    }

    // ---------- Update (Id != 0) : domain of the children ----------

    [Fact]
    public async Task Validate_UpdateDomainWithChildrenInOldDomain_ShouldFail()
    {
        // 1 Vélos has a Bike child (2 VTT) : it cannot become an Article category
        var result = await ValidateAsync(NewCategory(1, "Vélos", domain: "Article"));

        ValidationAssert.SingleError(result, ChildrenDomainMessage);
    }

    [Fact]
    public async Task Validate_UpdateDomainWithoutChildren_ShouldPass()
    {
        // 3 VTT électriques has no child and no parent once detached
        var result = await ValidateAsync(NewCategory(3, "VTT électriques", domain: "Article"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateSameDomainInOtherCase_ShouldPass()
    {
        // Children are "Bike" : "BIKE" is the same domain (comparison ignores case)
        var result = await ValidateAsync(NewCategory(1, "Vélos", domain: "BIKE"));

        Assert.True(result.IsValid);
    }

    // ---------- Update (Id != 0) : attached Articles / BikeModels ----------

    [Fact]
    public async Task Validate_UpdateDomainWithBikeModelAttached_ShouldFail()
    {
        // A bike model is in 3 VTT électriques : the category cannot become an Article category
        var result = await ValidateAsync(
            NewCategory(3, "VTT électriques", domain: "Article"),
            bikeModels: [TestEntities.BikeModel(1, categoryId: 3)]
        );

        ValidationAssert.SingleError(result, AttachedItemsMessage);
    }

    [Fact]
    public async Task Validate_UpdateDomainWithArticleAttached_ShouldFail()
    {
        // Any attached item blocks the change, even one already in the wrong domain
        var result = await ValidateAsync(
            NewCategory(3, "VTT électriques", domain: "Article"),
            articles: [TestEntities.Article(1, categoryId: 3)]
        );

        ValidationAssert.SingleError(result, AttachedItemsMessage);
    }

    [Fact]
    public async Task Validate_UpdateDomainWithItemsInOtherCategories_ShouldPass()
    {
        var result = await ValidateAsync(
            NewCategory(3, "VTT électriques", domain: "Article"),
            articles: [TestEntities.Article(1, categoryId: 10)],
            bikeModels: [TestEntities.BikeModel(1, categoryId: 2)]
        );

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateWithoutDomainChangeWithItemsAttached_ShouldPass()
    {
        // Renaming a category that holds bike models stays possible
        var result = await ValidateAsync(
            NewCategory(3, "VTT à assistance", parentId: 2),
            bikeModels: [TestEntities.BikeModel(1, categoryId: 3)]
        );

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateSameDomainInOtherCaseWithItemsAttached_ShouldPass()
    {
        var result = await ValidateAsync(
            NewCategory(3, "VTT électriques", parentId: 2, domain: "bike"),
            bikeModels: [TestEntities.BikeModel(1, categoryId: 3)]
        );

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateDomainWithChildrenAndItems_ShouldReportBothErrors()
    {
        var result = await ValidateAsync(
            NewCategory(1, "Vélos", domain: "Article"),
            bikeModels: [TestEntities.BikeModel(1, categoryId: 1)]
        );

        Assert.False(result.IsValid);
        Assert.Equal(
            [ChildrenDomainMessage, AttachedItemsMessage],
            result.Errors.Select(error => error.ErrorMessage)
        );
    }
}
