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
> La fonctionnalité **Stock** est en cours de développement. Les **commandes**, la **facturation** et la **vente au comptoir** ne sont pas encore commencées : voir [Fonctionnalités et statut](#-fonctionnalités-et-statut).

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
- [📜 Contrat de l'API : listes et erreurs](#-contrat-de-lapi--listes-et-erreurs)
- [🧪 Tests et formatage](#-tests-et-formatage)
- [🐳 Docker](#-docker)
- [📚 Suivi du projet](#-suivi-du-projet)
- [📋 Sauvegarde de appsettings.Development.json](#-sauvegarde-de-appsettingsdevelopmentjson)

## 🧩 Structure

| | Projet | Rôle | Détails |
| --- | --- | --- | --- |
| 🌐 | `BikeShopManager.WebApi` | Projet de démarrage : contrôleurs, DTOs, validateurs de DTO, mappers, seeders, configuration (JWT, OpenBao, CORS, OpenAPI) | [Détails du projet](./BikeShopManager.WebApi/readme.md) |
| 🗄️ | `BikeShopManager.Infrastructure` | Implémentation des repositories (Dapper) | [Détails du projet](./BikeShopManager.Infrastructure/readme.md) · [Description de la base](../Database/readme.md) |
| ⚙️ | `BikeShopManager.AppCore` | Cœur applicatif : commandes, requêtes, dispatcher et décorateurs, validateurs d'entité, JWT, résultats, erreurs | [Détails du projet](./BikeShopManager.AppCore/readme.md) |
| 💎 | `BikeShopManager.Domain` | Entités métier | [Détails du projet](./BikeShopManager.Domain/readme.md) |
| 🧪 | `BikeShopManager.WebApi.Test` | Tests des validateurs de DTO, mappers et extensions (erreurs → statut HTTP, gestion des exceptions) | [Détails du projet](./BikeShopManager.WebApi.Test/readme.md) |
| 🧪 | `BikeShopManager.AppCore.Test` | Tests des handlers, validateurs d'entité et décorateurs du dispatcher, avec des repositories *fakes* | [Détails du projet](./BikeShopManager.AppCore.Test/readme.md) |
| 🧪 | `BikeShopManager.Domain.Test` | Tests d'égalité des entités du stock (`Equals`) | [Détails du projet](./BikeShopManager.Domain.Test/readme.md) |
| 🧪 | `BikeShopManager.Infrastructure.Test` | Projet prévu pour les tests de l'Infrastructure, **vide pour l'instant** | [Détails du projet](./BikeShopManager.Infrastructure.Test/readme.md) |

## ✨ Fonctionnalités et statut

### 🚧 En cours de développement

1. Gestion des clients
2. Gestion des utilisateurs (employés), des rôles et des permissions
3. Gestion du stock

### 📋 À développer

Ces fonctionnalités s'appuient sur le schéma `Shop`, encore en brouillon (voir la [revue du schéma Shop](docs/shop-schema-review.md)). Le détail est dans les [règles métier de la base](../Database/readme.md#-règles-métier).

1. **Devis → commande → bon de livraison** : confirmation d'un devis avec réservation d'un vélo, puis création du bon de livraison
2. **Facturation et paiement** : vente et facture créées depuis le bon de livraison, numérotation continue, facture immuable, acomptes et paiement final
3. **Vente au comptoir d'accessoires** *(bonus)* : vente sans commande ni facture, avec mise à jour du stock

## 🧱 Architecture
 
Les dépendances entre projets vont toujours vers l'intérieur :
 
```text
WebApi  →  Infrastructure  →  AppCore  →  Domain
```

- 📨 **CQS** : chaque action est une commande ou une requête, traitée par un **dispatcher** maison (sans MediatR) qui résout les handlers via l'injection de dépendances.
- 🧅 **Décorateurs du dispatcher**, enregistrés dans cet ordre :

    ```text
    LoggingDispatcherDecorator  →  TransactionalDispatcherDecorator  →  Dispatcher  →  handler
    ```

    - 🔁 **Transactions** : le `TransactionalDispatcherDecorator` ouvre une transaction, puis valide ou annule selon le résultat. `DbSession` partage la connexion et la transaction entre handlers imbriqués.
    - 📝 **Logs** : le `LoggingDispatcherDecorator` écrit dans les logs les exceptions attrapées par les handlers, une fois la transaction terminée. Le client ne reçoit qu'un message générique (voir le [contrat de l'API](#-contrat-de-lapi--listes-et-erreurs)).
- 🧯 **Exceptions non gérées** : rattrapées par `GlobalExceptionHandler`, qui les journalise et renvoie une `500` générique.
- ✔️ **Validation en deux niveaux** : les validateurs de DTO (`WebApi`) vérifient le format et renvoient `400`, puis les validateurs d'entité (`AppCore`) vérifient en base les clés étrangères et les règles métier, et renvoient `422`.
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
 
### 🔓 Auth (`api/Auth`)
 
| Méthode | Route | Description | Rôles autorisés |
| --- | --- | --- | --- |
| `POST` | `LoginAsync` | Connexion | 🔓 Accès libre |
| `POST` | `RefreshAsync` | Renouvellement du token d'accès | 🔓 Accès libre |
| `POST` | `LogoutAsync` | Déconnexion | 🔓 Accès libre |
 
### 👤 AuthUser (`api/AuthUser`)
 
| Méthode | Route | Description | Rôles autorisés |
| --- | --- | --- | --- |
| `GET` | `GetUserAsync` | Informations de profil | 👤 Tout utilisateur authentifié |
| `PATCH` | `UpdatePasswordAsync` | Changement de mot de passe | 👤 Tout utilisateur authentifié |
| `GET` | `GetRoleAsync` | Rôle de l'utilisateur | 👤 Tout utilisateur authentifié |
 
### 👥 Customer (`api/Customer`)
 
| Méthode | Route | Description | Rôles autorisés |
| --- | --- | --- | --- |
| `GET` | `GetAsync` | Liste des clients | Admin, Manager, Seller, Mechanic |
| `GET` | `GetCountAsync` | Nombre de clients | Admin, Manager, Seller, Mechanic |
| `GET` | `GetAsync/{id}` | Détail d'un client | Admin, Manager, Seller, Mechanic |
| `POST` | `AddAsync` | Ajout | Admin, Manager, Seller |
| `PUT` | `UpdateAsync/{id}` | Modification | Admin, Manager, Seller |
| `PATCH` | `DisableAsync/{id}` | Désactivation | Admin, Manager, Seller |
| `PATCH` | `EnableAsync/{id}` | Activation | Admin, Manager, Seller |
 
### 🧑‍💼 Employee (`api/Employee`)
 
| Méthode | Route | Description | Rôles autorisés |
| --- | --- | --- | --- |
| `GET` | `GetAsync` | Liste des employés | Admin, Manager |
| `GET` | `GetByRoleIdAsync/{id}` | Liste des employés pour un rôle | Admin, Manager |
| `GET` | `GetCountAsync` | Nombre d'employés | Admin, Manager |
| `GET` | `GetAsync/{id}` | Détail d'un employé | Admin, Manager |
| `POST` | `AddAsync` | Ajout | Admin, Manager |
| `PUT` | `UpdateAsync/{id}` | Modification | Admin, Manager |
| `PATCH` | `UpdatePasswordAsync/{id}` | Changement de mot de passe | Admin, Manager |
| `PATCH` | `DisableAsync/{id}` | Désactivation | Admin, Manager |
| `PATCH` | `EnableAsync/{id}` | Activation | Admin, Manager |
 
### 🏷️ Role (`api/Role`)
 
| Méthode | Route | Description | Rôles autorisés |
| --- | --- | --- | --- |
| `GET` | `GetAsync` | Liste des rôles | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByIdAsync/{id}` | Détail d'un rôle | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByEmployeeIdAsync/{id}` | Rôle d'un employé | Admin, Manager |

<a id="stock-endpoints"></a>

### 📦 Stock (`api/Stock/<Entité>`)

> [!WARNING]
> Les routes du stock sont actuellement **accessibles sans authentification** : les attributs `[Authorize]` sont en commentaire dans `StockControllerBase` et `StockActivableControllerBase`. La colonne « Rôles prévus » donne les rôles [décidés](docs/decisions.md#prises), qui seront appliqués par la tâche [Remettre `[Authorize]` sur le stock](todo.md#d-authorize).

Huit contrôleurs partagent les mêmes routes, héritées de `StockControllerBase` :

| Entité | Route de base | Activation / désactivation |
| --- | --- | :---: |
| Article | `api/Stock/Article` | ✅ |
| Modèle de vélo | `api/Stock/BikeModel` | ✅ |
| Exemplaire de vélo | `api/Stock/BikeUnit` | |
| Marque | `api/Stock/Brand` | |
| Catégorie | `api/Stock/Category` | |
| Image | `api/Stock/Image` | |
| Emplacement | `api/Stock/Location` | |
| Taux de TVA | `api/Stock/VatRate` | |

| Méthode | Route | Description | Rôles prévus |
| --- | --- | --- | --- |
| `GET` | `GetAsync` | Liste complète | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByIdAsync/{id}` | Détail | Admin, Manager, Seller, Mechanic |
| `GET` | `GetByNameAsync/{name}` | Recherche par nom (renvoie toujours une liste) | Admin, Manager, Seller, Mechanic |
| `POST` | `AddAsync` | Ajout | Admin, Manager, Seller |
| `PUT` | `UpdateAsync/{id}` | Modification | Admin, Manager, Seller |
| `DELETE` | `DeleteAsync/{id}` | Suppression, refusée (`409 InUse`) si l'élément est encore référencé | Admin |
| `PATCH` | `EnableAsync/{id}` | Activation (Article et BikeModel uniquement) | ⏸️ à préciser |
| `PATCH` | `DisableAsync/{id}` | Désactivation (Article et BikeModel uniquement) | ⏸️ à préciser |

> [!NOTE]
> Le stock utilise `GetByIdAsync/{id}` pour le détail, alors que Customer et Employee utilisent `GetAsync/{id}`.
 
> [!TIP]
> En développement, la documentation interactive de l'API est disponible avec Scalar : [https://localhost:7105/scalar](https://localhost:7105/scalar).
 
## 🔐 Sécurité
 
- 🔑 **JWT** : un token d'accès de courte durée et un refresh token (cookie `refreshToken`, `HttpOnly`, `Secure`, `SameSite=Strict`).
- 🔄 **Rotation** : les refresh tokens sont stockés sous forme de hash et remplacés à chaque renouvellement.
- 🛡️ **Rôles** : `Admin`, `Manager`, `Seller` et `Mechanic`, appliqués par `[Authorize(Roles = ...)]` sur chaque endpoint, **sauf ceux du stock** pour l'instant : voir l'[avertissement](#stock-endpoints) dans les endpoints.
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

Les scripts SQL se trouvent dans le dossier [`Database/`](../Database/readme.md) à la racine du dépôt.

- [`Database/init/`](../Database/init/) : `init.sql` crée la base `bikeshopmanager` puis exécute `init_Persons.sql` et `init_Stock.sql`, dans cet ordre (`init_Shop.sql` est encore désactivé). Les scripts sont idempotents (`IF OBJECT_ID(...) IS NULL`) et sont lancés par le conteneur `bikeshopmanager-db-init`.
- [`Database/Diagrams/`](../Database/Diagrams/README.md) : diagrammes du schéma, à régénérer avec `dotnet run Database/Diagrams/GenerateDiagrams.cs` après une modification du SQL.

## 📜 Contrat de l'API : listes et erreurs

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

    Pour une `422` (validateur d'entité) ou une `409 InUse`, l'objet contient aussi une propriété `errors`, de la même forme que dans le `ValidationProblem` : les erreurs par champ pour une `422`, le nombre de lignes qui utilisent l'élément, par table, pour une `409 InUse` :

    ```json
    { "code": "StockArticleError.ValidationError", "message": "Article entity validation failed !", "errors": { "CategoryId": ["Category id does not exists."] } }
    ```

### Code → statut HTTP

| Type d'erreur (`code`) | Statut | Cas |
|---|:---:|---|
| `NotFound` | `404` | id inconnu |
| `AlreadyExists` | `409` | doublon sur un champ unique |
| `InUse` | `409` | suppression d'un élément du stock encore référencé (ex : une marque utilisée par un article) |
| `ValidationError` | `422` | validateur d'entité : id référencé inconnu, mauvais domaine de catégorie, cycle… (détails dans `errors`) |
| `InvalidPassword` | `400` | mauvais mot de passe actuel lors du changement |
| `AuthError.*` | `401` | identifiants ou jeton invalides |
| `Error.Exception` | `500` | erreur inattendue (ex : erreur SQL) |
| `NotInserted`, `NotUpdated`, `NotDeleted`, `NotEnabled`, `NotDisabled` | `500` | opération sans effet |

Pour une erreur inattendue (`Error.Exception`), le message est toujours générique (« An unexpected error occurred… ») : le détail de l'exception (message SQL, pile d'appels) est **uniquement écrit dans les logs** du serveur. Les exceptions non gérées par un handler sont rattrapées par `GlobalExceptionHandler`, qui renvoie la même `500`. Une requête annulée par le client n'est pas journalisée comme une erreur.

## 🧪 Tests et formatage

### Tests

Les tests unitaires utilisent **xUnit**, avec un projet de test par couche (`<Projet>.Test`). Pour les lancer depuis `Backend/` :

```bash
dotnet test BikeShopManager.WebApi.slnx
```

Les tests n'exécutent jamais de SQL : les repositories sont remplacés par des *fakes*. Une modification d'un repository se vérifie à la main dans Scalar, avec la [checklist des tests Scalar](docs/tests/scalar-checklist.md).

Convention de nommage des méthodes de test :

```
[MethodName]_[Scenario]_[ExpectedBehavior]
```

### Formatage

Le code C# est formaté avec **[CSharpier](https://csharpier.com/)**, déclaré comme outil local dans `dotnet-tools.json` (l'extension VS Code est installée dans le DevContainer). Pour formater tout le backend depuis `Backend/` :

```bash
dotnet tool restore
dotnet csharpier format .
```

## 🐳 Docker

L'image de l'API est construite par [`Backend/Dockerfile`](Dockerfile), depuis la racine du dépôt (contexte de build de `compose.yml`). Le fichier contient plusieurs étapes :

| Étape | Rôle |
| --- | --- |
| `build` / `publish` | Restauration, compilation et publication de l'API (`Release`) |
| `final` | Image de production : runtime ASP.NET seul, port `7105`. Utilisée par `docker compose up` |
| `dev` | Image du DevContainer : SDK .NET complet, le code est monté depuis l'hôte |

Les commandes Docker, OpenBao et la génération des certificats sont décrites dans [docker.md](../docker.md).

## 📚 Suivi du projet

| Fichier | Contenu |
| --- | --- |
| [`todo.md`](todo.md) | Travail ouvert, classé par priorité |
| [`docs/changelog.md`](docs/changelog.md) | Travail terminé, daté |
| [`docs/decisions.md`](docs/decisions.md) | Décisions en attente et décisions prises, avec leur raison |
| [`docs/tests/scalar-checklist.md`](docs/tests/scalar-checklist.md) | Procédure de test manuel dans Scalar |
| [`docs/shop-schema-review.md`](docs/shop-schema-review.md) | Points à corriger dans le schéma Shop avant de l'utiliser |

## 📋 Sauvegarde de appsettings.Development.json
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
