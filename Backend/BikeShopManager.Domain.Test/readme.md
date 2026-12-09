# Project : Backend - Domain - Test

Tests unitaires (xUnit) des entités de [`BikeShopManager.Domain`](../BikeShopManager.Domain/readme.md).

## Structure

1. Entities
    - Stock

## Entities / Stock

Un fichier par entité du stock (`EqualityCheck_<Entité>_Test.cs`) : Article, BikeModel, BikeUnit, Brand, Category, Image, Location, VatRate.

Chaque fichier contient deux tests de la méthode `Equals` de l'entité :

- `..._ReturnTrue` : deux instances avec les mêmes valeurs sont égales ;
- `..._ReturnFalse` : deux instances avec des valeurs différentes ne le sont pas.

> [!NOTE]
> `GetHashCode`, `==` et `!=` ne sont pas encore testés.

## Lancer les tests

Depuis `Backend/` :

```bash
dotnet test BikeShopManager.Domain.Test
```
