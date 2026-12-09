using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

public class StockBikeUnitEntityValidatorTest
{
    private const string BikeModelNotFoundMessage = "BikeModel id does not exists.";
    private const string LocationNotFoundMessage = "Location id does not exists.";

    // Existing rows : BikeModel 1, Location 1
    private readonly StockBikeUnitEntityValidator _validator = new(
        new FakeStockRepository<BikeModel>([TestEntities.BikeModel(1)]),
        new FakeStockRepository<Location>([new Location { Id = 1, Name = "Atelier" }])
    );

    private static BikeUnit NewBikeUnit(int bikeModelId, int locationId) =>
        new()
        {
            BikeModelId = bikeModelId,
            SerialNumber = "WTU123456789X",
            LocationId = locationId,
        };

    [Fact]
    public async Task Validate_ExistingModelAndLocation_ShouldPass()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 1, locationId: 1));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UnknownBikeModel_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 99, locationId: 1));

        ValidationAssert.SingleError(result, BikeModelNotFoundMessage);
    }

    [Fact]
    public async Task Validate_UnknownLocation_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 1, locationId: 99));

        ValidationAssert.SingleError(result, LocationNotFoundMessage);
    }

    [Fact]
    public async Task Validate_UnknownModelAndLocation_ShouldReportBothErrors()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 99, locationId: 99));

        Assert.False(result.IsValid);
        Assert.Equal(
            [BikeModelNotFoundMessage, LocationNotFoundMessage],
            result.Errors.Select(error => error.ErrorMessage)
        );
    }
}
