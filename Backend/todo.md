# 🚲 BikeShopManager — Backend To-Do

> **Last update :** 2026-12-07 &nbsp;·&nbsp; **Progress :** `███████████░░░░░░░░░` **23 / 44 done (52 %)**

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
| [📦 Stock foundations](#stock) | 10 | 0 | — |
| [🗂️ Categories](#categories) | 1 | 5 | 🔍 Verify duplicate / own-parent checks |
| [⚖️ Validators vs SQL](#validators-sql) | 5 | 1 | — |
| [🔎 Search by name](#search) | 1 | 2 | — |
| [🧾 DTO validation review](#dto-review) | 5 | 8 | 🔴 Check existing employee passwords |
| [🧪 Tests](#tests) | 1 | 4 | 🟠 Entity validator tests (AppCore) |
| [🔐 Security](#security) | 0 | 1 | 🔴 Pkcs vulnerability |

---

## 🔥 Next up

> [!IMPORTANT]
> **Priority items, in suggested order :**
> 1. 🔴 [Security : Pkcs vulnerability](#security)
> 2. 🔴 [Check existing employees with a password shorter than 5 chars](#dto-review)
> 3. 🔍 [Verify the category checks already in the code](#categories)
> 4. 🟠 [Entity validator tests (AppCore)](#tests)
> 5. 🟠 [Manual tests with Scalar](#tests)

---

<a id="stock"></a>

## 📦 Stock foundations

<details>
<summary>✅ <b>10 / 10 done</b> — click to expand</summary>

- [x] Implement stock controllers
- [x] Add stock DTOs
- [x] Implement stock DTO mappers
- [x] Check stock DTOs required fields
- [x] Implement stock DTO validators
- [x] Implement update stock repositories
- [x] Validation for EAN
- [x] Validation for URL
- [x] Validation for Employee `HiredAt` and `ContractEndAt` dates
- [x] Async validation for Ids on DTOs (contact the DB to check if the Id exists)

</details>

---

<a id="categories"></a>

## 🗂️ Categories

### ⬜ Open

- [ ] 🔍 🔴 **Own parent check** — `CHECK (ParentCategoryId IS NULL OR ParentCategoryId <> Id)`
  - Rule found in `StockCategoryEntityValidator` (`parentId != category.Id`) → verify with Scalar, then check it.
- [ ] 🔍 🔴 **Add a category that already exists** → unique key violation
  - Ex : `vtt` already exists in the `bike` or `article` domain.
  - Duplicate check found in `StockCategoryRepository.ExistAsync` (Name + Domain + ParentCategoryId) → verify with Scalar, then check it.

    ```json
    {
      "name": "vtt",
      "description": null,
      "parentCategoryId": null,
      "domain": "bike"
    }
    ```

- [ ] 🔍 🔴 **Update a category** with the same name, parent id and domain as an existing one → verify with Scalar.

### 💡 Optional

- [ ] ⚪ **Domain validation, performance** — replace the in-memory check of child categories (`GetAsync()` + LINQ in `StockCategoryEntityValidator`) with a dedicated SQL query :
  - `EXISTS ... WHERE ParentCategoryId = @Id AND Domain <> @Domain`
  - through a new `IStockCategoryRepository : IStockRepository<Category>` (register it in DI and inject it in the validator).
- [ ] ⚪ **Domain validation, attached items** — prevent changing the domain of a category that still has Articles or BikeModels attached.

<details>
<summary>✅ <b>Done</b></summary>

- [x] Getting a category by name when two categories share the same name → `GetByNameAsync/{name}` now returns a list for every stock entity.

</details>

---

<a id="validators-sql"></a>

## ⚖️ Validators vs SQL (`Db_Schema_Stock.sql`)

> [!TIP]
> **Rule of thumb :** a validator may be **stricter** than SQL (clean `400`), but must never be **more permissive** (SQL exception → `500`).

### 💡 Optional

- [ ] ⚪ **Article / BikeModel : `SalePriceInclVat = 0`** — rejected by the validators, allowed by SQL (`>= 0`).
  - Intentional business rule : avoid selling for free by mistake (free items = discount on the sale).
  - If needed, align SQL on the rule : `SalePriceInclVat > 0` in `CK_Articles_Prices` and `CK_BikeModels_Prices`.

<details>
<summary>✅ <b>5 done</b> — click to expand</summary>

- [x] **Image** : enforce `CK_Images_SingleOwner` (exactly one of `ArticleId` / `BikeModelId`) in the Add/Update DTO validators and `StockImageEntityValidator`.
- [x] **VatRate** : allow `Rate = 0` (0 % VAT exemption, SQL allows `Rate >= 0`).
- [x] **BikeModel** : `PrecisionScale(10, 2)` on both prices in the Update validator (otherwise SQL silently rounds).
- [x] **BikeModel** : `MustBeValidEan13()` instead of the regex (EAN check digit, same as Article).
- [x] **Article / BikeModel** *(decision)* : `PurchasePriceExclVat = 0` allowed, aligned with SQL (`SalePriceInclVat` unchanged).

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

- [ ] 🔴 **Check existing employees** — find passwords shorter than 5 chars and reset them.
- [ ] 🟠 **Password best practice** (`#warning` in `ValidatorExtensions.MustBeValidPassword`) — stronger min length / complexity.
  - ⚠️ If the rule becomes stricter, `LoginRequestDto` should only check `NotEmpty` + `MaxLength`, otherwise employees with an older password can no longer log in.
- [ ] 🟠 **`AuthUserUpdatePasswordDto`** — `NewPassword` must be different from `OldPassword`.
- [ ] 🟢 **Consistency : names minimum length** — `Article.Name` has `MinimumLength(2)`, `BikeModel.Name`, `BikeModel.Model` and `Category.Name` have none.
- [ ] 🟢 **Trim string values** (Name, Email…) in the mappers — `"  Shimano  "` is stored with its spaces.
- [ ] 🟢 **`EmployeeAddDtoValidator`** — remove the unused `IDispatcher` (and its usings).
- [ ] 🟢 **Customer / Employee : shared validator** — extract the common `Users` rules (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate) into one validator (`Include(...)`) to avoid divergence.
- [ ] 🟢 **Roles** — `RoleAddDto` / `RoleUpdateDto` are empty and unused → remove them, or implement them with a validator when a Role endpoint is added.

<details>
<summary>✅ <b>5 done</b> — click to expand</summary>

- [x] **Password** : shared rule `MustBeValidPassword()` (5–100 chars) for `EmployeeAddDto`, `LoginRequestDto` and `AuthUserUpdatePasswordDto` (before : an employee could be created with a password rejected at login).
- [x] **Email** : optional for a Customer (send `null` for no email), still required for an Employee (login).
- [x] **Employee** : `ContractEndAt >= HiredAt` (one-day contract allowed, same as `CK_Employees_Contract`).
- [x] **Phone** : Belgian and foreign numbers accepted, shared rule `MustBeValidPhoneNumber()` (`+` or `00` prefix, 8 to 15 digits).
- [x] **Category** : `Domain` normalized to the enum name in the Add/Update mappers (`"bike"` → `"Bike"`).

</details>

---

<a id="tests"></a>

## 🧪 Tests

### ⬜ Unit tests

- [ ] 🟠 **Entity validator tests (AppCore)** — mock `IStockRepository` (hand-written fakes) :
  - **Category** : own parent, parent exists, same domain, cycles, children domain
  - **Image**, **BikeUnit**, **BikeModel**
- [ ] 🟠 **Persons validator tests : complete the coverage** (Customer / Employee / Login / UpdatePassword)
  - Today only the rules changed in the review are tested : email, phone, contract, password.
  - Missing : FirstName / LastName / City / ZipCode / Country / VatNumber regex, BirthDate, lengths.

### ⬜ Manual tests with Scalar

- [ ] 🟠 **Image, BikeModel, BikeUnit and Article** endpoints.
- [ ] 🟠 **`GetByNameAsync/{name}`** — the response is now a **JSON array** : check with duplicate names (Image, Article, BikeModel, Category).

<details>
<summary>✅ <b>Done</b></summary>

- [x] DTO validator tests : BikeModel, BikeUnit, Brand, Image, Location, VatRate (Add/Update).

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
