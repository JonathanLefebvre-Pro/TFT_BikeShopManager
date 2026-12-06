using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockBikeUnitEntityValidator : AbstractValidator<BikeUnit>
{
    private readonly IStockRepository<BikeModel> _stockBikeModelRepository;
    private readonly IStockRepository<Location> _stockLocationRepository;

    public StockBikeUnitEntityValidator(
        IStockRepository<BikeModel> stockBikeModelRepository,
        IStockRepository<Location> stockLocationRepository
    )
    {
        _stockBikeModelRepository = stockBikeModelRepository;
        _stockLocationRepository = stockLocationRepository;

        RuleFor(entity => entity.BikeModelId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    bool exist = await _stockBikeModelRepository.ExistAsync(id, cancellationToken);
                    return exist;
                }
            )
            .WithMessage("BikeModel id does not exists.");

        RuleFor(entity => entity.LocationId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    bool exist = await _stockLocationRepository.ExistAsync(id, cancellationToken);
                    return exist;
                }
            )
            .WithMessage("Location id does not exists.");
    }
}
