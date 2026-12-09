using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Validators;

public class StockCategoryEntityValidator : AbstractValidator<Category>
{
    private readonly IStockRepository<Category> _stockCategoryRepository;
    private readonly IStockRepository<Article> _stockArticleRepository;
    private readonly IStockRepository<BikeModel> _stockBikeModelRepository;

    public StockCategoryEntityValidator(
        IStockRepository<Category> stockCategoryRepository,
        IStockRepository<Article> stockArticleRepository,
        IStockRepository<BikeModel> stockBikeModelRepository
    )
    {
        _stockCategoryRepository = stockCategoryRepository;
        _stockArticleRepository = stockArticleRepository;
        _stockBikeModelRepository = stockBikeModelRepository;

        When(
            entity => entity.ParentCategoryId is not null,
            () =>
            {
                RuleFor(entity => entity.ParentCategoryId)
                    .Cascade(CascadeMode.Stop)
                    // Check : CK_Categories_NotOwnParent
                    // (Id == 0 when adding, and != 0 when updating)
                    .Must((category, parentId, context) => parentId != GetIdFromContext(context))
                    .WithMessage("ParentCategoryId must be different from Category Id.")
                    // Check foreign key constraint
                    .MustAsync(
                        async (parentId, cancellationToken) =>
                        {
                            bool exist = await _stockCategoryRepository.ExistAsync(
                                parentId!.Value,
                                cancellationToken
                            );
                            return exist;
                        }
                    )
                    .WithMessage("ParentCategory id does not exists.")
                    // Parent category must belong to the same domain
                    .MustAsync(
                        async (category, parentId, cancellationToken) =>
                        {
                            Category? parent = await _stockCategoryRepository.GetByIdAsync(
                                parentId!.Value,
                                cancellationToken
                            );
                            return parent is not null
                                && string.Equals(
                                    parent.Domain,
                                    category.Domain,
                                    StringComparison.OrdinalIgnoreCase
                                );
                        }
                    )
                    .WithMessage("ParentCategory must belong to the same domain.")
                    // Avoid cycle loop in the hierachy
                    .MustAsync(
                        async (category, parentId, context, cancellationToken) =>
                        {
                            return !await CreatesCycleAsync(
                                GetIdFromContext(context),
                                parentId!.Value,
                                cancellationToken
                            );
                        }
                    )
                    .WithMessage(
                        "ParentCategoryId would create a cycle in the category hierarchy."
                    );
            }
        );

        // On update : the domain must stay consistent with the child categories
        When(
            (category, context) => GetIdFromContext(context) != 0,
            () =>
            {
                RuleFor(entity => entity.Domain)
                    .MustAsync(
                        async (category, domain, context, cancellationToken) =>
                        {
                            IEnumerable<Category> categories =
                                await _stockCategoryRepository.GetAsync(cancellationToken);

                            int id = GetIdFromContext(context);
                            return categories
                                .Where(child => child.ParentCategoryId == id)
                                .All(child =>
                                    string.Equals(
                                        child.Domain,
                                        domain,
                                        StringComparison.OrdinalIgnoreCase
                                    )
                                );
                        }
                    )
                    .WithMessage(
                        "Domain cannot be changed : some child categories belong to another domain."
                    );

                // On update : the domain cannot change while Articles or BikeModels are attached
                // (they would end up in a category of the wrong domain).
                // Only checked when the domain really changes : a simple rename stays possible.
                RuleFor(entity => entity.Domain)
                    .MustAsync(
                        async (category, domain, context, cancellationToken) =>
                        {
                            Category? current = await _stockCategoryRepository.GetByIdAsync(
                                GetIdFromContext(context),
                                cancellationToken
                            );
                            if (
                                current is null
                                || string.Equals(
                                    current.Domain,
                                    domain,
                                    StringComparison.OrdinalIgnoreCase
                                )
                            )
                                return true;

                            return !await HasAttachedItemsAsync(
                                GetIdFromContext(context),
                                cancellationToken
                            );
                        }
                    )
                    .WithMessage(
                        "Domain cannot be changed : some Articles or BikeModels are attached to this category."
                    );
            }
        );
    }

    /// <summary>
    /// Returns true if at least one Article or BikeModel (active or not) uses this category.
    /// </summary>
    private async Task<bool> HasAttachedItemsAsync(
        int categoryId,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<Article> articles = await _stockArticleRepository.GetAsync(cancellationToken);
        if (articles.Any(article => article.CategoryId == categoryId))
            return true;

        IEnumerable<BikeModel> bikeModels = await _stockBikeModelRepository.GetAsync(
            cancellationToken
        );
        return bikeModels.Any(bikeModel => bikeModel.CategoryId == categoryId);
    }

    /// <summary>
    /// Remonte la chaîne des parents à partir de parentId.
    /// Retourne true si on retombe sur categoryId (cycle) ou si la hiérarchie existante boucle déjà.
    /// </summary>
    private async Task<bool> CreatesCycleAsync(
        int categoryId,
        int parentId,
        CancellationToken cancellationToken
    )
    {
        //À l'ajout, aucune catégorie ne peut encore pointer vers la nouvelle
        if (categoryId == 0)
            return false;

        HashSet<int> visited = [];
        int? currentId = parentId;

        while (currentId is not null)
        {
            if (currentId == categoryId)
                return true;

            //Protection contre un cycle déjà présent en base (boucle infinie)
            if (!visited.Add(currentId.Value))
                return true;

            Category? current = await _stockCategoryRepository.GetByIdAsync(
                currentId.Value,
                cancellationToken
            );
            currentId = current?.ParentCategoryId;
        }

        return false;
    }

    private static int GetIdFromContext(ValidationContext<Category> context)
    {
        bool found = context.RootContextData.TryGetValue("Id", out object? value);

        if (found && value is int id)
            return id;

        Category category = context.InstanceToValidate;
        return category.Id;
    }
}
