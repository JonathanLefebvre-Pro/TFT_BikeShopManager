# 🛠️ BikeShopManager : Backend

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927?logo=microsoftsqlserver&logoColor=white)
![Dapper](https://img.shields.io/badge/ORM-Dapper-0A66C2)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![OpenBao](https://img.shields.io/badge/Secrets-OpenBao-F5A800?logo=vault&logoColor=white)
![Scalar](https://img.shields.io/badge/API%20docs-Scalar-7C3AED)
![xUnit](https://img.shields.io/badge/Tests-xUnit-512BD4)

API REST du projet Bike Shop Manager, construite avec **ASP.NET Core 10** selon une **Clean Architecture** et un modèle **CQS** (commandes et requêtes).

> [!NOTE]
> Pour la vue d'ensemble du projet, voir le [README principal](../readme.md). Le client qui consomme cette API est décrit dans la [documentation du Frontend](../Frontend/readme.md).
 
> [!IMPORTANT]
> Les fonctionnalités **Stock** et **Commandes** sont en cours de développement.

## 📑 Sommaire
 
- [🧩 Structure](#-structure)
- [✨ Fonctionnalités et statut](#-fonctionnalités-et-statut)
- [🧱 Architecture](#-architecture)
- [🧰 Stack technique](#-stack-technique)
- [🧭 Endpoints](#-endpoints)
- [🔐 Sécurité](#-sécurité)
- [🔧 Configuration](#-configuration)
- [🚀 Démarrage avec le DevContainer](#-démarrage-avec-le-devcontainer)
- [💾 Base de données](#-base-de-données)
- [🧪 Tests et formatage](#-tests-et-formatage)
- [🐳 Docker](#-docker)
- [📋 Sauvegarde de appsettings.Development.json](#-sauvegarde-de-appsettingsdevelopmentjson)

## 🧩 Structure

| | Projet | Rôle | Détails |
| --- | --- | --- | --- |
| 🌐 | `BikeShopManager.WebApi` | Projet de démarrage : contrôleurs, DTOs, validateurs, mappers, seeders | [Détails du projet](./BikeShopManager.WebApi/readme.md) |
| 🗄️ | `BikeShopManager.Infrastructure` | Implémentation des repositories (Dapper) | [Détails du projet](./BikeShopManager.Infrastructure/readme.md) · [Description de la base](../Database/readme.md) |
| 🧪 | `BikeShopManager.Infrastructure.Test` | Tests unitaires de la couche Infrastructure | [Détails du projet](./BikeShopManager.Infrastructure.Test/readme.md) |
| ⚙️ | `BikeShopManager.AppCore` | Cœur applicatif : commandes, requêtes, dispatcher, JWT, résultats, erreurs | [Détails du projet](./BikeShopManager.AppCore/readme.md) |
| 💎 | `BikeShopManager.Domain` | Entités métier | [Détails du projet](./BikeShopManager.Domain/readme.md) |

## ✨ Fonctionnalitées et status

### 🚧 En cours de développement
1. Gestion des clients
2. Gestion des utilisateurs (employés), des roles et permissions
3. Gestion du stock

### A développer
1. Gestion des commandes
2. **Fonctionnalitée a définir**
3. 
## 🧱 Architecture
 
Les dépendances entre projets vont toujours vers l'intérieur :
 
```text
WebApi  →  Infrastructure  →  AppCore  →  Domain
```

- 📨 **CQS** : chaque action est une commande ou une requête, traitée par un **dispatcher** maison (sans MediatR) qui résout les handlers via l'injection de dépendances.
- 🔁 **Transactions** : `DbSession` partage la connexion et la transaction entre handlers imbriqués, via le `TransactionalDispatcherDecorator`.
- 🧾 **Patterns** : Result pattern, Options pattern et modèles d'erreurs dédiés par fonctionnalité.
- 🗃️ **Repositories** : interfaces dans `AppCore`, implémentations Dapper dans `Infrastructure`.
> [!NOTE]
> Le système de *behaviors* (`IPipelineBehavior`) est défini dans `AppCore` mais n'est pas encore implémenté ni utilisé.

## 🧰 Stack technique
 
| Domaine | Technologies |
| --- | --- |
| 🧩 Framework | ASP.NET Core 10 (`net10.0`) |
| 🗃️ Accès aux données | Dapper, Microsoft.Data.SqlClient |
| 💽 Base de données | SQL Server 2019 |
| 🔑 Authentification | JWT Bearer, refresh token en cookie |
| 🔒 Mots de passe | Hachage Argon2 (Konscious) |
| ✔️ Validation | FluentValidation, intégrée à OpenAPI |
| 📖 Documentation de l'API | OpenAPI et Scalar |
| 🗝️ Secrets | OpenBao (VaultSharp, AppRole) |
| 📝 Logs | Serilog |
| 💉 Injection de dépendances | Scrutor et manuel |
| 🧪 Tests | xUnit |
## 🧭 Endpoints
 
Toutes les routes suivent le format `api/<Contrôleur>/<Action>`.
 
### 🔓 Auth (`api/Auth`) : accès libre
 
| Méthode | Route | Description |
| --- | --- | --- |
| `POST` | `LoginAsync` | Connexion |
| `POST` | `RefreshAsync` | Renouvellement du token d'accès |
| `POST` | `LogoutAsync` | Déconnexion |
 
### 👤 AuthUser (`api/AuthUser`) : utilisateur authentifié
 
| Méthode | Route | Description |
| --- | --- | --- |
| `GET` | `GetUserAsync` | Informations de profil |
| `PATCH` | `UpdatePasswordAsync` | Changement de mot de passe |
| `GET` | `GetRoleAsync` | Rôle de l'utilisateur |
 
### 👥 Customer (`api/Customer`)
 
| Méthode | Route | Rôles autorisés |
| --- | --- | --- |
| `GET` | `GetAsync` | Admin, Manager, Seller, Mechanic |
| `GET` | `GetCountAsync` | Admin, Manager, Seller, Mechanic |
| `GET` | `GetAsync/{id}` | Admin, Manager, Seller, Mechanic |
| `POST` | `AddAsync` | Admin, Manager, Seller |
| `PUT` | `UpdateAsync/{id}` | Admin, Manager, Seller |
| `PATCH` | `DisableAsync/{id}` | Admin, Manager, Seller |
| `PATCH` | `EnableAsync/{id}` | Admin, Manager, Seller |
 
### 🧑‍💼 Employee (`api/Employee`) : rôles Admin et Manager
 
| Méthode | Route | Description |
| --- | --- | --- |
| `GET` | `GetAsync` | Liste des employés |
| `GET` | `GetByRoleIdAsync/{id}` | Employés d'un rôle |
| `GET` | `GetCountAsync` | Nombre d'employés |
| `GET` | `GetAsync/{id}` | Détail d'un employé |
| `POST` | `AddAsync` | Ajout |
| `PUT` | `UpdateAsync/{id}` | Modification |
| `PATCH` | `UpdatePasswordAsync/{id}` | Changement de mot de passe |
| `PATCH` | `DisableAsync/{id}` | Désactivation |
| `PATCH` | `EnableAsync/{id}` | Activation |
 
### 🏷️ Role (`api/Role`)
 
| Méthode | Route | Rôles autorisés |
| --- | --- | --- |
| `GET` | `GetAsync` | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByIdAsync/{id}` | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByEmployeeIdAsync/{id}` | Admin, Manager |
 
> [!TIP]
> En développement, la documentation interactive de l'API est disponible avec Scalar : [https://localhost:7105/scalar](https://localhost:7105/scalar).
 
## 🔐 Sécurité
 
- 🔑 **JWT** : un token d'accès de courte durée et un refresh token (cookie `refreshToken`, `HttpOnly`, `Secure`, `SameSite=Strict`).
- 🔄 **Rotation** : les refresh tokens sont stockés sous forme de hash et remplacés à chaque renouvellement.
- 🛡️ **Rôles** : `Admin`, `Manager`, `Seller` et `Mechanic`, appliqués par `[Authorize(Roles = ...)]` sur chaque endpoint.
- 🔒 **Mots de passe** hachés avec Argon2.
- 🌍 **CORS** : seules les origines du client sont autorisées (`localhost` et `127.0.0.1` sur les ports `4200` et `8080`, ainsi que `bikeshopmanager-client:8080`), avec les cookies.
- 🔐 **HTTPS** : redirection HTTPS activée.
- ✔️ **Validation** des entrées avec FluentValidation, sur des DTOs séparés pour l'ajout, la modification et la réponse.
- 👑 **Compte administrateur** : créé au démarrage par un seeder, à partir de la section `AdminSeeder` de la configuration.
## 🔧 Configuration
 
Les secrets sont lus depuis **OpenBao** au démarrage de l'API. Trois variables d'environnement sont obligatoires, sinon l'API s'arrête avec une erreur explicite :
 
| Variable | Description |
| --- | --- |
| `BAO_ADDR` | Adresse du serveur OpenBao |
| `BAO_ROLE_ID` | `role_id` de l'AppRole |
| `BAO_SECRET_ID` | `secret_id` de l'AppRole |
 
Deux chemins du moteur KV alimentent la configuration :
 
| Chemin OpenBao | Section de configuration |
| --- | --- |
| `bikeshopmanager/jwt` | `JwtSettings` |
| `bikeshopmanager/db` | `ConnectionStrings` |
 
L'initialisation d'OpenBao est décrite dans [docker.md](../docker.md#-openbao).
 
## 🚀 Démarrage avec le DevContainer
 
1. Dans VS Code, lancez **Reopen in Container** (ou **Rebuild and Reopen in Container**). Le DevContainer démarre l'API, SQL Server, l'initialisation de la base et OpenBao.
2. Descellez (unseal) OpenBao avec le script `./unseal_vault.sh`, lancé depuis la racine du dépôt sur la machine hôte. Si les clés changent, il faut mettre le script à jour : voir [docker.md](../docker.md#unseal-script).
3. Démarrez l'application, au choix :
   - **Avec F5 (conseillé pour déboguer)** : la configuration **C#: BikeShopManager Backend Debug** (`.vscode/launch.json`) compile le projet, lance l'API avec le débogueur attaché, puis ouvre Scalar dans le navigateur.
   - **Dans le terminal**, avec rechargement automatique à chaque modification du code :

     ```bash
     dotnet watch run --project BikeShopManager.WebApi --no-launch-profile
     ```
4. API : https://localhost:7105/scalar

## 💾 Base de données

Les scripts SQL ne sont plus dans le backend : ils se trouvent dans le dossier [`Database/`](../Database/readme.md) à la racine du dépôt.

- [`Database/init/`](../Database/init/) : `init.sql` crée la base `bikeshopmanager` puis exécute `init_Persons.sql` et `init_Stock.sql`, dans cet ordre (`init_Shop.sql` est encore désactivé). Les scripts sont idempotents (`IF OBJECT_ID(...) IS NULL`) et sont lancés par le conteneur `bikeshopmanager-db-init`.
- [`Database/Diagrams/`](../Database/Diagrams/README.md) : diagrammes du schéma, à régénérer avec `dotnet run Database/Diagrams/GenerateDiagrams.cs` après une modification du SQL.

## Contrat de l'API : listes et erreurs

### Listes

Une liste sans résultat n'est pas une erreur : `GetAsync` (table vide) et `GetByNameAsync/{name}` (aucun nom correspondant) renvoient **`200 []`**. `GetByNameAsync` renvoie toujours une liste, même avec un seul résultat (les noms ne sont pas uniques pour toutes les entités). Seul un **id** inconnu renvoie `404`.

### Formats d'erreur

L'API renvoie deux formats d'erreur :

1. **`400` — validation des DTO** (format, champ obligatoire, longueur…) : un `ValidationProblem` standard, avec les erreurs regroupées par champ :

    ```json
    {
      "title": "One or more validation errors occurred.",
      "status": 400,
      "errors": { "Name": ["'Name' must not be empty."] }
    }
    ```

2. **Toutes les autres erreurs** : un objet `{ code, message }` :

    ```json
    { "code": "StockBrandError.AlreadyExists", "message": "Brand already exists !" }
    ```

    Le `code` est de la forme `<Catalogue>Error.<Type>` ; le front doit se baser sur le **type** (après le dernier `.`), pas sur le message.

### Code → statut HTTP

| Type d'erreur (`code`) | Statut | Cas |
|---|:---:|---|
| `NotFound` | `404` | id inconnu |
| `AlreadyExists` | `409` | doublon sur un champ unique |
| `ValidationError` | `422` | validateur d'entité : id référencé inconnu, mauvais domaine de catégorie, cycle… (détails dans `message`) |
| `InvalidPassword` | `400` | mauvais mot de passe actuel lors du changement |
| `AuthError.*` | `401` | identifiants ou jeton invalides |
| `Error.Exception` | `500` | erreur inattendue (ex : erreur SQL) |
| `NotInserted`, `NotUpdated`, `NotDeleted`, `NotEnabled`, `NotDisabled` | `500` | opération sans effet |

Pour une erreur inattendue (`Error.Exception`), le message est toujours générique (« An unexpected error occurred… ») : le détail de l'exception (message SQL, pile d'appels) est **uniquement écrit dans les logs** du serveur. Les exceptions non gérées par un handler sont rattrapées par `GlobalExceptionHandler`, qui renvoie la même `500`. Une requête annulée par le client n'est pas journalisée comme une erreur.

## Test project naming conventions

```
[MethodName]_[Scenario]_[ExpectedBehavior]
```

## Save appSettings.Development.json
```
"JwtSettings": {
    "Secret": "2141ce53a8880b92984a4d2496f3c2bcff5354757e30b3a4566cda137558d25a",
    "Issuer": "JwtApp",
    "Audience": "JwtAppUsers",
    "ExpirationInMinutes": 15,
    "RefreshTokenDays": 7
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=JONATHAN\\DATAVIZ;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "TechnofuturConnection" : "Data Source=GOS-VDI406\\TFTIC;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "DockerConnection" : "Server=bikeshopmanager-db;Database=bikeshopmanager;User Id=sa;Password=Test1234=;Trust Server Certificate=True"
  },
```
