using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockArticleEntityValidatorTest
{
    private const string BrandNotFoundMessage = "Brand id does not exists.";
    private const string CategoryNotFoundMessage = "Category id does not exists.";
    private const string VatRateNotFoundMessage = "VatRate id does not exists.";

    private const string WrongDomainMessage = "Category must belong to the Article domain.";

    // Existing rows : Brand 1, VatRate 1,
    // Category 1 ("Article"), Category 2 ("Bike"), Category 3 ("article", lowercase)
    private readonly StockArticleEntityValidator _validator = new(
        new FakeStockRepository<Brand>([TestEntities.Brand(1)]),
        new FakeStockRepository<Category>([
            TestEntities.Category(1, domain: "Article"),
            TestEntities.Category(2, domain: "Bike"),
            TestEntities.Category(3, domain: "article"),
        ]),
        new FakeStockRepository<VatRate>([TestEntities.VatRate(1)])
    );

    /// <summary>
    /// Checks that an article whose brand, category and VAT rate all exist is valid.
    /// </summary>
    [Fact]
    public async Task Validate_AllReferencesExist_ShouldPass()
    {
        var result = await _validator.ValidateAsync(TestEntities.Article(0));

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that an unknown brand, category or VAT rate gives exactly the matching error.
    /// </summary>
    [Theory]
    [InlineData(99, 1, 1, BrandNotFoundMessage)]
    [InlineData(1, 99, 1, CategoryNotFoundMessage)]
    [InlineData(1, 1, 99, VatRateNotFoundMessage)]
    public async Task Validate_UnknownReference_ShouldFail(
        int brandId,
        int categoryId,
        int vatRateId,
        string expectedMessage
    )
    {
        var article = TestEntities.Article(0, brandId, categoryId, vatRateId);

        var result = await _validator.ValidateAsync(article);

        ValidationAssert.SingleError(result, expectedMessage);
    }

    /// <summary>
    /// Checks that when every reference is unknown, all three errors are reported together, in order.
    /// </summary>
    [Fact]
    public async Task Validate_AllReferencesUnknown_ShouldReportEveryError()
    {
        var result = await _validator.ValidateAsync(TestEntities.Article(0, 99, 99, 99));

        Assert.False(result.IsValid);
        Assert.Equal(
            [BrandNotFoundMessage, CategoryNotFoundMessage, VatRateNotFoundMessage],
            result.Errors.Select(error => error.ErrorMessage)
        );
    }

    /// <summary>
    /// Checks that an article cannot be placed in a category of the Bike domain.
    /// </summary>
    [Fact]
    public async Task Validate_CategoryOfOtherDomain_ShouldFail()
    {
        var result = await _validator.ValidateAsync(TestEntities.Article(0, categoryId: 2));

        ValidationAssert.SingleError(result, WrongDomainMessage);
    }

    /// <summary>
    /// Checks that the domain comparison ignores case ("article" is accepted as "Article").
    /// </summary>
    [Fact]
    public async Task Validate_CategoryDomainInOtherCase_ShouldPass()
    {
        var result = await _validator.ValidateAsync(TestEntities.Article(0, categoryId: 3));

        Assert.True(result.IsValid);
    }
}
