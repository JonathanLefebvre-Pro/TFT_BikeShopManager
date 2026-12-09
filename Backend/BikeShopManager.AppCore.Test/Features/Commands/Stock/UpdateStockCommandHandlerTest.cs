using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Validators;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// Uses Category with the real StockCategoryEntityValidator : it is the validator that needs
/// the id of the updated entity, passed by the handler in RootContextData["Id"].
/// </summary>
public class UpdateStockCommandHandlerTest
{
    // Existing hierarchy (Bike) : 1 Vélos > 2 VTT > 3 VTT électriques
    private static List<Category> ExistingCategories() =>
        [
            NewCategory(1, "Vélos"),
            NewCategory(2, "VTT", parentId: 1),
            NewCategory(3, "VTT électriques", parentId: 2),
        ];

    private static Category NewCategory(int id, string name, int? parentId = null) =>
        new()
        {
            Id = id,
            Name = name,
            ParentCategoryId = parentId,
            Domain = "Bike",
        };

    private static UpdateStockCommandHandler<Category> NewHandler(
        FakeStockRepository<Category> repository
    ) =>
        new(
            repository,
            new StockCategoryEntityValidator(
                repository,
                new FakeStockRepository<Article>(),
                new FakeStockRepository<BikeModel>()
            )
        );

    // The entity comes from StockCategoryUpdateDtoMapper : its Id is never set (0).
    private static UpdateStockCommand<Category> NewCommand(int id, string name, int? parentId) =>
        new(id, NewCategory(0, name, parentId));

    [Fact]
    public async Task Handle_ValidUpdate_ShouldSucceedAndUpdateWithCommandId()
    {
        var repository = new FakeStockRepository<Category>(ExistingCategories());

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(3, "VTT à assistance", parentId: 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var update = Assert.Single(repository.Updates);
        Assert.Equal(3, update.Id);
        Assert.Equal("VTT à assistance", update.Entity.Name);
    }

    [Fact]
    public async Task Handle_UnknownId_ShouldReturnNotFound()
    {
        var repository = new FakeStockRepository<Category>(ExistingCategories());

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(99, "Route", parentId: null), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Category>.NotFound.Code, result.Error.Code);
        Assert.Empty(repository.Updates);
    }

    [Fact]
    public async Task Handle_UniqueFieldsUsedByAnotherRow_ShouldReturnAlreadyExists()
    {
        var repository = new FakeStockRepository<Category>(ExistingCategories())
        {
            ExistAndDifResult = true,
        };

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(3, "VTT", parentId: 2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Category>.AlreadyExists.Code, result.Error.Code);
        Assert.Empty(repository.Updates);
    }

    [Fact]
    public async Task Handle_OwnIdAsParent_ShouldFailValidationUsingCommandId()
    {
        // Entity Id = 0 and parent = 2 : the rule only fails if the validator receives
        // the command id (2) through RootContextData.
        var repository = new FakeStockRepository<Category>(ExistingCategories());

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(2, "VTT", parentId: 2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Category>.ValidationError.Code, result.Error.Code);
        Assert.NotNull(result.Error.Errors);
        Assert.Contains(
            "ParentCategoryId must be different from Category Id.",
            result.Error.Errors.SelectMany(field => field.Value)
        );
        Assert.Empty(repository.Updates);
    }

    [Fact]
    public async Task Handle_ParentIsDescendant_ShouldFailValidationWithCycle()
    {
        // 1 Vélos under its grand-child 3 => 1 > 3 > 2 > 1 : only detected with the command id
        var repository = new FakeStockRepository<Category>(ExistingCategories());

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(1, "Vélos", parentId: 3), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(StockError<Category>.ValidationError.Code, result.Error.Code);
        Assert.NotNull(result.Error.Errors);
        Assert.Contains(
            "ParentCategoryId would create a cycle in the category hierarchy.",
            result.Error.Errors.SelectMany(field => field.Value)
        );
        Assert.Empty(repository.Updates);
    }

    [Fact]
    public async Task Handle_RepositoryThrows_ShouldReturnFailureInsteadOfThrowing()
    {
        var repository = new FakeStockRepository<Category>(ExistingCategories())
        {
            UpdateException = new InvalidOperationException("SQL error"),
        };

        var result = await NewHandler(repository)
            .HandleAsync(NewCommand(3, "VTT à assistance", parentId: 2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Exception, result.Error);
        Assert.DoesNotContain("SQL error", result.Error.Message);
        Assert.Same(repository.UpdateException, result.Exception);
    }
}
