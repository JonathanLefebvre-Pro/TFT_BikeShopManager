# Database reference

SQL Server 2019, database `bikeshopmanager`, accessed with Dapper (raw SQL).
Scripts : `Database/init/init_{Persons,Stock,Shop}.sql` at the repo root, run in that order by `Database/init/init.sql` (idempotent, `IF OBJECT_ID(...) IS NULL`). Description in `Database/readme.md` (in French), diagrams in `Database/Diagrams/`.
The scripts are the **source of truth** for constraints : re-read the relevant `CREATE TABLE` before
changing a validator or a query, because this summary can lag behind.

## Contents
1. Conventions
2. Persons schema (implemented)
3. Stock schema (implemented)
4. Shop schema (planned, no code yet)
5. Validator ↔ SQL checklist

## 1. Conventions

- `Id INT IDENTITY(1,1)` primary key on every table (except `EmployeeRoles`, composite key).
- `CreatedAt` / `UpdatedAt` : `DATETIME2 DEFAULT SYSUTCDATETIME()`. Repositories set `UpdatedAt = DateTime.UtcNow` on update.
- Money : `DECIMAL(10,2)` in Stock, `DECIMAL(12,2)` in Shop; VAT rate `DECIMAL(5,2)`.
- Enum-like columns : `NVARCHAR` + `CHECK (... IN (...))`, mapped to a C# enum but stored as the **name** string.
- Constraint names : `PK_`, `FK_`, `UQ_` (unique constraint), `UX_` (filtered unique index), `CK_` (check), `DF_` (default), `IX_` (index).
- Soft activation : `IsActive BIT DEFAULT 1` on Articles, BikeModels, Customers, Employees (Enable / Disable endpoints).
- Comparisons follow the default collation (case-insensitive, trailing spaces ignored).

## 2. Persons schema (implemented)

| Table | Key columns and constraints |
|---|---|
| `Users` | FirstName / LastName `NVARCHAR(100)` NOT NULL; Email `NVARCHAR(256)` NULL with `UX_Users_Email` (filtered unique); PhoneNumber (20), Address (200), City (50), ZipCode (10), Country (50) NULL; BirthDate `DATE` NULL; AllowMarketing `BIT` |
| `Customers` | UserId → Users (`UQ_Customers_UserId`, 1-1); VatNumber `NVARCHAR(20)` NULL; IsActive |
| `Employees` | UserId → Users (1-1); PasswordHash (255), SecurityStamp (64); AccessFailedCount, LockoutEnd; HiredAt `DATE` NOT NULL; ContractEndAt `DATE` NULL; `CK_Employees_Contract (ContractEndAt IS NULL OR ContractEndAt >= HiredAt)`; IsActive |
| `Roles` | Name / NormalizedName `NVARCHAR(50)` unique. Seeded : Admin, Manager, Seller, Mechanic |
| `EmployeeRoles` | (EmployeeId, RoleId) composite PK |
| `RefreshTokens` | EmployeeId → Employees (`ON DELETE CASCADE`); TokenHash unique; ExpiresAt, RevokedAt, ReplacedByTokenHash |

Customer and Employee DTOs carry the `Users` fields; the email is the employee **login** (required for an employee, optional for a customer).

## 3. Stock schema (implemented)

| Table | Key columns and constraints |
|---|---|
| `VatRates` | Label `NVARCHAR(50)` `UQ_VatRates_Label`; Rate `DECIMAL(5,2)` `CK_VatRates_Rate (0..100)` |
| `Brands` | Name `NVARCHAR(50)` `UQ_Brands_Name` |
| `Categories` | Name (50), Description (255) NULL, ParentCategoryId → Categories NULL, Domain (50); `UQ_Categories_Domain_ParentCategoryId_Name`; `CK_Categories_Domain IN ('Article','Bike')`; `CK_Categories_NotOwnParent` |
| `Locations` | Name `NVARCHAR(50)` `UQ_Locations_Name` |
| `Articles` | Name (100), BrandId, Description (255) NULL, CategoryId, VatRateId; PurchasePriceExclVat / SalePriceInclVat `DECIMAL(10,2)` `CK_Articles_Prices (>= 0)`; AvailableQuantity / MinQuantity `INT DEFAULT 0`, MaxQuantity NULL, `CK_Articles_Quantities (>= 0, MaxQuantity IS NULL OR >= MinQuantity)`; EAN `NVARCHAR(13)` NULL `CK_Articles_EAN` (digits) + `UX_Articles_EAN`; IsActive |
| `BikeModels` | Name (100), BrandId, Model (100), Description (255) NULL, CategoryId, VatRateId; prices `DECIMAL(10,2)` `CK_BikeModels_Prices (>= 0)`; EAN like Articles (`UX_BikeModels_EAN`); IsActive |
| `BikeUnits` | BikeModelId, SerialNumber (100) `UQ_BikeUnits_SerialNumber`, LocationId; Status (50) `DEFAULT 'InStock'` `CK_BikeUnits_Status IN ('InStock','Reserved','Sold')` |
| `Images` | ArticleId NULL, BikeModelId NULL, Url (255), ImageName (100, **not unique** on purpose); `CK_Images_SingleOwner` (exactly one owner) |

Name uniqueness matters for `GetByNameAsync` : unique for Brand, VatRate (Label), Location, BikeUnit (SerialNumber); **not** unique for Article, BikeModel, Category (unique only with Domain + Parent), Image. That is why the by-name search returns a list.

Business rules stricter than SQL (intentional) : `SalePriceInclVat > 0`; Article `SalePriceInclVat >= PurchasePriceExclVat`; Article `AvailableQuantity <= MaxQuantity`; EAN-13 check digit; Category domain consistency with parent / children and no cycles (entity validator).

## 4. Shop schema (planned, no C# code yet)

Quote → order → delivery note → sale / invoice → payments workflow (see `Database/readme.md` features list).

| Table | Notes |
|---|---|
| `Orders` | CustomerId, EmployeeId, Status, QuoteNumber (unique), CommandNumber, QuoteValidUntil, ConfirmedAt |
| `OrderLines` | OrderId, Type, ArticleId / BikeModelId / BikeUnitId NULL, Label, Quantity `> 0`, UnitPriceExclVat `DECIMAL(12,2)`, VatRateId, Status |
| `DeliveryNotes` | OrderId (unique), Status, CustomerNotifiedDate |
| `Sales` | CustomerId NULL (counter sale), EmployeeId, DeliveryNoteId NULL, Status (CHECK still to write), totals `DECIMAL(12,2)`, SaleDate |
| `SaleLines` | SaleId, Label, Quantity `> 0`, UnitPriceExclVat, VatRate (copied value, not a FK), ArticleId / BikeUnitId NULL — FKs not declared yet |
| `Invoices` | InvoiceNumber (20) unique, Status, IssuedDate — continuous numbering, immutable invoice |
| `Payments` | SaleId / OrderId NULL, Amount `> 0`, PaymentMethod, PaymentDate — deposits + final payment |
| `AuditLogs` | EmployeeId, Action, EntityName, EntityId, Details, IpAddress |

The Shop script is a draft : several FKs and CHECKs are missing. Flag them when this area starts.

## 5. Validator ↔ SQL checklist

For each property of a DTO, against its column :
1. `NOT NULL` → `NotEmpty()` (strings) or a non-nullable C# type; `NULL` → nullable type, rules must accept `null`.
2. `NVARCHAR(n)` → `MaximumLength(n)` (or stricter).
3. `DECIMAL(p,s)` → `PrecisionScale(p, s, true)` (otherwise SQL silently rounds).
4. `CHECK` → same rule (or stricter) with a `// SQL : CK_...` comment.
5. `UNIQUE` → duplicate check in the repository (`ExistAsync` / `ExistAndDifAsync`), not in the DTO validator.
6. `FOREIGN KEY` → `GreaterThan(0)` in the DTO validator + existence check in the entity validator.
