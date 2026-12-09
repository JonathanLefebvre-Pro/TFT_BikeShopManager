using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockBikeModelEntityValidatorTest
{
    private const string BrandNotFoundMessage = "Brand id does not exists.";
    private const string CategoryNotFoundMessage = "Category id does not exists.";
    private const string VatRateNotFoundMessage = "VatRate id does not exists.";

    private const string WrongDomainMessage = "Category must belong to the Bike domain.";

    // Existing rows : Brand 1, VatRate 1,
    // Category 1 ("Bike"), Category 2 ("Article"), Category 3 ("bike", lowercase)
    private readonly StockBikeModelEntityValidator _validator = new(
        new FakeStockRepository<Brand>([TestEntities.Brand(1)]),
        new FakeStockRepository<Category>([
            TestEntities.Category(1, domain: "Bike"),
            TestEntities.Category(2, domain: "Article"),
            TestEntities.Category(3, domain: "bike"),
        ]),
        new FakeStockRepository<VatRate>([TestEntities.VatRate(1)])
    );

    [Fact]
    public async Task Validate_AllReferencesExist_ShouldPass()
    {
        var result = await _validator.ValidateAsync(TestEntities.BikeModel(0));

        Assert.True(result.IsValid);
    }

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
        var bikeModel = TestEntities.BikeModel(0, brandId, categoryId, vatRateId);

        var result = await _validator.ValidateAsync(bikeModel);

        ValidationAssert.SingleError(result, expectedMessage);
    }

    [Fact]
    public async Task Validate_AllReferencesUnknown_ShouldReportEveryError()
    {
        var result = await _validator.ValidateAsync(TestEntities.BikeModel(0, 99, 99, 99));

        Assert.False(result.IsValid);
        Assert.Equal(
            [BrandNotFoundMessage, CategoryNotFoundMessage, VatRateNotFoundMessage],
            result.Errors.Select(error => error.ErrorMessage)
        );
    }

    [Fact]
    public async Task Validate_CategoryOfOtherDomain_ShouldFail()
    {
        var result = await _validator.ValidateAsync(TestEntities.BikeModel(0, categoryId: 2));

        ValidationAssert.SingleError(result, WrongDomainMessage);
    }

    [Fact]
    public async Task Validate_CategoryDomainInOtherCase_ShouldPass()
    {
        var result = await _validator.ValidateAsync(TestEntities.BikeModel(0, categoryId: 3));

        Assert.True(result.IsValid);
    }
}
