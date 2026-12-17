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
    /// <summary>
    /// Returns the default hierarchy stored in the fake repository.
    /// </summary>
    // Existing hierarchy (Bike) : 1 Vélos > 2 VTT > 3 VTT électriques
    private static List<Category> ExistingCategories() =>
        [
            NewCategory(1, "Vélos"),
            NewCategory(2, "VTT", parentId: 1),
            NewCategory(3, "VTT électriques", parentId: 2),
        ];

    /// <summary>
    /// Builds a Bike category with the given id, name and parent.
    /// </summary>
    private static Category NewCategory(int id, string name, int? parentId = null) =>
        new()
        {
            Id = id,
            Name = name,
            ParentCategoryId = parentId,
            Domain = "Bike",
        };

    /// <summary>
    /// Creates the handler with the given repository and the real category validator.
    /// </summary>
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

    /// <summary>
    /// Builds an update command for <paramref name="id"/>, with an entity whose Id is 0 as the DTO mapper
    /// produces it.
    /// </summary>
    // The entity comes from StockCategoryUpdateDtoMapper : its Id is never set (0).
    private static UpdateStockCommand<Category> NewCommand(int id, string name, int? parentId) =>
        new(id, NewCategory(0, name, parentId));

    /// <summary>
    /// Checks that a valid update succeeds and is saved under the command id.
    /// </summary>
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

    /// <summary>
    /// Checks that updating an unknown id returns NotFound without saving anything.
    /// </summary>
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

    /// <summary>
    /// Checks that unique values already used by another row return AlreadyExists without saving anything.
    /// </summary>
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

    /// <summary>
    /// Checks that the handler passes the command id to the validator, which then rejects a category set as
    /// its own parent.
    /// </summary>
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

    /// <summary>
    /// Checks that a cycle in the hierarchy is detected thanks to the command id passed to the validator.
    /// </summary>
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

    /// <summary>
    /// Checks that a repository exception becomes a generic failure, with the exception kept for the logs and
    /// hidden from the client.
    /// </summary>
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
