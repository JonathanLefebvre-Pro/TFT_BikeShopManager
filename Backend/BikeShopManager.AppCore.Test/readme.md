# Project : Backend - AppCore - Test

Tests unitaires (xUnit) du cœur applicatif [`BikeShopManager.AppCore`](../BikeShopManager.AppCore/readme.md) : handlers, validateurs d'entité, erreurs et décorateurs du dispatcher.

Le projet n'utilise **aucune bibliothèque de mock** : les dépendances sont remplacées par des *fakes* écrits à la main (dossier `Fakes`). Aucun test n'exécute de SQL.

## Structure

1. Fakes
2. Features
    - Commands
    - Dispatcher
    - Errors
    - Queries
    - Validators
3. TestHelpers

## Fakes

Implémentations en mémoire des interfaces d'AppCore :

- **Repositories** : `FakeStockRepository<TEntity>`, `FakeEmployeeRepository`, `FakeEmployeeRoleRepository`, `FakeRoleRepository`, `FakeUserRepository`. Les lignes « en base » sont passées au constructeur. Les méthodes qu'aucun test n'utilise lèvent une exception : un appel inattendu fait donc échouer le test.
- **`FakeDispatcher`** : renvoie un résultat configuré, pour tester les décorateurs du dispatcher.
- **`RecordingLogger<T>`** : garde chaque entrée de log, pour vérifier ce qui a été journalisé.

## Features

| Dossier | Classe testée | Ce qui est vérifié |
| --- | --- | --- |
| `Commands/Employees` | `AddEmployeeCommandHandler` | Création de l'utilisateur et de l'employé, réutilisation d'un utilisateur existant, employé déjà existant, rôle inconnu |
| `Commands/Stock` | `DeleteStockCommandHandler` | Suppression, id inconnu (`NotFound`), élément encore référencé (`InUse`), exception du repository |
| `Commands/Stock` | `Enable` / `DisableStockCommandHandler` | Activation et désactivation, id inconnu, aucune ligne modifiée |
| `Commands/Stock` | `UpdateStockCommandHandler` | Modification, id inconnu, doublon sur un champ unique, catégorie parente invalide (elle-même ou un descendant), exception du repository |
| `Queries/Stock` | `GetStockQueryHandler`, `GetStockByNameQueryHandler` | Liste vide (`200 []`), un ou plusieurs résultats, noms en double |
| `Validators` | Validateurs d'entité du stock (Article, BikeModel, BikeUnit, Category, Image) | Références inconnues, domaine de la catégorie, cycles de catégories, propriétaire unique d'une image |
| `Errors` | `StockError` | Code de `FromValidation`, message et liste des références de `InUse` |
| `Dispatcher` | `LoggingDispatcherDecorator` | Exception journalisée et résultat renvoyé inchangé, rien de journalisé en cas de succès |

> [!NOTE]
> Les validateurs d'entité de Brand, Location et VatRate n'ont pas de test.

## TestHelpers

- **`TestEntities`** : entités du stock valides, prêtes à l'emploi. Leurs clés étrangères valent `1` par défaut, ce qui correspond à la ligne « existante » de chaque fake.
- **`ValidationAssert.SingleError`** : vérifie qu'une seule règle a échoué, avec le message attendu.

## Conventions

- Nommage des méthodes : `[MethodName]_[Scenario]_[ExpectedBehavior]`, par exemple `Handle_UnknownId_ShouldReturnNotFound`.
- L'arborescence de `Features` reprend celle d'AppCore.

## Lancer les tests

Depuis `Backend/` :

```bash
dotnet test BikeShopManager.AppCore.Test
```
