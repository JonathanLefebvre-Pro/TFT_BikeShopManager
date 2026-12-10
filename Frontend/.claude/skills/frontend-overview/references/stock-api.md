# API Stock (backend) : contrat consommé par le frontend

Relevé depuis `https://bikeshopmanager-api:7105/openapi/v1.json` le 2026-12-09 ; DTOs de retour fournis par l'utilisateur (code C#) le même jour. Ce contrat peut évoluer : le revérifier avant d'implémenter.

```bash
curl -sk https://bikeshopmanager-api:7105/openapi/v1.json
```

## Endpoints

Base : `/api/Stock/<Resource>/…`. `<Resource>` ∈ `Article`, `BikeModel`, `BikeUnit`, `Brand`, `Category`, `Image`, `Location`, `VatRate`.

| Méthode | Chemin | Article | BikeModel | Autres |
| --- | --- | --- | --- | --- |
| GET | `GetAsync` (liste complète, **sans pagination ni keywords**) | ✓ | ✓ | ✓ |
| GET | `GetByIdAsync/{id}` | ✓ | ✓ | ✓ |
| GET | `GetByNameAsync/{name}` | ✓ | ✓ | ✓ |
| POST | `AddAsync` | ✓ | ✓ | ✓ |
| PUT | `UpdateAsync/{id}` | ✓ | ✓ | ✓ |
| DELETE | `DeleteAsync/{id}` | ✓ | ✓ | ✓ |
| PATCH | `EnableAsync/{id}` / `DisableAsync/{id}` | ✓ | ✓ | ✗ |

Différences avec Customer/Employee : `GetByIdAsync/{id}` au lieu de `GetAsync/{id}`, recherche par `GetByNameAsync/{name}`, existence d'un `DELETE`, liste non paginée.

Les **DTOs de retour ne sont pas décrits** dans l'OpenAPI. Ils sont transcrits depuis le C# (`Stock<Resource>ResponseDto`) dans `src/app/appCore/dtos/stock/<resources>/stock<Resource>{Add,Update,Response}Dto.ts` (sous-dossiers kebab-case au pluriel : `articles`, `bike-models`, `bike-units`, `brands`, `categories`, `images`, `locations`, `vat-rates`). Points clés :
- Tous ont `id`, `createdAt`, `updatedAt` ; les autres champs reprennent ceux des DTOs d'entrée.
- Les relations sont des **ids seuls** (`brandId`, `categoryId`, `vatRateId`, `bikeModelId`, `locationId`…), jamais d'objets imbriqués : l'affichage d'un libellé exige de croiser avec les référentiels chargés.
- `isActive` n'existe que sur Article et BikeModel.
- Le champ C# `EAN` est sérialisé `ean` (camelCase).

## DTOs d'entrée (Add et Update identiques)

`*` = requis. Les entiers et décimaux sont acceptés en nombre ou en chaîne.

**StockArticle** : `name*` (2–100), `brandId*` (>0), `description` (≤255, null), `categoryId*` (>0), `purchasePriceExclVat*` (≥0, double), `salePriceInclVat*` (≥0, double), `vatRateId*` (>0), `availableQuantity*` (≥0), `minQuantity*` (≥0), `maxQuantity` (0–9999, null), `ean` (`^[0-9]{13}$`, null)

**StockBikeModel** : `name*` (1–100), `brandId*`, `model*` (1–100), `description` (≤255, null), `categoryId*`, `purchasePriceExclVat*`, `salePriceInclVat*`, `vatRateId*`, `ean` (13 chiffres, null)

**StockBikeUnit** : `bikeModelId*`, `serialNumber*` (1–100), `locationId*`, `status*` (1–50, chaîne libre)

**StockBrand** : `name*` (2–50)

**StockCategory** : `name*` (1–50), `description` (≤255, null), `parentCategoryId` (>0, null : hiérarchie), `domain*` (1–50)

**StockImage** : `articleId` (null), `bikeModelId` (null), `url*` (10–255), `imageName*` (2–100)

**StockLocation** : `name*` (5–50)

**StockVatRate** : `label*` (2–50), `rate*` (0–100, double)

## Dépendances entre ressources

- Article → Brand, Category, VatRate
- BikeModel → Brand, Category, VatRate
- BikeUnit → BikeModel, Location
- Image → Article ou BikeModel
- Category → Category parente (optionnelle)

Les référentiels (Brand, Category, VatRate, Location) doivent donc être chargés pour alimenter les listes déroulantes des formulaires Article / BikeModel / BikeUnit.

## Interfaces de repository (frontend)

Dans `src/app/appCore/abstraction/repositories/stock/` :
- `base/istock-repository.ts` → `IStockRepository<TResponseDto, TAddDto, TUpdateDto = TAddDto>` : `get`, `getById`, `getByName`, `add`, `update`, `delete`. Implémentée par **toutes** les ressources du stock.
- `base/istock-activable-repository.ts` → `IStockActivableRepository` : `enable`, `disable`. Implémentée **uniquement par Article et BikeModel**.

Interfaces concrètes : `istock-<resource>-repository.ts` → `IStock<Resource>Repository extends IStockRepository<Stock<Resource>ResponseDto, Stock<Resource>AddDto, Stock<Resource>UpdateDto>` (+ `IStockActivableRepository` pour Article et BikeModel). Correspondance méthode → action : `get`→`GetAsync`, `getById`→`GetByIdAsync/{id}`, `getByName`→`GetByNameAsync/{name}`, `add`→`AddAsync`, `update`→`UpdateAsync/{id}`, `delete`→`DeleteAsync/{id}`, `enable`/`disable`→`EnableAsync`/`DisableAsync/{id}`.

Les méthodes C# internes au backend (`ExistAsync`, `ExistAndDifAsync`, `GetCount`, `GetReferencesAsync`) ne sont pas exposées par l'API, donc absentes côté frontend.

## Services HTTP (frontend)

`src/app/infrastructure/services/stock/stock-<resource>-service.ts` → `Stock<Resource>Service implements IStock<Resource>Repository`, même style que `customer-service.ts` (URL écrite en entier dans chaque méthode, `{ observe: "response" }` pour update/delete/enable/disable, `encodeURIComponent` sur le nom de `getByName`). Les 52 appels ont été vérifiés contre l'OpenAPI le 2026-12-09.

## Types de réponse (confirmés par l'utilisateur, identiques pour toutes les ressources)

| Action | Corps de la réponse | Type côté service |
| --- | --- | --- |
| `GetAsync` | tableau de DTOs | `Observable<Stock<Resource>ResponseDto[]>` |
| `GetByIdAsync/{id}` | un DTO | `Observable<Stock<Resource>ResponseDto>` |
| `GetByNameAsync/{name}` | tableau de DTOs | `Observable<Stock<Resource>ResponseDto[]>` |
| `AddAsync` | `int` : id créé | `Observable<number>` |
| `UpdateAsync`, `DeleteAsync`, `EnableAsync`, `DisableAsync` | `bool` | `Observable<HttpResponse<boolean>>` (`observe: "response"`) |

Erreurs métier (absentes de l'OpenAPI, relevées en appelant l'API le 2026-12-09) : corps JSON `{"code": "<Entity>Error.<Reason>", "message": "…"}` (type `ApiErrorDto`, `appCore/dtos/shared/apiErrorDto.ts`).
- Doublon sur `AddAsync` **et** `UpdateAsync` → `409` + `Stock<Resource>Error.AlreadyExists` (vérifié pour Brand, Location, VatRate). Champ unique : `name` (Brand, Location), `label` (VatRate, le `rate` n'entre pas en compte).
- 409 n'est donc **pas** réservé à « ressource référencée » : tester le `code`, pas seulement le statut (`isAlreadyExistsError` / `getApiErrorCode` dans `infrastructure/utilities/api-error-utility.ts`).
- Suppression d'une ressource référencée → `409` + `Stock<Resource>Error.InUse`, `errors` = `{ "<EntitésLiées>": ["<nombre>"] }` (relevé sur Category : `{"Categories":["1"]}` ; supposé identique pour les autres).
- Suppression d'un Article qui a des images → `409` + `StockArticleError.InUse`, message `"Article is used by 1 Images !"` (relevé par l'utilisateur le 2026-12-10 ; pas de cascade). Idem pour un BikeModel qui a des images → `409` + `StockBikeModelError.InUse` (vérifié par l'utilisateur le 2026-12-10). Le frontend désactive donc Delete d'un Article / BikeModel qui a des images.
- Validation métier → `422` + `Stock<Resource>Error.ValidationError`, `errors` = `{ "<Champ>": ["message", …] }`.
- Validation des DTOs (FluentValidation, avant le métier) → `400` au format ASP.NET ProblemDetails : `{"title":"One or more validation errors occurred.","status":400,"errors":{"EAN":["EAN check digit is invalid."]}}` (sans `code`). `getSaveErrorMessage` lit les deux formats.
- `DeleteAsync` réussi → `204` (sans corps).

### Règles Article (relevées en appelant l'API + schéma SQL fourni par l'utilisateur, 2026-12-10)
- Seule clé unique : l'**EAN** quand il est renseigné (`UX_Articles_EAN ... WHERE EAN IS NOT NULL`), comme BikeModel ; le nom peut être en double. Message : `getEanAlreadyExistsMessage('article', ean)`.
- `maxQuantity` : `null` = pas de maximum ; **0 est un vrai maximum pour l'API** (400 si `availableQuantity > 0` ou `minQuantity > 0`). Le frontend traite 0 comme « pas de maximum » (validations qui ignorent 0, mapper `maxQuantity || null`) : choix de l'utilisateur.

### Règles BikeModel (schéma SQL fourni par l'utilisateur, 2026-12-10)
- Seule clé unique : l'**EAN** quand il est renseigné (`UX_BikeModels_EAN ... WHERE EAN IS NOT NULL`) ; nom et modèle peuvent être en double. EAN vide → `null` (indispensable : plusieurs `NULL` permis, pas plusieurs `""`).
- Pas de règle « vente ≥ achat » (contrairement à Article). FK vers Brands, Categories, VatRates ; supprimer un modèle ayant des BikeUnits → 409 `InUse` (supposé).

### Règles BikeUnit (schéma SQL fourni par l'utilisateur, 2026-12-10)
- `UQ_BikeUnits_SerialNumber` : numéro de série unique sur **toute** la table → message `The serial number "x" is already used by another bike unit !`.
- `CK_BikeUnits_Status IN ('InStock', 'Reserved', 'Sold')` (sensible à la casse, défaut `InStock`) ; libellés UI via `getStockBikeUnitStatusLabel` (`infrastructure/utilities/stock-bike-unit-utility.ts`).
- FK vers BikeModels et Locations (pas de `isActive` sur une unité).

### Règles Category (relevées en appelant l'API)
- Unicité : **nom + domaine** (`409 AlreadyExists` dans le même domaine, accepté dans l'autre).
- `domain` insensible à la casse en entrée, renvoyé normalisé (`"article"` → `"Article"`) ; valeurs `Article` | `Bike`.
- `parentCategoryId` (`422`) : doit exister, être **du même domaine**, différent de la catégorie, et ne pas créer de **cycle**. Le frontend filtre la liste des parents en conséquence (`getStockCategorySubtreeIds`, `getStockCategoryPath` dans `infrastructure/utilities/stock-category-utility.ts`).

## Mappers et FormData (frontend)

Sous-dossiers par ressource, mêmes noms que les DTOs (`articles`, `bike-models`…) :
- `presentation/forms/models/stock/<resources>/{add,update}Stock<Resource>FormData.ts` : mêmes champs que l'Add/UpdateDto ; chaînes optionnelles en `string` (`""` dans le formulaire), ids/nombres requis en `number`, nombres optionnels (`maxQuantity`, `parentCategoryId`, `articleId`, `bikeModelId`) en `number | null`.
- `presentation/mappers/stock/<resources>/stock-<resource>-dto-mapper.ts` → `Stock<Resource>DtoMapper` : `ToStock<Resource>Entity(dto)` (dates via `new Date(...)`), `ToStock<Resource>Entities(dtos)`.
- `presentation/mappers/stock/<resources>/stock-<resource>-form-dto-mapper.ts` → `Stock<Resource>FormDtoMapper` : `ToStock<Resource>AddDto`, `ToStock<Resource>UpdateDto` (`"" → null`), et `ToUpdateStock<Resource>FormData(entity)` (`null → ""`) pour pré-remplir les formulaires d'édition.
