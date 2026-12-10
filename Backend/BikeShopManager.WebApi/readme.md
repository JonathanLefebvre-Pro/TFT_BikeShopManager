# Project : Backend - WebApi

Projet de démarrage de l'API (`Program.cs`).

## Structure

1. Controllers
2. Dtos
3. Extensions
4. Mappers
5. Properties
6. ScalarAttributes
7. Seeders
8. Validators

## Contrôleurs

Les contrôleurs sont les points d'entrée de l'API. La liste des routes et des rôles est dans le [readme du backend](../readme.md#-endpoints).

- **AuthController** : endpoints d'authentification (Login, Logout, Refresh). Ils sont accessibles sans être authentifié et sans rôle.
- **AuthUserController** : données de l'utilisateur authentifié, par exemple récupérer ses informations de profil ou changer son mot de passe. L'utilisateur doit être authentifié, mais aucun rôle particulier n'est requis : il est identifié par son token.
- **EmployeeController** : données des employés. Réservé aux rôles Admin et Manager.
- **CustomerController** : gestion des clients, accessible aux utilisateurs authentifiés disposant du rôle adéquat pour chaque endpoint.
- **RoleController** : données des rôles, accessible aux utilisateurs authentifiés disposant du rôle adéquat.
- **Stock** : un contrôleur par entité du stock (`api/Stock/<Entité>`). Les routes communes sont héritées de deux classes de base dans `Stock/Abstraction` :
    - `StockControllerBase` : lecture, recherche par nom et suppression ;
    - `StockActivableControllerBase` : ajoute l'activation et la désactivation (Article et BikeModel).

> [!WARNING]
> Les routes du stock ne sont pas encore protégées par `[Authorize]` : voir le [readme du backend](../readme.md#stock-endpoints).

## DTO

Les DTO sont les modèles de données d'entrée ou de sortie de l'API, rangés par domaine (`Auth`, `AuthUser`, `Customers`, `Employees`, `Roles`, `Shared`, `Stock`). Chaque entité a des DTO séparés pour l'ajout, la modification et la réponse.

Le backend convertit un DTO en JSON avant de l'envoyer au client. À l'inverse, il convertit le JSON reçu dans le body d'une requête en DTO.

## Extensions

- **Connection** : options et configuration de la connexion à la base.
- **ControllerBase** : méthodes utilitaires pour les contrôleurs, dont la conversion d'une erreur en statut HTTP.
- **Cors** : configuration du CORS (Cross-Origin Resource Sharing).
- **DtoValidator** : enregistrement des validateurs de DTO.
- **GlobalExceptionHandler** : rattrape les exceptions non gérées, les journalise et renvoie une `500` générique.
- **Jwt** : options et configuration du JSON Web Token.
- **Mappers** : enregistrement des mappers.
- **OpenApi** : regroupement des contrôleurs par thème (tag groups) dans le document OpenAPI affiché par Scalar.
- **Seeding** : options et services de seeding des données au démarrage.
- **Validator** : règles de validation réutilisables par les validateurs de DTO (date de naissance, EAN-13, URL…).
- **Vault** : chargement des secrets depuis OpenBao au démarrage.

## Mappers

Classes utilitaires qui convertissent un DTO en entité, ou l'inverse. Les mappers du stock sont dans `Mappers/Stock`.

## Properties

`launchSettings.json` : profils de démarrage de l'application.

## ScalarAttributes

`TagGroupAttribute` : regroupe les contrôleurs par thème dans l'interface Scalar.

## Seeders

Services qui insèrent des données en base au démarrage de l'application. `AdminSeederHostedService` crée le compte administrateur à partir de la section `AdminSeeder` de la configuration.

## Validators

Validateurs FluentValidation des DTO, rangés par domaine. Ils vérifient le format des données (champs obligatoires, longueurs, EAN, URL…) et renvoient `400` en cas d'erreur. Les règles qui demandent un accès à la base sont vérifiées ensuite par les validateurs d'entité d'`AppCore`.
