using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockImageEntityValidator : AbstractValidator<Image>
{
    private readonly IStockRepository<Article> _stockArticleRepository;
    private readonly IStockRepository<BikeModel> _stockBikeModelRepository;

    public StockImageEntityValidator(
        IStockRepository<Article> stockArticleRepository,
        IStockRepository<BikeModel> stockBikeModelRepository
    )
    {
        _stockArticleRepository = stockArticleRepository;
        _stockBikeModelRepository = stockBikeModelRepository;

        When(
            entity => entity.ArticleId is not null && entity.BikeModelId is null,
            () =>
            {
                RuleFor(entity => entity.ArticleId)
                    .Cascade(CascadeMode.Stop)
                    .MustAsync(
                        async (id, cancellationToken) =>
                        {
                            bool exist = await _stockArticleRepository.ExistAsync(id!.Value, cancellationToken);
                            return exist;
                        }
                    )
                    .WithMessage("Article id does not exists.");
            }
        );

        When(
            entity => entity.BikeModelId is not null && entity.ArticleId is null,
            () =>
            {
                RuleFor(entity => entity.BikeModelId)
                    .Cascade(CascadeMode.Stop)
                    .MustAsync(
                        async (id, cancellationToken) =>
                        {
                            bool exist = await _stockBikeModelRepository.ExistAsync(id!.Value, cancellationToken);
                            return exist;
                        }
                    )
                    .WithMessage("BikeModel id does not exists.");
            }
        );
    }
}
