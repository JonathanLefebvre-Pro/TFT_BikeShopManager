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
| 🗄️ | `BikeShopManager.Infrastructure` | Implémentation des repositories (Dapper), scripts SQL | [Détails du projet](./BikeShopManager.Infrastructure/readme.md) · [Description de la base](./BikeShopManager.Infrastructure/Database/readme.md) |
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
2. Descellez (unseal) OpenBao, voir [docker.md](../docker.md#-openbao).
3. Démarrez l'application :
```bash
dotnet watch run --project BikeShopManager.WebApi --no-launch-profile
```
 
4. Ouvrez la documentation de l'API : [https://localhost:7105/scalar](https://localhost:7105/scalar)
Ports publiés sur `127.0.0.1` : `7105` (API), `1433` (SQL Server) et `8200` (OpenBao).
 
## 💾 Base de données
 
SQL Server 2019 avec Dapper. Les scripts de création des schémas se trouvent dans `BikeShopManager.Infrastructure/Database` :
 
| Script | Schéma |
| --- | --- |
| `Db_Schema_Persons.sql` | Utilisateurs, clients, employés, rôles, refresh tokens |
| `Db_Schema_Stock.sql` | Catalogue et stock |
| `Db_Schema_Shop.sql` | Commandes, ventes et factures |
 
La description détaillée du modèle (tables, conventions, règles métier) est dans la [description de la base](./BikeShopManager.Infrastructure/Database/readme.md). Les scripts utilisés par Docker pour initialiser la base sont dans le dossier [`sql`](../sql) à la racine du dépôt.
 
## 🧪 Tests et formatage
 
Le projet de tests utilise **xUnit** :
 
```bash
dotnet test
```
 
Le formatage du code est assuré par **CSharpier**, déclaré comme outil local :
 
```bash
dotnet tool restore
dotnet csharpier format .
```
 
## 🐳 Docker
 
Le `Dockerfile` construit l'API en plusieurs étapes (restore, build, publish, image finale) à partir des images .NET 10. L'image finale expose le port `7105` et sert l'API en HTTPS avec le certificat monté depuis le dossier `certs`.
 
Les commandes Docker Compose et la génération des certificats sont décrites dans [docker.md](../docker.md).
 
## 📋 Sauvegarde de appsettings.Development.json
 
> [!NOTE]
> Projet de formation : ces valeurs ne servent qu'au développement local.
 
> [!IMPORTANT]
> Si vous réutilisez ce projet, remplacez ces valeurs par les vôtres et ne les ajoutez pas aux fichiers de documentation.
 
```json
{
  "JwtSettings": {
    "Secret": "2141ce53a8880b92984a4d2496f3c2bcff5354757e30b3a4566cda137558d25a",
    "Issuer": "JwtApp",
    "Audience": "JwtAppUsers",
    "ExpirationInMinutes": 15,
    "RefreshTokenDays": 7
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=JONATHAN\\DATAVIZ;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "TechnofuturConnection": "Data Source=GOS-VDI406\\TFTIC;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "DockerConnection": "Server=bikeshopmanager-db;Database=BikeShopManagerWebApp;User Id=sa;Password=Test1234=;Trust Server Certificate=True"
  }
}
```
