# Recipes

Checklists for the recurring tasks. Open an existing example of the same kind first (Brand is the
simplest stock entity, Article the most complete) and copy its shape : consistency with the
existing code matters more than any rule written here.

## Contents
1. Add a stock entity
2. Add or change a field on a stock entity
3. Add a Persons / Auth use case
4. Write DTO validator tests
5. Write a handler or entity validator test (AppCore, fakes)
6. Write mapper tests (WebApi.Test)
7. Finish a task

## 1. Add a stock entity

1. **SQL** : `CREATE TABLE Stock.<Entities>` in `Database/init/init_Stock.sql`, wrapped in `IF OBJECT_ID(N'Stock.<Entities>', N'U') IS NULL BEGIN ... END` (conventions in `database.md`). Ask the user before changing the schema.
2. **Domain** : `Domain/Entities/Stock/<Entity>.cs` : `: StockEntityBase, IEquatable<<Entity>>` (+ `IActivable` if it has `IsActive`), implement `Equals`, `GetHashCode`, `==`, `!=` like the other stock entities.
3. **Repository** : `Infrastructure/Services/Repositories/Stock/Stock<Entity>Repository.cs` : `: StockRepositoryBase<<Entity>>` (or `StockActivableRepositoryBase`), override `GetTableName()` and every abstract method. Each query uses `new CommandDefinition(sql, parameters, _dbSession.Transaction, cancellationToken: cancellationToken)`. `GetByNameAsync` returns `IEnumerable<T>` with `ORDER BY Id`. `ExistAsync(entity)` / `ExistAndDifAsync` check the **unique** columns. DI is automatic (Scrutor).
4. **Entity validator** : `AppCore/Features/Validators/Stock<Entity>EntityValidator.cs` : `AbstractValidator<<Entity>>`, inject `IStockRepository<…>` of the referenced entities, `MustAsync(... ExistAsync(id, ct))` per foreign key. DI is automatic. The generic handlers are closed over the new entity automatically (`AddGenericHandlers` scans `StockEntityBase` subclasses).
5. **DTOs** : `WebApi/Dtos/Stock/<Entity>/Stock<Entity>{Add,Update,Response}Dto.cs` implementing `IAddDto<T>`, `IUpdateDto<T>`, `IResponseDto<T>`; `required` for NOT NULL columns, nullable for NULL columns.
6. **Mappers** : `WebApi/Mappers/Stock/<Entity>/` : Add / Update (`StockEntityMapperBase<T, TDto>`, DTO → entity) and Response (`StockDtoMapperBase`, entity → DTO). DI is automatic. Normalize enum-like strings here.
7. **DTO validators** : `WebApi/Validators/Stock/<Entity>/Stock<Entity>{Add,Update}DtoValidator.cs`, mirroring SQL (see `database.md` §5); reuse `ValidatorExtensions`. Add and Update usually share the same rules : keep them identical unless there is a reason.
8. **Controller** : `WebApi/Controllers/Stock/Stock<Entity>Controller.cs` : `[Route("api/Stock/<Entity>")]`, `[TagGroup("Stock")]`, `[Tags("<Entity>")]`, inherit `StockControllerBase<T>`, implement `IControllerAddAsync` / `IControllerUpdateAsync` by delegating to `AddAsyncCore` / `UpdateAsyncCore` (copy `StockBrandController`).
9. **Tests** : DTO validator tests (§4), entity validator tests (§5), mapper tests (§6), `Domain.Test` equality if relevant.
10. Build, test, then suggest a manual check of the endpoints in Scalar (SQL is not covered by tests).

## 2. Add or change a field on a stock entity

Walk the whole vertical slice, otherwise the field is silently dropped somewhere :
SQL column + constraints → entity (+ `Equals` / `GetHashCode`) → repository (`SELECT` lists in **every** query, `INSERT`, `UPDATE`, parameters) → DTOs (Add, Update, Response) → the 3 mappers → DTO validators (Add **and** Update) → entity validator if it is a foreign key → tests.
`grep -rn "<ExistingSiblingField>"` across the solution is a quick way to find every place to touch.

## 3. Add a Persons / Auth use case

No generic pipeline here : one command or query record + one handler per use case, in `AppCore/Features/{Commands,Queries}/<Area>/`.
- Command : `record XxxCommand(...) : ICommandDefinition` (or `ICommandDefinition<TResult>`); handler `: ICommandHandlerAsync<XxxCommand>` returning `Result`. Registered automatically (Scrutor scan). Runs inside a transaction (decorator).
- Query : `record XxxQuery(...) : IQueryDefinition<TResult>`; handler `: IQueryHandlerAsync<XxxQuery, TResult>`.
- New repository : interface in `AppCore/Interfaces/Repositories`, implementation in `Infrastructure/Services/Repositories`, **explicit** `AddScoped` in `Infrastructure/Extensions/DependencyInjectionExtension`.
- Errors : add to the area catalog (`CustomerErrors`, `EmployeeErrors`…), as `static Error` properties.
- Controller : primary constructor `(IDispatcher Dispatcher)`, `[Authorize(Roles = "...")]` per action, validate the DTO, map, dispatch, return `this.FromResult(result)` (the status code comes from the error code, see SKILL.md §3 ; a new error kind goes in `ToStatusCode`).
- Passwords : hash with `PasswordHashExtension.HashPassword` (Argon2); validate with `MustBeValidPassword()`.

## 4. Write DTO validator tests

File : `WebApi.Test/Validators/<Area>/<Dto>ValidatorTest.cs`, namespace `BikeShopManager.WebApi.Test`. Copy an existing one (ex : `Validators/Stock/Brand/StockBrandAddDtoValidatorTest.cs`). Shape :

```csharp
public class StockBrandAddDtoValidatorTest
{
    private readonly StockBrandAddDtoValidator _validator = new();

    [Theory]
    [MemberData(nameof(StockBrandAddDtoTestData.ValidCases), MemberType = typeof(StockBrandAddDtoTestData))]
    public void Validate_ValidDto_ShouldPass(string _, StockBrandAddDto dto)
        => Assert.True(_validator.Validate(dto).IsValid);

    [Theory]
    [MemberData(nameof(StockBrandAddDtoTestData.InvalidCases), MemberType = typeof(StockBrandAddDtoTestData))]
    public void Validate_InvalidDto_ShouldFail(string _, StockBrandAddDto dto)
        => Assert.False(_validator.Validate(dto).IsValid);
}

public static class StockBrandAddDtoFactory
{
    public static StockBrandAddDto Valid(Action<StockBrandAddDto>? customize = null)
    {
        var dto = new StockBrandAddDto { Name = "Shimano" };
        customize?.Invoke(dto);
        return dto;
    }
}

public static class StockBrandAddDtoTestData
{
    public static TheoryData<string, StockBrandAddDto> ValidCases => new()
    {
        { "Nom valide", StockBrandAddDtoFactory.Valid() },
        { "Name de longueur maximale (50)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 50)) }
    };

    public static TheoryData<string, StockBrandAddDto> InvalidCases => new()
    {
        { "Name vide", StockBrandAddDtoFactory.Valid(d => d.Name = "") },
        { "Name trop long (51)", StockBrandAddDtoFactory.Valid(d => d.Name = new string('a', 51)) }
    };
}
```

Cover, per field : the boundaries (min, max, max + 1), null vs empty for optional fields, each SQL `CHECK` (with a `// CK_...` comment above the case), each format rule, and cross-field rules. Labels are short French sentences. Each invalid case changes **one** thing from the valid factory, so a failure points at one rule.

## 5. Write a handler or entity validator test (AppCore, fakes)

No mocking library. Reuse the shared helpers of `AppCore.Test` (namespace `BikeShopManager.AppCore.Test`) :
- `Fakes/FakeStockRepository<T>(entities, nameSelector?)` : in-memory `IStockRepository<T>`. Read methods work (`GetByIdAsync`, `GetAsync`, `GetByNameAsync` with a `nameSelector`, `ExistAsync(id)`, `GetCount`), `DeleteAsync` removes the row (or throws `DeleteException` when set, to simulate a FK violation); the other write methods and duplicate checks throw `NotImplementedException`, so an unexpected call fails loudly. Extend it (rather than writing a new fake) when a test needs more.
- `TestHelpers/TestEntities` : valid `Article`, `BikeModel`, `Brand`, `Category`, `VatRate` whose foreign keys default to `1` (the "existing" row of each fake).
- `TestHelpers/ValidationAssert.SingleError(result, message)` : exactly one error with this message, which proves the **right** rule fired and the cascade stopped.

For a non-stock repository (Persons), write a `private sealed class Fake…` inside the test class on the same principle.

Entity validator tests (examples in `AppCore.Test/Features/Validators/`) : build the validator with fakes holding the existing rows, `await validator.ValidateAsync(entity)`, then `Assert.True(result.IsValid)` or `ValidationAssert.SingleError(...)`. Remember `Id = 0` means add and `Id != 0` means update (the update handler sets the Id before validation), some rules only run on update. For several independent rules, assert the full list of messages.
Handler tests : assert on `result.IsSuccess` / `IsFailure`, `result.Error` (compare with `StockError<T>.NotFound`, records compare by value) and `result.Data`.

## 6. Write mapper tests (WebApi.Test)

Files : `WebApi.Test/Mappers/Stock/StockEntityMapperTest.cs` (Add / Update, DTO → entity, one `TheoryData` row per mapper), `StockResponseDtoMapperTest.cs` (entity → DTO, one fact per entity), `Mappers/Persons/*` (extension-method mappers of Customer / Employee / Role).

- `TestHelpers/MappingAssert.DtoCopiedToEntity(dto, entity, allowDefault?, ignored?)` and `EntityCopiedToDto(entity, dto, ...)` : for **every DTO property**, the property with the same name on the other side must exist and hold the same value. A field added to a DTO but forgotten in its mapper fails the test (this is how the missing `CreatedAt` / `UpdatedAt` of the Article response was found).
- The source data must be **fully filled** : the helper refuses default values (a forgotten mapping would compare `null == null`). Use `allowDefault` for fields that are null on purpose (the second owner of an Image), `ignored` for DTO fields that live elsewhere (Customer `VatNumber` is not a `User` field, Employee `RoleId` is sent apart).
- Reuse the `<Dto>Factory.Valid(d => …)` builders of the validator tests and fill the optional fields there.
- New stock mapper : add one row in `StockEntityMapperTestData.Cases` per Add / Update mapper and one fact in `StockResponseDtoMapperTest`. Test specific logic (normalization, forced values) in a dedicated test.


## 7. Finish a task

1. `dotnet build BikeShopManager.WebApi.slnx` : no new warnings (existing ones : 2 `#warning` TODOs, one xUnit1026 in Infrastructure.Test ; no NuGet vulnerability warning since SqlClient 7.1.2).
2. `dotnet test BikeShopManager.WebApi.slnx` : report counts (passed / new).
3. Update the backlog following the `todo` skill (remove the task from `todo.md`, add a dated entry to `docs/todo-changelog.md`, run `.claude/skills/todo/scripts/progress.sh --write`).
4. Summarize in French : what changed (with file links), test results, what could not be verified (SQL → Scalar), decisions left to the user.
