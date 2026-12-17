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

    /// <summary>
    /// Builds a bike unit linked to the given bike model and location.
    /// </summary>
    private static BikeUnit NewBikeUnit(int bikeModelId, int locationId) =>
        new()
        {
            BikeModelId = bikeModelId,
            SerialNumber = "WTU123456789X",
            LocationId = locationId,
        };

    /// <summary>
    /// Checks that a bike unit whose model and location exist is valid.
    /// </summary>
    [Fact]
    public async Task Validate_ExistingModelAndLocation_ShouldPass()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 1, locationId: 1));

        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Checks that an unknown bike model gives only the BikeModel error.
    /// </summary>
    [Fact]
    public async Task Validate_UnknownBikeModel_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 99, locationId: 1));

        ValidationAssert.SingleError(result, BikeModelNotFoundMessage);
    }

    /// <summary>
    /// Checks that an unknown location gives only the Location error.
    /// </summary>
    [Fact]
    public async Task Validate_UnknownLocation_ShouldFail()
    {
        var result = await _validator.ValidateAsync(NewBikeUnit(bikeModelId: 1, locationId: 99));

        ValidationAssert.SingleError(result, LocationNotFoundMessage);
    }

    /// <summary>
    /// Checks that when both references are unknown, both errors are reported, in order.
    /// </summary>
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
