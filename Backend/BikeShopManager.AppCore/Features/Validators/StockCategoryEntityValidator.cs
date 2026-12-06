using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockCategoryEntityValidator : AbstractValidator<Category>
{
    private readonly IStockRepository<Category> _stockCategoryRepository;

    public StockCategoryEntityValidator(IStockRepository<Category> stockCategoryRepository)
    {
        _stockCategoryRepository = stockCategoryRepository;

        When(
            entity => entity.ParentCategoryId is not null,
            () =>
            {
                RuleFor(entity => entity.ParentCategoryId)
                    .Cascade(CascadeMode.Stop)
                    .MustAsync(
                        async (id, cancellationToken) =>
                        {
                            bool exist = await _stockCategoryRepository.ExistAsync(id!.Value, cancellationToken);
                            return exist;
                        }
                    )
                    .WithMessage("ParentCategory id does not exists.");
            }
        );
    }
}
