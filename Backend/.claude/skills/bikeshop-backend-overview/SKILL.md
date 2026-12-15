---
name: bikeshop-backend-overview
description: Global map of the BikeShopManager backend (.NET 10 Web API, Clean Architecture, CQS dispatcher, Dapper + SQL Server, FluentValidation, JWT + Vault, xUnit). Use this skill whenever you work in /workspaces/backend, before planning or making any change: adding or modifying an entity, endpoint, controller, DTO, mapper, validator, command/query handler, repository, SQL schema, test, or when debugging a request, an HTTP status, a DI registration or a transaction issue. Also use it when the user asks how the project is organized, where something lives, or "how do we do X here", even if they don't name the skill.
---

# BikeShopManager — Backend overview

A bike shop management API (stock, customers, employees, later orders / invoices).
The user writes in **French**; reply in French. Code and code comments are in **English**; the documentation (`readme.md`, `todo.md`, `docs/`) is in **French** (rewritten in French on `main`).

> **🛑 Golden rule — no unrequested changes.** Never create, modify, delete or reformat any file
> (code, tests, SQL, docs, `todo.md`, config) unless the user has explicitly asked for that change,
> or has approved it after you proposed it. Reading, searching, building and running tests are fine.
> When you spot something worth changing, describe it and ask first. This rule overrides every
> other instruction in this skill and its references that suggests editing a file on your own
> initiative (e.g. updating `todo.md`).

> This map was written on 2026-12-07. The code evolves: when a detail matters for a change
> (a signature, a file name), open the file and confirm it before relying on it.

## 1. Stack at a glance

| Concern | Choice |
|---|---|
| Runtime | .NET 10 (`net10.0`), C# with `Nullable` + `ImplicitUsings` enabled |
| API | ASP.NET Core controllers, OpenAPI + **Scalar** UI (`https://localhost:7105/scalar`, dev only) |
| Architecture | Clean Architecture, 4 layers + 4 test projects (`BikeShopManager.WebApi.slnx`) |
| App pattern | Hand-written **CQS dispatcher** (commands / queries + handlers), `Result` pattern, no MediatR |
| Data access | **Dapper** + `Microsoft.Data.SqlClient`, raw SQL in repositories, SQL Server 2019 |
| Validation | **FluentValidation** 12, two levels : DTO validators (WebApi) and entity validators (AppCore) |
| DI scanning | **Scrutor** + reflection-based registration helpers |
| Auth | JWT access token + refresh token (HttpOnly cookie), Argon2 password hashing, role-based `[Authorize]` |
| Secrets | **Vault / OpenBao** (VaultSharp, AppRole), fallback to `appsettings.Development.json` options |
| Logging | Serilog |
| Tests | xUnit 2.9, **no mocking library** (hand-written fakes) |
| Formatting | CSharpier 1.3 (`dotnet csharpier`), dotnet local tool |
| Dev env | Dev container (docker compose : `bikeshopmanager-api`, `-vault`, `-db`, `-db-init`) |

## 2. Projects and dependency direction

```
WebApi ──► Infrastructure ──► AppCore ──► Domain
  (controllers, DTOs,     (Dapper           (CQS, Result, errors,      (entities, enums,
   mappers, DTO            repositories)     interfaces, entity          no dependency)
   validators, DI,                           validators, DbSession,
   Vault/JWT/CORS setup)                     JWT, Vault provider)
```

- **Domain** : entities only (`Entities/{Auth,Customers,Employees,Roles,Shared,Stock}`). `EntityBase` (Id), `IAudit` (CreatedAt/UpdatedAt), `IActivable` (IsActive), `StockEntityBase`. Stock entities implement `IEquatable<T>` + `==` / `!=`. Enums live next to their entity (`ECategoryDomain`, `EBikeUnitStatus`), but the entity stores the **string**.
- **AppCore** : `Features/{Commands,Queries}/<Area>/` (one record + one handler per file), `Features/{Dispatcher,Results,Errors,Validators,Connection,Tokens,Vault,Options}`, `Interfaces/*`. Repository **interfaces** live here.
- **Infrastructure** : repository implementations (`Services/Repositories`, `Services/Repositories/Stock` + `Abstraction` base classes). The SQL scripts are **not** in the backend: they live at the repo root in `Database/init/` (see `references/database.md`).
- **WebApi** : `Controllers` (+ `Controllers/Stock/Abstraction`), `Dtos/<Area>`, `Mappers/<Area>`, `Validators/<Area>`, `Extensions` (DI, Vault, JWT, CORS, OpenAPI, `ValidatorExtensions`), `Seeders` (default admin), `ScalarAttributes` (`[TagGroup]`).

## 3. Request flow (the thing to keep in mind)

```
HTTP ─► Controller
         1. DTO validator (IValidator<TDto>)        → 400 ValidationProblem
         2. IEntityMapper<TEntity,TDto>.ToEntity()  (DTO → entity)
         3. IDispatcher.SendCommandAsync / SendQueryAsync
              └─ LoggingDispatcherDecorator : logs Result.Exception (after the transaction)
                 └─ TransactionalDispatcherDecorator : commands run in a DB transaction
                    (commit if Result.IsSuccess, rollback otherwise); queries pass through
                    └─ Handler : existence checks (repository) → entity validator
                       (IValidator<TEntity>, async DB checks : ids exist, cycles…) → repository
         4. Result / Result<T> ─► IDtoMapper.ToDto(s) ─► this.FromResult(result)
```

**Key types**
- `Result` / `Result<T>` (`AppCore/Features/Results`) : `IsSuccess`, `Error`, `Data`. Implicit conversions from `Error`, `Exception` and `T`, so handlers `return StockError<T>.NotFound;`, `return ex;` or `return value;`.
- `Error(string Code, string Message)` record. Static error catalogs per area : `StockError<T>` (generic : NotFound, AlreadyExists, NotInserted, NotUpdated, ValidationError, `FromValidation(dict)`…), `CustomerErrors`, `EmployeeErrors`, `AuthErrors`, `RoleErrors`, `UserErrors`.
- `IDbSession` / `DbSession` : one scoped connection + current transaction. Repositories always pass `_dbSession.Transaction` and the `cancellationToken` through `new CommandDefinition(...)`.

**⚠️ Known behaviours worth remembering**
- `ControllerBaseExtensions.FromResult` / `FromError` choose the status from the **error code** (`ToStatusCode`, suffix after the last `.`) : `404` NotFound / TableIsEmpty, `409` AlreadyExists, `422` ValidationError (entity validators), `400` InvalidPassword, `401` any `AuthError.*`, `500` Exception and Not{Inserted,Updated,Deleted,Enabled,Disabled}. DTO validation returns `400` (`ValidationProblem`). A **new error kind** must be added to `ToStatusCode` (a test checks every catalog). In controllers, use `this.FromError(result.Error)`, never `NotFound(...)` directly.
- Handlers catch exceptions and return them as a failed `Result` (no global exception middleware).
- Stock endpoints have their `[Authorize]` attributes **commented out**; Customer / Employee / Role endpoints are protected by roles (`Admin, Manager, Seller, Mechanic`).

## 4. Two families of features

### Stock — generic, one pipeline for 8 entities
Article, BikeModel, BikeUnit, Brand, Category, Image, Location, VatRate.

- `StockControllerBase<TEntity>` provides `GetAsync`, `GetByIdAsync/{id}`, `GetByNameAsync/{name}` (**returns a list** : names are not unique for every entity), `DeleteAsync/{id}`, and `AddAsyncCore` / `UpdateAsyncCore`. Each concrete controller (`api/Stock/<Entity>`) only declares `AddAsync` / `UpdateAsync` with its DTO types.
- Generic commands / queries : `AddStockCommand<T>`, `UpdateStockCommand<T>`, `DeleteStockCommand<T>`, `Enable/DisableStockCommand<T>`, `ExistsStockCommand<T>`, `GetStockQuery<T>`, `GetStockByIdQuery<T>`, `GetStockByNameQuery<T>`.
- `IStockRepository<T>` (Get by id / by name / all, Add, Update, Delete, `ExistAsync(id)`, `ExistAsync(entity)` = duplicate on unique fields, `ExistAndDifAsync(id, entity)` = duplicate on another row, `GetCount`) implemented by `StockRepositoryBase<T>` subclasses. `IStockActivableRepository<T>` (Enable/Disable) for Article and BikeModel.
- Mappers : `StockEntityMapperBase<TEntity,TDto>` (DTO → entity), `StockDtoMapperBase` (entity → response DTO).
- Entity validators : `AppCore/Features/Validators/Stock<Entity>EntityValidator.cs`, injected `IStockRepository<…>` for async existence checks.

### Persons / Auth — explicit, one class per use case
Customers, Employees (+ roles, password), Roles (read only), Auth (login, refresh, logout).
Dedicated repositories (`ICustomerRepository`, `IEmployeeRepository`, `IUserRepository`, `IRoleRepository`, `IEmployeeRoleRepository`, `IAuthRepository`), dedicated commands / queries, paging with `PageResponse<T>` / `PageResponseDto<T>` (`pageNumber`, `pageSize`, `keywords`). Customer and Employee both sit on `Persons.Users` (shared person fields).

## 5. Dependency injection (mostly automatic)

| What | Where | How |
|---|---|---|
| Generic + concrete CQS handlers | `AppCore/Extensions/DependencyInjectionExtension.AddApplicationServices` | `AddGenericHandlers` (closes generic handlers over every `StockEntityBase`) + Scrutor scan |
| `IDispatcher` | same | `LoggingDispatcherDecorator` → `TransactionalDispatcherDecorator` → `Dispatcher` |
| Entity validators | `AppCore/Extensions/EntityValidatorExtensions` | reflection scan of `IValidator<T>` in AppCore |
| Repositories | `Infrastructure/Extensions/DependencyInjectionExtension` | Persons : explicit `AddScoped`; Stock : Scrutor scan of `IStockRepository<>` / `IStockActivableRepository<>` |
| DTO validators | `WebApi/Extensions/DtoValidatorExtensions.AddDtoValidatorServices` | assembly scan |
| Mappers | `WebApi/Extensions/MappersExtensions.AddMapperServices` | singletons, one instance aliased to every `IEntityMapper` / `IDtoMapper` interface |

A new stock entity therefore needs **no manual DI registration**; a new Persons repository does.

## 6. Conventions to follow

- **Validation split** : DTO validators check shape (required, lengths, formats, enums, ranges, `PrecisionScale`). Entity validators check what needs the DB (ids exist, parent / cycles, domain consistency). Duplicate checks on unique fields are in the repository (`ExistAsync` / `ExistAndDifAsync`).
- **Validator vs SQL rule of thumb** : a validator may be **stricter** than SQL (clean 400), never **more permissive** (SQL exception → 500 with the raw SQL message). When touching a validator, open the matching `CREATE TABLE` and compare lengths, `CHECK`, `UNIQUE`, `DECIMAL(p,s)`. Comment the link (`// SQL : CK_Articles_Prices (>= 0)`).
- **Reusable rules** in `WebApi/Extensions/ValidatorExtensions.cs` : `MustBeValidEan13()`, `MustBeValidPassword()` (shared by employee creation, login and password update), `MustBeValidPhoneNumber()` (Belgian + foreign), `BeValidBirthDate`. Prefer adding a rule there over copying a regex.
- **Enum-like strings** (Category `Domain`, BikeUnit `Status`) : validated with `IsEnumName`, stored as strings, normalized to the enum name in mappers.
- **Nullable optional fields** : `null` means "not provided"; an empty string is usually rejected.
- **Line endings** : most `.cs` / `.md` files are **CRLF**. Prefer the Edit tool; `sed` patterns anchored on `$` silently miss. Keep CRLF when rewriting a file.
- **Formatting** : CSharpier style (4 spaces, trailing commas in multi-line initializers).
- **Schema changes** (`Database/init/*.sql` at the repo root) and anything touching existing data : propose and ask before doing it.

## 7. Tests

| Project | Covers |
|---|---|
| `WebApi.Test` | DTO validators (`Validators/<Area>/<Entity>{Add,Update}DtoValidatorTest.cs`), mappers (`Mappers/Stock`, `Mappers/Persons`) with `TestHelpers/MappingAssert` (reflection : every DTO property mapped) |
| `AppCore.Test` | handlers / entity validators with **hand-written fakes** : reuse `Fakes/FakeStockRepository<T>` (in-memory), `TestHelpers/TestEntities` (valid entities) and `TestHelpers/ValidationAssert.SingleError` |
| `Domain.Test` | entity equality |
| `Infrastructure.Test` | placeholder only (no DB integration tests) |

- Naming : `[MethodName]_[Scenario]_[ExpectedBehavior]` (ex : `Validate_InvalidDto_ShouldFail`).
- DTO validator test pattern : test class with two `[Theory]` methods (valid / invalid) fed by `TheoryData<string, TDto>` from a `<Dto>TestData` class, and a `<Dto>Factory.Valid(d => …)` builder that tweaks one field per case. **Case labels are in French** (`"Prix d'achat à 0"`). All classes use namespace `BikeShopManager.<Project>.Test`.
- Run : `dotnet test BikeShopManager.WebApi.slnx` (or one project). SQL is never exercised by tests : suggest checking repository changes manually in Scalar.

## 8. Running the app

Inside the dev container : unseal the Vault (the user runs `./unseal_vault.sh` from the repo root on the host; it holds the dev unseal keys and must be edited if they change), then
`dotnet watch run --project BikeShopManager.WebApi --no-launch-profile` → `https://localhost:7105/scalar`.
Never copy secrets (JWT secret, connection strings, Vault tokens) from `readme.md` or settings into code, docs or messages.

## 9. Project tracking

The backlog is split across `todo.md` (root, open work by theme then priority), `docs/todo-details.md`, `docs/todo-changelog.md` (done), `docs/todo-decisions.md`, `docs/test-scalar-checklist.md` and `docs/review-shop-schema.md`, all in **French**. Follow the **`todo` skill** (`.claude/skills/todo/SKILL.md`) for their format and workflows: two lines per task, a finished task is removed from `todo.md` and logged in the changelog, counters come from `.claude/skills/todo/scripts/progress.sh --write` (never by hand).

## 10. Going deeper

- `references/database.md` — the 3 SQL schemas (Persons, Stock, Shop), constraints that validators must mirror, and what is not implemented yet. Read it before touching a validator, a repository query or the schema.
- `references/recipes.md` — step-by-step checklists : add a stock entity, add a field, add a Persons use case, write DTO validator tests, write a handler / entity validator test with fakes, write mapper tests. Read it before starting one of those tasks.
