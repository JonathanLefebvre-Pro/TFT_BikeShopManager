## Project : Backend - Domain

Couche la plus interne : elle ne dépend d'aucun autre projet.

## Structure

1. Entities

## Entités

- **Auth** : entités pour l'authentification (utilisateur authentifié, jetons JWT, refresh tokens).
- **Customers** : entités liées aux clients du magasin.
- **Employees** : entités liées aux employés, utilisateurs de l'application, et à leurs rôles.
- **Roles** : entités définissant les rôles des utilisateurs.
- **Shared** : entités et interfaces partagées :
    - `EntityBase` : classe de base (`Id`) ;
    - `IAudit` / `Audit` : dates de création et de mise à jour ;
    - `IActivable` : entité activable ou désactivable (`IsActive`) ;
    - `User`, `ExistingUser` : données communes aux clients et aux employés ;
    - `PageResponse<T>` : page de résultats avec ses informations de pagination (utilisée pour la liste des clients et des employés).
- **Stock** : entités du stock, qui héritent de `StockEntityBase` et implémentent l'égalité (`Equals`, `==`, `!=`) :
    - `Article`, `BikeModel` (activables), `BikeUnit` ;
    - `Brand`, `Category`, `Image`, `Location`, `VatRate`.
