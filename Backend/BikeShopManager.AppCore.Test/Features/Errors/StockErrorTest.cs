using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockErrorTest
{
    /// <summary>
    /// Checks that an error built from validation results uses the same code as <c>ValidationError</c>, so
    /// both get the same HTTP status.
    /// </summary>
    [Fact]
    public void FromValidation_ShouldUseTheValidationErrorCode()
    {
        // The HTTP status will be chosen from the code : both validation errors must share it
        var error = StockError<Brand>.FromValidation(
            new Dictionary<string, string[]> { ["Name"] = ["Name is required."] }
        );

        Assert.Equal(StockError<Brand>.ValidationError.Code, error.Code);
        Assert.Equal("StockBrandError.ValidationError", error.Code);
    }

    /// <summary>
    /// Checks that the InUse error lists each referencing table with its count, both in the message and in
    /// the error details.
    /// </summary>
    [Fact]
    public void InUse_WithReferences_ShouldListThemInMessageAndErrors()
    {
        var error = StockError<Brand>.InUse(
            new Dictionary<string, int> { ["Articles"] = 3, ["BikeModels"] = 1 }
        );

        Assert.Equal("StockBrandError.InUse", error.Code);
        Assert.Equal("Brand is used by 3 Articles, 1 BikeModels !", error.Message);
        Assert.NotNull(error.Errors);
        Assert.Equal(["3"], error.Errors["Articles"]);
        Assert.Equal(["1"], error.Errors["BikeModels"]);
    }

    /// <summary>
    /// Checks that the InUse error still has a readable message when no reference is given.
    /// </summary>
    [Fact]
    public void InUse_WithoutReferences_ShouldStillHaveAMessage()
    {
        var error = StockError<Brand>.InUse(new Dictionary<string, int>());

        Assert.Equal("StockBrandError.InUse", error.Code);
        Assert.Equal("Brand is still in use !", error.Message);
        Assert.NotNull(error.Errors);
        Assert.Empty(error.Errors);
    }
}
