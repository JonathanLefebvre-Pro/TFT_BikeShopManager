using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockErrorTest
{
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
}
