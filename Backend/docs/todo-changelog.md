# 📜 Changelog du backend

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📍 **Changelog** | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-scalar-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 8 · 🟢 10 · ⚪ 4</sub> | <sub>8 tâches détaillées</sub> | <sub>51 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Ce qui a été fait, du plus récent au plus ancien.

## 2026-12-14

### ✅ Validation et règles métier

- [x] **Email unique client / employé vérifié avant le SQL** — nouvelle erreur `UserError.AlreadyExists` (`409`) au lieu d'un `500` sur `UX_Users_Email`. Ajout : email d'une autre identité refusé avant `CreateUser`, et `CustomerError.AlreadyExists` si la personne est déjà cliente, même désactivée (`AddCustomerCommandHandler`, `AddEmployeeCommandHandler`). Modification : email d'un autre utilisateur refusé avant `UpdateUser` (`UpdateCustomerCommandHandler`, `UpdateEmployeeCommandHandler`, qui vérifie aussi le rôle en premier, comme l'ajout). Tests : `AddCustomerCommandHandlerTest`, `UpdateCustomerCommandHandlerTest`, `UpdateEmployeeCommandHandlerTest`, un cas de plus dans `AddEmployeeCommandHandlerTest`, fake `FakeCustomerRepository`. `dotnet build` et `dotnet test BikeShopManager.WebApi.slnx` OK ; pas vérifié dans Scalar.

## 2026-12-10

### 🔒 Sécurité

- [x] **`[Authorize]` remis sur les routes du stock** — lecture : `Admin, Manager, Seller, Mechanic` ; ajout, modification, activation et désactivation : `Admin, Manager, Seller` ; suppression : `Admin` (`StockControllerBase`, `StockActivableControllerBase`, 8 contrôleurs du stock). Rôles de l'activation décidés le jour même. Reste à vérifier dans [Scalar](test-scalar-checklist.md#stock-roles).

## 2026-12-09

### 🗄️ Base de données

- [x] **Contraintes du schéma Shop corrigées** — `init_Shop.sql` : montants en `DECIMAL(10,2)` comme le stock ; clés étrangères ajoutées (`OrderLines.VatRateId`, `SaleLines.SaleId/ArticleId/BikeUnitId`, `Payments.SaleId/OrderId`) ; contraintes nommées (`CK_OrderLines_Quantity`, `CK_SaleLines_Quantity`, `CK_Payments_Amount`, `UQ_Invoices_InvoiceNumber`) ; nouveaux `CK_SaleLines_SingleProduct`, `CK_Payments_Reference` et index unique filtré `UX_Orders_CommandNumber` ; virgules en trop retirées. Diagrammes régénérés. Revue Shop : points 1.2, 1.6, 1.9 réduits, 1.11 clos.
- [x] **`Database/readme.md` aligné sur les scripts SQL** — conventions réécrites (nommage, types, préfixes des contraintes et index), tables Persons et Stock décrites avec les vrais noms de colonnes et contraintes.
- [x] **`init_Shop.sql` idempotent** — schéma créé seulement s'il n'existe pas, chaque `CREATE TABLE` protégé par `IF OBJECT_ID(...) IS NULL`, comme Persons et Stock. Définition des tables inchangée.
- [x] **Base renommée `BikeShopManagerWebApp` → `bikeshopmanager`** — `Database/init/init*.sql` (aligné sur `DB_NAME` de `compose.yml`), secret OpenBao `bikeshopmanager/db` et docs (Database/readme, Backend/readme, skill backend). Diagrammes régénérés.
- [x] **Scripts SQL et diagrammes déplacés à la racine** — `sql/` → `Database/init/` (`init.sql`, `init_{Persons,Stock,Shop}.sql`), les anciens `Db_Schema_*.sql` sont supprimés, et les diagrammes sont dans `Database/Diagrams/`. `compose.yml`, `GenerateDiagrams.cs` et les docs (README racine et backend, readme Infrastructure, revue Shop, skills) ont été mis à jour.

## Historique jusqu'au 2026-12-08 (par thème)

*Entrées reprises de l'ancien `todo.md` lors de sa réorganisation, rangées par thème du todo.*

<a id="bug"></a>

### 🐞 Bug

- [x] **Recherche par nom : doublons** — `GetByNameAsync/{name}` renvoie maintenant une liste (correspondance exacte, `404` si vide) pour toutes les entités du stock, au lieu de lever une exception (`500`) sur les doublons (Image, Article, BikeModel) ou de renvoyer une ligne au hasard (Category, par exemple deux catégories de même nom).
- [x] **Seeder de l'admin : `UQ_Employees_UserId` violée à chaque démarrage** *(2026-12-08)* — `AddEmployeeCommandHandler` renvoie `EmployeeError.AlreadyExists` (`409`) si le `User` existant est déjà employé, avant toute insertion (protège aussi `api/Employee/AddAsync`), et vérifie le rôle avant d'insérer l'employé. `AdminSeederHostedService` lit le `Result` et logue `Information` (admin créé / déjà présent) ou `Error` (code + message). Tests unitaires `AddEmployeeCommandHandlerTest` + fakes `FakeUserRepository`, `FakeEmployeeRepository`, `FakeRoleRepository`, `FakeEmployeeRoleRepository`. Vérifié au redémarrage (`[INF] The admin employee already exists.`) et dans Scalar (`409`, `200` avec un client existant, `404` pour un rôle inconnu).
- [x] **Suppression dans le stock** : `DeleteStockCommandHandler` attrape les exceptions (ex : violation de clé étrangère) et renvoie un `Result` en échec (annulation de la transaction, corps `Error` avec le message SQL, `500` depuis les codes HTTP de `FromResult`) au lieu d'une exception non gérée + tests unitaires.

<a id="security"></a>

### 🔒 Sécurité

- [x] **Messages d'exception bruts renvoyés au client** : une exception attrapée par un handler devient `Error.Exception` avec un message générique ; l'exception est gardée dans `Result.Exception` et écrite dans les logs (avec la pile d'appels) par `LoggingDispatcherDecorator`. Les exceptions non gérées sont rattrapées par `GlobalExceptionHandler` (`UseExceptionHandler`) : log + `500` avec le même corps `{ code, message }` ; une requête annulée par le client n'est pas traitée comme une erreur. Tests unitaires.
- [x] **Faille Bcl.Cryptography** *(2026-12-10)* (`NU1903` haute — [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg), CVE-2026-128145, déni de service, publiée le 2026-12-10) : `Microsoft.IdentityModel.Tokens` 8.25.0 (dernière version) embarque `Microsoft.Bcl.Cryptography` 10.0.2 (vulnérable de 10.0.0 à 10.0.15). Référence directe à **10.0.16** ajoutée dans `BikeShopManager.AppCore.csproj` (propagée à tous les projets). À retirer quand `Microsoft.IdentityModel.Tokens` embarquera une version corrigée (vérifier avec `dotnet nuget why <csproj> Microsoft.Bcl.Cryptography`). `dotnet list package --vulnerable --include-transitive` : plus aucun paquet vulnérable.
- [x] **Faille Pkcs** (`NU1903` haute — [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx), `NU1902` modérée — [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7)) : `Microsoft.Data.SqlClient` 7.1.1 → **7.1.2** (version corrective), qui embarque `System.Security.Cryptography.Pkcs` 9.0.21 au lieu de 9.0.18. `dotnet list package --vulnerable --include-transitive` : plus aucun paquet vulnérable.

<a id="validation"></a>

### ✅ Validation et règles métier

- [x] Champs obligatoires des DTO du stock
- [x] Validateurs des DTO du stock
- [x] Validation de l'EAN
- [x] Validation de l'URL
- [x] Validation asynchrone des ids des clés étrangères (validateurs d'entité dans AppCore, vérifiés en base)
- [x] **Article / modèle : domaine de la catégorie** — `StockArticleEntityValidator` exige une catégorie du domaine `Article`, `StockBikeModelEntityValidator` une catégorie du domaine `Bike` (sans tenir compte de la casse, après la vérification d'existence, à l'ajout et à la modification) + tests unitaires.
- [x] **Catégorie : éléments rattachés** — `StockCategoryEntityValidator` refuse un changement de domaine tant que des articles ou des modèles (actifs ou non) sont rangés dans la catégorie. Vérifié seulement si le domaine change vraiment (sans tenir compte de la casse) : un renommage reste possible + tests unitaires.
- [x] **Suppression dans le stock : vérifier les références avant de supprimer** *(2026-12-08)* — `DeleteStockCommandHandler` vérifie dans l'ordre : existence (`ExistAsync` → `404`, contrôle retiré du contrôleur), références (`GetReferencesAsync` → `StockError<T>.InUse` → `409`), puis `DELETE`. Corps de la `409` : `{ "code": "StockBrandError.InUse", "message": "Brand is used by 3 Articles, 1 BikeModels !", "errors": { "Articles": ["3"], "BikeModels": ["1"] } }`. `"InUse"` ajouté à `ToStatusCode`. `IStockRepository.GetReferencesAsync` : version de base vide (Image, BikeUnit), redéfinie avec un `COUNT` par table (`UNION ALL`) dans Brand (Articles, BikeModels), Category (sous-catégories `Categories`, Articles, BikeModels), VatRate (Articles, BikeModels), Location (BikeUnits), BikeModel (BikeUnits, Images), Article (Images). Le `catch` reste un filet de sécurité (ligne ajoutée entre la vérification et le `DELETE` → `500`). `DeleteAsync` / `ExistAsync` de la base passent maintenant le `cancellationToken`. Tests unitaires : `DeleteStockCommandHandlerTest`, `StockErrorTest`, `ControllerBaseExtensionsTest`. **Requêtes SQL pas encore vérifiées dans Scalar** : voir le groupe [Suppression dans le stock](test-scalar-checklist.md#delete) des tests manuels.
- [x] **Image** : respect de `CK_Images_SingleOwner` (exactement un de `ArticleId` / `BikeModelId`) dans les validateurs de DTO Add/Update et dans `StockImageEntityValidator`.
- [x] **Taux de TVA** : `Rate = 0` autorisé (exonération à 0 %, le SQL autorise `Rate >= 0`).
- [x] **Modèle** : `PrecisionScale(10, 2)` sur les deux prix dans le validateur Update (sinon le SQL arrondit sans rien dire).
- [x] **Modèle** : `MustBeValidEan13()` au lieu de l'expression régulière (chiffre de contrôle de l'EAN, comme pour Article).
- [x] **Article / modèle** *(décision)* : `PurchasePriceExclVat = 0` autorisé, aligné sur le SQL (`SalePriceInclVat` inchangé).
- [x] **Image** *(décision)* : les doublons de `ImageName` sont autorisés (pas de contrainte d'unicité, vérification commentée et inutile retirée de `StockImageRepository`).
- [x] **Mot de passe** *(décision)* : règle volontairement simple pour faciliter le développement, `MustBeValidPassword()` = obligatoire, 5 à 100 caractères, sans règle de complexité. Elle est commune à `EmployeeAddDto`, `LoginRequestDto` et `AuthUserUpdatePasswordDto` (avant : un employé pouvait être créé avec un mot de passe refusé à la connexion). La base est vidée régulièrement : pas de reprise des anciens mots de passe.
- [x] **Email** : facultatif pour un client (envoyer `null` pour ne pas en mettre), toujours obligatoire pour un employé (connexion).
- [x] **Employé** : validation des dates `HiredAt` et `ContractEndAt`.
- [x] **Employé** : `ContractEndAt >= HiredAt` (contrat d'un jour autorisé, comme `CK_Employees_Contract`).
- [x] **Téléphone** : numéros belges et étrangers acceptés, règle commune `MustBeValidPhoneNumber()` (préfixe `+` ou `00`, 8 à 15 chiffres).
- [x] **Catégorie** : `Domain` normalisé avec le nom exact de l'enum dans les mappers Add/Update (`"bike"` → `"Bike"`).

<a id="tests"></a>

### 🧪 Tests

- [x] Tests des validateurs de DTO du stock : Article, BikeModel, BikeUnit, Brand, Category, Image, Location, VatRate (Add/Update).
- [x] Tests des handlers et du pipeline (AppCore) : `GetStockQueryHandlerTest`, `GetStockByNameQueryHandlerTest`, `UpdateStockCommandHandlerTest`, `DeleteStockCommandHandlerTest`, `EnableDisableStockCommandHandlerTest`, `AddEmployeeCommandHandlerTest`, `LoggingDispatcherDecoratorTest`, `StockErrorTest`. WebApi : `ControllerBaseExtensionsTest`, `GlobalExceptionHandlerTest`.
- [x] Tests d'égalité des entités du stock (Domain) : les 8 entités (`EqualityCheck_*_Test`).
- [x] Tests des validateurs d'entité (AppCore) : Category (propre parent, parent existant, même domaine, cycles y compris une boucle déjà en base, domaine des sous-catégories), Image, BikeUnit, BikeModel, Article. Outils partagés : `Fakes/FakeStockRepository<T>`, `TestHelpers/TestEntities`, `TestHelpers/ValidationAssert`.
- [x] Tests des mappers de DTO (WebApi) : tous les mappers Add / Update / Response du stock, Customer, Employee, Role. Outil partagé `TestHelpers/MappingAssert` (réflexion : chaque propriété du DTO doit être mappée, données de test sans valeur par défaut). **Bug trouvé et corrigé** : `StockArticleResponseDtoMapper` ne copiait pas `CreatedAt` / `UpdatedAt` (l'API renvoyait `0001-01-01`).

<a id="api"></a>

### 🌐 API

- [x] **Liste vide → `200 []`** *(décision)* : `GetStockQueryHandler` (table vide) et `GetStockByNameQueryHandler` (aucune correspondance) renvoient une liste vide au lieu de `404`, les deux routes sont harmonisées. Tests unitaires.
- [x] **Formats d'erreur documentés** dans le `readme.md` (section « Contrat de l'API ») : `ValidationProblem` pour la `400` des DTO, `{ code, message }` pour le reste, correspondance type d'erreur → statut HTTP.
- [x] **Détails des erreurs des validateurs d'entité** *(2026-12-08)* : `StockError<T>.FromValidation` ne met plus les erreurs dans `message` sous forme de texte (les retours à la ligne apparaissaient en `\n` dans Scalar), mais dans une nouvelle propriété `Errors` (`IDictionary<string, string[]>?`, optionnelle) du record `Error`, avec un message fixe (« … entity validation failed ! »). Corps de la `422` : `{ code, message, errors: { "Champ": ["…"] } }`, même forme que le `ValidationProblem` des DTO ; `errors` est omis des autres erreurs (`JsonIgnore` `WhenWritingNull`). Tests de `UpdateStockCommandHandlerTest` adaptés (détail cherché dans `Errors`). Le `readme.md` (« détails dans `message` ») sera mis à jour lors de sa revue.
- [x] **Codes HTTP** : `ControllerBaseExtensions.FromError` / `ToStatusCode` choisissent le code d'après le code d'erreur : `404` NotFound / TableIsEmpty, `409` AlreadyExists, `422` ValidationError (validateurs d'entité), `400` InvalidPassword, `401` AuthError, `500` Exception et opérations sans effet. Utilisé par `FromResult` et par tous les contrôleurs (plus de `NotFound(error)` en dur). `Enable` / `Disable` du stock vérifient maintenant que l'id existe (`404` au lieu de `500`). Tests unitaires, dont un qui vérifie que chaque erreur des catalogues a une correspondance explicite.

<a id="code"></a>

### 🧩 Code

- [x] **`EmployeeAddDtoValidator`** : `IDispatcher` inutilisé retiré (et ses `using`), `EmployeeAddDtoValidatorTest` adapté (`new()`).
- [x] **`cancellationToken` transmis** : `StockArticleRepository.GetAsync` et `StockBikeModelRepository.GetAsync` passent maintenant par `new CommandDefinition(..., cancellationToken: cancellationToken)`, comme les autres requêtes.
- [x] **`#warning` dans `UpdateStockCommandHandler`** *(2026-12-08)* : le handler ne modifie plus `command.Entity.Id`. Il passe l'id de la route au validateur d'entité via `ValidationContext.RootContextData["Id"]`. `StockCategoryEntityValidator` (le seul validateur qui a besoin de l'id de l'entité) le lit avec `GetIdFromContext` (repli sur `Entity.Id` si le contexte ne le contient pas) pour toutes ses règles : propre parent, cycle, domaine des sous-catégories, éléments rattachés. Tests unitaires : les tests d'update de `StockCategoryEntityValidatorTest` passent l'id par le contexte avec une entité `Id = 0` (comme le mapper), un test vérifie que l'id du contexte est prioritaire sur `Entity.Id`, et `UpdateStockCommandHandlerTest` couvre le handler (succès, `NotFound`, `AlreadyExists`, validation avec l'id de la commande, exception). `FakeStockRepository<T>` implémente maintenant `UpdateAsync` et `ExistAndDifAsync`.
- [x] **Décorateur de logging du dispatcher** : le log des exceptions (`Result.Exception`) est sorti de `TransactionalDispatcherDecorator` (revenu à son seul rôle : transaction des commandes, requêtes transmises directement) dans `LoggingDispatcherDecorator`. Composition dans `AddApplicationServices` : `Logging` → `Transactional` → `Dispatcher` (log après la fin de la transaction, rollback compris). Une exception levée par le commit / rollback n'est pas attrapée par le décorateur : elle remonte à `GlobalExceptionHandler`, qui la logue (pas de double log). Tests unitaires avec `Fakes/FakeDispatcher` et `Fakes/RecordingLogger<T>` : résultat transmis sans modification, une erreur loguée avec l'exception et le nom de la requête, rien de logué en cas de succès ou d'échec sans exception.

<a id="database"></a>

### 🗄️ Base de données

- [x] **Diagrammes de la base** (2026-12-08) : `docs/database/schema.drawio` (draw.io : vue d'ensemble + un onglet par schéma) et `docs/database/schema.dbml` (dbdiagram.io), générés depuis les scripts `Db_Schema_*.sql` par `dotnet run docs/database/GenerateDiagrams.cs`. Les colonnes de référence sans contrainte FK apparaissent en rouge (`FK?`). Voir `docs/database/README.md`.

<a id="features"></a>

### 💡 Fonctionnalités

- [x] Contrôleurs du stock
- [x] DTO du stock
- [x] Mappers des DTO du stock
- [x] Mise à jour dans les repositories du stock
