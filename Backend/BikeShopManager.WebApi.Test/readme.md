# Project : Backend - WebApi - Test

Tests unitaires (xUnit) de [`BikeShopManager.WebApi`](../BikeShopManager.WebApi/readme.md) : validateurs de DTO, mappers et extensions. Aucun test ne démarre l'API ni n'exécute de SQL.

## Structure

1. Extensions
2. Mappers
    - Persons
    - Stock
3. TestHelpers
4. Validators
    - Auth, AuthUser, Customers, Employees
    - Stock (un dossier par entité)

## Extensions

| Classe testée | Ce qui est vérifié |
| --- | --- |
| `ControllerBaseExtensions` | Conversion d'une erreur en statut HTTP. **Chaque erreur de chaque catalogue doit avoir un statut explicite** : une nouvelle erreur oubliée fait échouer le test. Vérifie aussi la conversion d'un `Result` en réponse (`204`, `200` avec données, erreur avec son statut). |
| `GlobalExceptionHandler` | Une exception non gérée renvoie une `500` générique, et une requête annulée par le client n'écrit rien. |

## Mappers

- **`Persons`** : mappers des clients, des employés et des rôles. Ils vérifient que tous les champs sont copiés, que les champs optionnels restent `null`, que le mot de passe n'est jamais exposé dans la réponse d'un employé, et que l'ordre des listes est conservé.
- **`Stock`** :
    - `StockEntityMapperTest` : DTO → entité. Toutes les propriétés sont copiées, sauf l'id.
    - `StockResponseDtoMapperTest` : entité → DTO de réponse, pour les 8 entités du stock.
    - `Category/StockCategoryDtoMapperTest` : normalisation du domaine d'une catégorie.

## TestHelpers

**`MappingAssert`** : assertions par réflexion. Chaque propriété du DTO doit se retrouver, avec le même nom et la même valeur, de l'autre côté du mapping. Une propriété ajoutée à un DTO mais oubliée dans son mapper fait donc échouer le test.

## Validators

Un fichier de test par validateur de DTO :

- connexion (`LoginRequestDto`) et changement de mot de passe (`AuthUserUpdatePasswordDto`) ;
- ajout (`AddDto`) et modification (`UpdateDto`) des clients, des employés et des 8 entités du stock.

Chaque fichier suit le même modèle :

- **`<Dto>Factory.Valid(d => …)`** construit un DTO valide, puis modifie un seul champ pour créer un cas de test ;
- **`<Dto>TestData`** fournit les cas valides et invalides (`TheoryData<string, TDto>`). Le premier paramètre est le libellé du cas, **écrit en français** (par exemple `"Name trop long (51)"`) ;
- la classe de test contient deux `[Theory]`, une pour les cas valides et une pour les cas invalides.

Pour ajouter un cas, il suffit d'ajouter une ligne dans `ValidCases` ou `InvalidCases`.

## Conventions

- Nommage des méthodes : `[MethodName]_[Scenario]_[ExpectedBehavior]`, par exemple `ToEntity_ShouldNotSetTheId`.
- L'arborescence reprend celle de la WebApi.

## Lancer les tests

Depuis `Backend/` :

```bash
dotnet test BikeShopManager.WebApi.Test
```
