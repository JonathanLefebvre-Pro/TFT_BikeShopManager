using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockBikeModelEntityValidator : AbstractValidator<BikeModel>
{
    private readonly IStockRepository<Brand> _stockBrandRepository;
    private readonly IStockRepository<Category> _stockCategoryRepository;
    private readonly IStockRepository<VatRate> _stockVatRateRepository;

    public StockBikeModelEntityValidator(
        IStockRepository<Brand> stockBrandRepository,
        IStockRepository<Category> stockCategoryRepository,
        IStockRepository<VatRate> stockVatRateRepository
    )
    {
        _stockBrandRepository = stockBrandRepository;
        _stockCategoryRepository = stockCategoryRepository;
        _stockVatRateRepository = stockVatRateRepository;

        RuleFor(entity => entity.BrandId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    bool exist = await _stockBrandRepository.ExistAsync(id, cancellationToken);
                    return exist;
                }
            )
            .WithMessage("Brand id does not exists.");

        RuleFor(entity => entity.CategoryId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    bool exist = await _stockCategoryRepository.ExistAsync(id, cancellationToken);
                    return exist;
                }
            )
            .WithMessage("Category id does not exists.")
            // Not enforced by SQL : FK_BikeModels_Categories only checks that the id exists.
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    Category? category = await _stockCategoryRepository.GetByIdAsync(
                        id,
                        cancellationToken
                    );
                    return string.Equals(
                        category?.Domain,
                        nameof(ECategoryDomain.Bike),
                        StringComparison.OrdinalIgnoreCase
                    );
                }
            )
            .WithMessage("Category must belong to the Bike domain.");

        RuleFor(entity => entity.VatRateId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (id, cancellationToken) =>
                {
                    bool exist = await _stockVatRateRepository.ExistAsync(id, cancellationToken);
                    return exist;
                }
            )
            .WithMessage("VatRate id does not exists.");
    }
}
