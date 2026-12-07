# 🚲 BikeShopManager — Backend To-Do

> **Last update :** 2026-12-07 &nbsp;·&nbsp; **Progress :** `██████████░░░░░░░░░░` **29 / 58 done (50 %)**

### 🧭 Legend

| Status | Meaning | | Priority | Meaning |
|:---:|---|---|:---:|---|
| ✅ | Done | | 🔴 | High — bug, security or data risk |
| ⬜ | To do | | 🟠 | Medium — should be done soon |
| 🔍 | Code present, to verify | | 🟢 | Low — cleanup / consistency |
| 💡 | Optional idea | | ⚪ | Optional — only if needed |

### 📊 Overview

| Section | Done | Open | Next step |
|---|:---:|:---:|---|
| [📦 Stock foundations](#stock) | 9 | 0 | — |
| [🗂️ Categories](#categories) | 3 | 3 | 🔍 Verify the category checks (Scalar) |
| [⚖️ Validators vs SQL](#validators-sql) | 6 | 3 | 🟠 Stock deletion references |
| [🔎 Search by name](#search) | 1 | 2 | — |
| [🧾 DTO validation review](#dto-review) | 6 | 8 | 🔴 Check existing employee passwords |
| [🧪 Tests](#tests) | 3 | 8 | 🟠 Manual tests with Scalar |
| [🧹 API behaviour & code quality](#quality) | 1 | 2 | 🟢 `#warning` in `UpdateStockCommandHandler` |
| [🔐 Security](#security) | 0 | 3 | 🔴 Pkcs vulnerability, stock `[Authorize]` |

---

## 🔥 Next up

> [!IMPORTANT]
> **Priority items, in suggested order :**
> 1. 🔴 [Security : Pkcs vulnerability](#security)
> 2. 🔴 [Security : stock endpoints without authentication](#security)
> 3. 🔴 [Check existing employees with a password shorter than 5 chars](#dto-review)
> 4. 🔍 [Verify the category checks already in the code](#categories)
> 5. 🟠 [Check existing Articles / BikeModels in a category of the wrong domain](#categories)
> 6. 🟠 [Manual tests with Scalar (checklist)](#tests)
> 7. 🟠 [Stock deletion : check the references before deleting](#validators-sql)

---

<a id="stock"></a>

## 📦 Stock foundations

<details>
<summary>✅ <b>9 / 9 done</b> — click to expand</summary>

- [x] Implement stock controllers
- [x] Add stock DTOs
- [x] Implement stock DTO mappers
- [x] Check stock DTOs required fields
- [x] Implement stock DTO validators
- [x] Implement update stock repositories
- [x] Validation for EAN
- [x] Validation for URL
- [x] Async validation of the foreign key ids (entity validators in AppCore, checked against the DB)

</details>

---

<a id="categories"></a>

## 🗂️ Categories

### ⬜ Open

- [ ] 🔍 🔴 **Verify the category checks already in the code** → run the [Categories group of the Scalar checklist](#tests), then tick this item :
  - own parent : `StockCategoryEntityValidator` (`CK_Categories_NotOwnParent`), unit-tested ✔ ;
  - duplicate on add : `StockCategoryRepository.ExistAsync` (Name + Domain + ParentCategoryId, `UQ_Categories_Domain_ParentCategoryId_Name`) ;
  - duplicate on update : `StockCategoryRepository.ExistAndDifAsync`.
- [ ] 🟠 **Existing data : Articles / BikeModels in a category of the wrong domain** — since the new domain rule, such rows can no longer be updated without changing their category. Find them, then fix them (ask before touching the data) :

    ```sql
    SELECT a.Id, a.Name, c.Name AS Category, c.Domain
    FROM Stock.Articles a JOIN Stock.Categories c ON c.Id = a.CategoryId
    WHERE c.Domain <> 'Article';

    SELECT b.Id, b.Name, c.Name AS Category, c.Domain
    FROM Stock.BikeModels b JOIN Stock.Categories c ON c.Id = b.CategoryId
    WHERE c.Domain <> 'Bike';
    ```

### 💡 Optional

- [ ] ⚪ **Domain validation, performance** — replace the in-memory check of child categories (`GetAsync()` + LINQ in `StockCategoryEntityValidator`) with a dedicated SQL query :
  - `EXISTS ... WHERE ParentCategoryId = @Id AND Domain <> @Domain`
  - through a new `IStockCategoryRepository : IStockRepository<Category>` (register it in DI and inject it in the validator).
  - same for the attached items check (`HasAttachedItemsAsync` loads every Article and BikeModel) : `EXISTS (SELECT 1 FROM Stock.Articles WHERE CategoryId = @Id)`, idem for `Stock.BikeModels`.

<details>
<summary>✅ <b>Done</b></summary>

- [x] Getting a category by name when two categories share the same name → `GetByNameAsync/{name}` now returns a list for every stock entity.
- [x] **Article / BikeModel : category domain** — `StockArticleEntityValidator` requires a category of the `Article` domain, `StockBikeModelEntityValidator` one of the `Bike` domain (case-insensitive, checked after the existence check, on add and update) + unit tests.
- [x] **Category : attached items** — `StockCategoryEntityValidator` refuses a domain change while Articles or BikeModels (active or not) are attached. Only checked when the domain really changes (case-insensitive) : a rename stays possible + unit tests.

</details>

---

<a id="validators-sql"></a>

## ⚖️ Validators vs SQL (`Db_Schema_Stock.sql`, `Db_Schema_Persons.sql`)

> [!TIP]
> **Rule of thumb :** a validator may be **stricter** than SQL (clean `400`), but must never be **more permissive** (the SQL exception reaches the client : `500` with the raw SQL message).

### ⬜ Open

- [ ] 🟠 **Stock deletion : check the references before deleting** — today the `DELETE` is sent as is : a row still referenced is refused by a SQL foreign key, and the client gets a `500` with the raw SQL message. Target : `409` with a clear message.
  - Add a check per entity (delete validator or dedicated handler check), with a clear error message :

    | Entity | Still referenced by |
    |---|---|
    | Brand | Articles, BikeModels |
    | Category | child Categories, Articles, BikeModels |
    | VatRate | Articles, BikeModels |
    | Location | BikeUnits |
    | BikeModel | BikeUnits, Images |
    | Article | Images |

  - Later (Shop schema) : Articles, BikeModels and BikeUnits referenced by `Shop.OrderLines`.
- [ ] 🟠 **Customer / Employee : unique email** (`UX_Users_Email` on `Persons.Users`) — not checked before SQL :
  - Add : an email already used by **another** person (different identity) → the insert fails in SQL.
  - Update : no check at all → setting the email of another person fails in SQL.
  - Both end in a `500` with the raw SQL message → check with `GetUserByMail` first and return a clear `AlreadyExists` error.

### 💡 Optional

- [ ] ⚪ **Article / BikeModel : `SalePriceInclVat = 0`** — rejected by the validators, allowed by SQL (`>= 0`).
  - Intentional business rule : avoid selling for free by mistake (free items = discount on the sale).
  - If needed, align SQL on the rule : `SalePriceInclVat > 0` in `CK_Articles_Prices` and `CK_BikeModels_Prices`.

<details>
<summary>✅ <b>6 done</b> — click to expand</summary>

- [x] **Image** : enforce `CK_Images_SingleOwner` (exactly one of `ArticleId` / `BikeModelId`) in the Add/Update DTO validators and `StockImageEntityValidator`.
- [x] **VatRate** : allow `Rate = 0` (0 % VAT exemption, SQL allows `Rate >= 0`).
- [x] **BikeModel** : `PrecisionScale(10, 2)` on both prices in the Update validator (otherwise SQL silently rounds).
- [x] **BikeModel** : `MustBeValidEan13()` instead of the regex (EAN check digit, same as Article).
- [x] **Article / BikeModel** *(decision)* : `PurchasePriceExclVat = 0` allowed, aligned with SQL (`SalePriceInclVat` unchanged).
- [x] **Stock deletion** : `DeleteStockCommandHandler` catches the exceptions (ex : FK violation) and returns a failed `Result` (rollback, `Error` body with the SQL message, `500` since the `FromResult` status codes) instead of an unhandled exception + unit tests.

</details>

---

<a id="search"></a>

## 🔎 Search by name

### 💡 Optional

- [ ] ⚪ **Partial search** — `LIKE '%name%'` instead of exact match on `GetByNameAsync/{name}`.
- [ ] ⚪ **Empty result** — return `200` with an empty list instead of `404` on `GetAsync` and `GetByNameAsync` (harmonize both routes).

<details>
<summary>✅ <b>Done</b></summary>

- [x] **Image** *(decision)* : duplicate `ImageName` allowed (no unique constraint, dead commented check removed from `StockImageRepository`).
  `GetByNameAsync/{name}` now returns a list (exact match, `404` when empty) for every stock entity, instead of throwing (`500`) on duplicates (Image, Article, BikeModel) or returning an arbitrary row (Category).

</details>

---

<a id="dto-review"></a>

## 🧾 DTO validation review (2026-12-07)

### ⬜ Open

> [!WARNING]
> **Data impact :** a password shorter than 5 chars (allowed before by `EmployeeAddDto`) is now **rejected at login**.

- [ ] 🔴 **Existing employees with a password shorter than 5 chars** — they can no longer log in.
  - Cannot be found with SQL : only the Argon2 hash is stored (`PasswordHash`).
  - Options : reset their password (Admin), or relax `LoginRequestDtoValidator` to `NotEmpty` + `MaximumLength` only (common practice : the password policy applies when a password is **set**, not at login).
- [ ] 🟠 **Password best practice** (`#warning` in `ValidatorExtensions.MustBeValidPassword`) — stronger min length / complexity.
  - ⚠️ If the rule becomes stricter, `LoginRequestDto` should only check `NotEmpty` + `MaxLength`, otherwise employees with an older password can no longer log in.
- [ ] 🟠 **`AuthUserUpdatePasswordDto`** — `NewPassword` must be different from `OldPassword`.
- [ ] 🟢 **Consistency : names minimum length** — `Article.Name` has `MinimumLength(2)`, `BikeModel.Name`, `BikeModel.Model` and `Category.Name` have none.
- [ ] 🟢 **Trim string values** (Name, Email…) in the mappers — `"  Shimano  "` is stored with its spaces.
- [ ] 🟢 **`EmployeeAddDtoValidator`** — remove the unused `IDispatcher` (and its usings).
- [ ] 🟢 **Customer / Employee : shared validator** — extract the common `Users` rules (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate) into one validator (`Include(...)`) to avoid divergence.
- [ ] 🟢 **Roles** — `RoleAddDto` / `RoleUpdateDto` are empty and unused → remove them, or implement them with a validator when a Role endpoint is added.

<details>
<summary>✅ <b>6 done</b> — click to expand</summary>

- [x] **Password** : shared rule `MustBeValidPassword()` (5–100 chars) for `EmployeeAddDto`, `LoginRequestDto` and `AuthUserUpdatePasswordDto` (before : an employee could be created with a password rejected at login).
- [x] **Email** : optional for a Customer (send `null` for no email), still required for an Employee (login).
- [x] **Employee** : validation of the `HiredAt` and `ContractEndAt` dates.
- [x] **Employee** : `ContractEndAt >= HiredAt` (one-day contract allowed, same as `CK_Employees_Contract`).
- [x] **Phone** : Belgian and foreign numbers accepted, shared rule `MustBeValidPhoneNumber()` (`+` or `00` prefix, 8 to 15 digits).
- [x] **Category** : `Domain` normalized to the enum name in the Add/Update mappers (`"bike"` → `"Bike"`).

</details>

---

<a id="tests"></a>

## 🧪 Tests

### ⬜ Unit tests

- [ ] 🟠 **Persons validator tests : complete the coverage** (Customer / Employee / Login / UpdatePassword)
  - Today only the rules changed in the review are tested : email, phone, contract, password.
  - Missing : FirstName / LastName / City / ZipCode / Country / VatNumber regex, BirthDate, lengths.

### ⬜ Manual tests with Scalar

> [!NOTE]
> **Setup :** unseal the Vault, run `dotnet watch run --project BikeShopManager.WebApi --no-launch-profile`, open `https://localhost:7105/scalar`.
> Stock routes need no token (`[Authorize]` commented out). Customer / Employee / AuthUser routes : log in with `POST api/Auth/LoginAsync` first.
>
> **Expected status codes :**
>
> | Case | Status |
> |---|:---:|
> | `AddAsync` OK | `200` + new id |
> | `UpdateAsync` OK | `204` |
> | DTO validation error (shape, length, format) | `400` |
> | Not found (route id, name search, empty table) | `404` |
> | Already exists (duplicate on a unique field) | `409` |
> | Entity validator (unknown referenced id, wrong domain, cycle…) | `422` |
> | Wrong credentials / token | `401` |
> | Exception (SQL error…) or operation without effect | `500` |
>
> Every error body is `{ "code": "…", "message": "…" }` (except the DTO validation `400`, a `ValidationProblem`).
>
> Check the **error message** too, not only the status code. Tick a group once all its cases behave as expected.

- [ ] 🔴 **Categories** (`api/Stock/Category`) — also closes the 🔍 item of the [Categories](#categories) section.
  - [ ] Add `{ "name": "Test", "parentCategoryId": null, "domain": "bike" }` → `200`, `GetByIdAsync` shows `"domain": "Bike"` (normalized).
  - [ ] Add the same category a second time → `409` (already exists).
  - [ ] Update a category with the name / parent / domain of another one → `409` (already exists).
  - [ ] Update a category with `parentCategoryId` = its own id → `422` « ParentCategoryId must be different from Category Id. ».
  - [ ] Add a category with an unknown `parentCategoryId` → `422` « ParentCategory id does not exists. ».
  - [ ] Add a `Bike` category under an `Article` parent → `422` « ParentCategory must belong to the same domain. ».
  - [ ] Update a parent with one of its children (or grandchildren) as `parentCategoryId` → `422` « …would create a cycle… ».
  - [ ] Change the domain of a category that has child categories → `422` « …some child categories belong to another domain. ».
  - [ ] Change the domain of a category that holds Articles or BikeModels → `422` « …some Articles or BikeModels are attached to this category. ».
  - [ ] Rename that same category without changing its domain → `204`.
  - [ ] `EnableAsync` / `DisableAsync` of an Article or a BikeModel with an unknown id → `404` (before : no existence check).
- [ ] 🟠 **Article / BikeModel** (`api/Stock/Article`, `api/Stock/BikeModel`)
  - [ ] Add an Article with a `Bike` category → `422` « Category must belong to the Article domain. ».
  - [ ] Add a BikeModel with an `Article` category → `422` « Category must belong to the Bike domain. ».
  - [ ] Update an existing Article / BikeModel to a category of the wrong domain → `422`.
  - [ ] Add with an unknown `categoryId` → `422` « Category id does not exists. » only (no domain error).
  - [ ] Add with valid references and the right domain → `200`.
  - [ ] `GetByIdAsync` of an Article → real `createdAt` / `updatedAt` (before : `0001-01-01T00:00:00`).
  - [ ] `purchasePriceExclVat = 0` → accepted ; `salePriceInclVat = 0` → `400`.
  - [ ] EAN with a wrong check digit (ex : `4006381333932`) → `400` ; valid EAN (ex : `4006381333931`) → accepted.
  - [ ] BikeModel update with a price with 3 decimals (ex : `10.999`) → `400`.
  - [ ] Delete a Brand still used by an Article (`api/Stock/Brand/DeleteAsync/{id}`) → `500` with the SQL message (no unhandled exception), the brand is still there. `409` once the reference check is done.
- [ ] 🟠 **Image** (`api/Stock/Image`)
  - [ ] Both `articleId` and `bikeModelId` set, or none of them → `400`.
  - [ ] Unknown `articleId` / `bikeModelId` → `422`.
  - [ ] Two images with the same `imageName` → both `200`.
- [ ] 🟢 **VatRate / BikeUnit** (`api/Stock/VatRate`, `api/Stock/BikeUnit`)
  - [ ] VatRate with `rate = 0` → `200`.
  - [ ] BikeUnit with an unknown `bikeModelId` or `locationId` → `422`.
- [ ] 🟠 **Search by name** (`GetByNameAsync/{name}`)
  - [ ] The response is a **JSON array**, even with a single result.
  - [ ] Duplicate names (two images, two articles, two bike models, two categories in different domains) → all rows returned, ordered by id (before : `500` or an arbitrary row).
  - [ ] Unknown name → `404`.
- [ ] 🟠 **Customer / Employee** (`api/Customer`, `api/Employee`)
  - [ ] Customer with `"email": null` → accepted ; with `"email": ""` → `400`.
  - [ ] Employee without email → `400`.
  - [ ] Phone numbers `+33 6 12 34 56 78`, `0032 470 12 34 56`, `0470 12.34.56` → accepted ; `12345` → `400`.
  - [ ] Employee with `contractEndAt` = `hiredAt` (one-day contract) → accepted ; `contractEndAt` before `hiredAt` → `400`.
  - [ ] Employee creation with a 4-char password → `400`.
- [ ] 🔴 **Auth** (`api/Auth`, `api/AuthUser`)
  - [ ] Login with a password shorter than 5 chars → `400` (see the [password data warning](#dto-review)).
  - [ ] Login with a valid employee → `200` + token, refresh token cookie set.
  - [ ] `AuthUser/UpdatePasswordAsync` with a new password shorter than 5 chars → `400`.

<details>
<summary>✅ <b>Done</b></summary>

- [x] DTO validator tests : BikeModel, BikeUnit, Brand, Image, Location, VatRate (Add/Update).
- [x] Entity validator tests (AppCore) : Category (own parent, parent exists, same domain, cycles incl. a loop already in the DB, children domain), Image, BikeUnit, BikeModel, Article. Shared helpers : `Fakes/FakeStockRepository<T>`, `TestHelpers/TestEntities`, `TestHelpers/ValidationAssert`.
- [x] DTO mapper tests (WebApi) : every stock Add / Update / Response mapper, Customer, Employee, Role. Shared helper `TestHelpers/MappingAssert` (reflection : every DTO property must be mapped, test data without default values). **Bug found and fixed** : `StockArticleResponseDtoMapper` did not copy `CreatedAt` / `UpdatedAt` (the API returned `0001-01-01`).

</details>

---

<a id="quality"></a>

## 🧹 API behaviour & code quality

### ⬜ Open

- [ ] 🟢 **`#warning` in `UpdateStockCommandHandler`** — the route id is written into `command.Entity.Id` only so that the entity validator knows it is an update.
  - Ex : pass the id to the validator through `ValidationContext.RootContextData`, or give the command the entity with its id already set.
- [ ] 🟢 **`cancellationToken` ignored** — `StockArticleRepository.GetAsync` and `StockBikeModelRepository.GetAsync` call `QueryAsync(sql, transaction:)` without `CommandDefinition` : use `new CommandDefinition(sql, null, _dbSession.Transaction, cancellationToken: cancellationToken)` like the other queries.

<details>
<summary>✅ <b>Done</b></summary>

- [x] **HTTP status codes** : `ControllerBaseExtensions.FromError` / `ToStatusCode` choose the status from the error code : `404` NotFound / TableIsEmpty, `409` AlreadyExists, `422` ValidationError (entity validators), `400` InvalidPassword, `401` AuthError, `500` Exception and operations without effect. Used by `FromResult` and by every controller (no more direct `NotFound(error)`). Stock `Enable` / `Disable` now check that the id exists (`404` instead of `500`). Unit tests, including a check that every error of the catalogs has an explicit mapping.

</details>

---

<a id="security"></a>

## 🔐 Security

> [!CAUTION]
> **NuGet vulnerability** — `System.Security.Cryptography.Pkcs 9.0.18`, transitive dependency of `Microsoft.Data.SqlClient 7.1.1` (WebApi and WebApi.Test).

- [ ] 🔴 **Fix the Pkcs vulnerability**
  - 🔴 High : `NU1903` — [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx)
  - 🟠 Moderate : `NU1902` — [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7)
  - **Fix :** update `Microsoft.Data.SqlClient` if a newer version pulls a patched Pkcs, otherwise add an explicit `PackageReference` to a patched `System.Security.Cryptography.Pkcs`.
  - **Check :** `dotnet list package --vulnerable --include-transitive`
- [ ] 🔴 **Stock endpoints without authentication** — `[Authorize]` is commented out in `StockControllerBase` and `StockActivableControllerBase`, and missing on the `AddAsync` / `UpdateAsync` of the 8 concrete stock controllers : anyone can add, update, delete, enable or disable stock without a token.
  - Restore the attributes (roles : read for `Admin, Manager, Seller, Mechanic`, write to decide), then re-run the Scalar checklist logged in.
- [ ] 🟠 **Raw exception messages returned to the client** — handlers turn every exception into `Error(Error.Exception.Code, exception.Message)` : SQL messages (tables, constraints, values) reach the client.
  - Log the exception (Serilog) and return a generic message ; keep the details in the logs only.
