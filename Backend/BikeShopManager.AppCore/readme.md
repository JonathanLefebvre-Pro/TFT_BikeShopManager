## Project : Backend - AppCore

Cœur applicatif : la logique métier, sans dépendance vers l'Infrastructure ni vers la WebApi. Il ne dépend que de `Domain`.

## Structure

1. Extensions
2. Features
    - Commands
    - Connection
    - Dispatcher
    - Errors
    - Options
    - Queries
    - Results
    - Tokens
    - Validators
    - Vault
3. Interfaces
    - Behaviors (pas encore implémenté ni utilisé)
    - Commands
    - Connection
    - Controllers
    - Dispatcher
    - Dtos
    - Mappers
    - Queries
    - Repositories
    - Tokens

## Extensions

- **DependencyInjection** : enregistrement des services d'AppCore (dispatcher et décorateurs, handlers…).
- **EntityValidator** : enregistrement des validateurs d'entité.
- **PasswordHash** : hachage et vérification des mots de passe (Argon2).
- **SecurityStamp** : génération d'un security stamp.
- **Users** : vérification et comparaison des données d'un utilisateur (même identité ou non).
- **Vault** : lecture d'un secret dans OpenBao.

## Features

- **Commands** : commandes CQS (une commande et son handler par fichier), rangées par domaine : `Auth`, `Customers`, `Employees`, `Stock`.
- **Connection** : `DbSession`, qui partage la connexion et la transaction entre les handlers.
- **Dispatcher** : le `Dispatcher`, qui envoie les commandes et les requêtes à leur handler, et ses décorateurs :
    - `TransactionalDispatcherDecorator` : ouvre une transaction, puis la valide ou l'annule selon le résultat ;
    - `LoggingDispatcherDecorator` : journalise les exceptions attrapées par les handlers.
- **Errors** : catalogues d'erreurs par domaine (`<Catalogue>Error.<Type>`), convertis en statut HTTP par la WebApi.
- **Options** : modèles de configuration pour l'Options pattern (JWT, chaînes de connexion, seeder de l'admin).
- **Queries** : requêtes CQS (une requête et son handler par fichier), rangées par domaine : `Auth`, `Customers`, `Employees`, `Roles`, `Stock`.
- **Results** : implémentation du Result pattern.
- **Tokens** : services et utilitaires pour le JWT.
- **Validators** : validateurs d'entité du stock. Ils vérifient en base l'existence des clés étrangères et les règles métier (domaine d'une catégorie, cycle de catégories…) et produisent une erreur `ValidationError` (`422`).
- **Vault** : `VaultConfigurationProvider`, qui injecte les secrets d'OpenBao dans la configuration de l'application.

## Interfaces

- **Behaviors** : interface du système de behaviors (`IPipelineBehavior`). **Pas encore fonctionnel.**
- **Commands** : interfaces de base des commandes CQS.
- **Connection** : interface du service `DbSession`.
- **Controllers** : contrats `AddAsync` et `UpdateAsync` des contrôleurs.
- **Dispatcher** : interface du dispatcher.
- **Dtos** : interfaces de base des DTO (ajout, modification, réponse).
- **Mappers** : interfaces des mappers DTO ↔ entité.
- **Queries** : interfaces de base des requêtes CQS.
- **Repositories** : interfaces des repositories, implémentées dans la couche Infrastructure.
- **Tokens** : interfaces des utilitaires et services JWT.
