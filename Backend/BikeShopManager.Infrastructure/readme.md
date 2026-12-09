## Project : Backend - Infrastructure

## Structure

1. Extensions
2. Services (Implementation of Repositories)

> Les scripts SQL de création de la base ne sont plus dans ce projet : voir le dossier [`Database/`](../../Database/readme.md) à la racine du dépôt.

## Extensions

Contient des méthodes utilitaires pour l'ajout des services via l'injection de dépendances.

## Services

Contient l'implémentation Dapper des repositories dont les interfaces sont définies dans `AppCore` :

- `Services/Repositories` : authentification, clients, employés, rôles, utilisateurs ;
- `Services/Repositories/Stock` : un repository par entité du stock, construit sur les classes de base de `Stock/Abstraction` (`StockRepositoryBase`, et une variante pour les entités activables).

Les repositories sont enregistrés automatiquement dans l'injection de dépendances (Scrutor).