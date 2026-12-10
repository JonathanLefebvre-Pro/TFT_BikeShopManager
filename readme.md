# 🚲 Bike Shop Manager

API REST sécurisée pour la gestion d'un magasin de vélos (clients, employés, stock, commandes et ventes), accompagnée de son client web Angular.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?logo=angular&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/license-GPL--3.0-blue)

## 📑 Sommaire

- [📋 Contexte](#-contexte)
- [✨ Fonctionnalités](#-fonctionnalités)
- [🧱 Stack technique](#-stack-technique)
- [📁 Structure du dépôt](#-structure-du-dépôt)
- [🚀 Démarrage rapide](#-démarrage-rapide)
- [📖 Documentation](#-documentation)
- [📄 Licence](#-licence)

## 📋 Contexte

Projet réalisé dans le cadre d'une formation .NET : une **API REST** complète, protégée par **authentification JWT**, destinée à gérer un magasin de vélos. Le client qui consomme l'API est développé avec **Angular**.

> ⚠️ **Environnement de développement uniquement** : les mots de passe, jetons et clés présents dans ce dépôt (notamment dans les fichiers de documentation) ne servent qu'au développement local. Ne les réutilisez jamais en production.

## ✨ Fonctionnalités

| | Fonctionnalité | Détail | Backend | Frontend |
| --- | --- | --- | :---: | :---: |
| 🔐 | Authentification | Connexion, renouvellement automatique du jeton, déconnexion | 🟢 | 🟢 |
| 👥 | Clients | Liste paginée, ajout, modification, activation et désactivation | 🟢 | 🟢 |
| 🧑‍💼 | Employés et rôles | Liste, ajout, modification, mot de passe, contrôle d'accès par rôle (Admin, Manager, Seller, Mechanic) | 🟢 | 🟢 |
| 📦 | Stock | Articles, modèles et exemplaires de vélos, marques, catégories, emplacements, taux de TVA, images | 🚧 | 🚧 |
| 🧾 | Devis, commandes et livraison | Devis confirmé en commande avec réservation d'un vélo, bon de livraison | 📋 | 📋 |
| 💶 | Facturation et paiement | Vente et facture depuis le bon de livraison, acomptes, paiement final | 📋 | 📋 |
| 🛒 | Vente au comptoir *(bonus)* | Vente d'accessoires sans commande ni facture | 📋 | 📋 |

🟢 disponible · 🚧 en cours · 📋 à développer

> [!WARNING]
> Les routes du stock ne sont pas encore protégées par authentification : voir le [readme du backend](Backend/readme.md#stock-endpoints).

## 🧱 Stack technique

| Couche | Technologies |
| --- | --- |
| Frontend | Angular 22, TypeScript 6, Tailwind CSS 4, Vitest, servi par Nginx en production |
| Backend | ASP.NET Core 10, C#, Clean Architecture, CQS (dispatcher maison), Dapper, FluentValidation, JWT (refresh token en cookie), Argon2, Serilog, xUnit |
| Documentation de l'API | OpenAPI et Scalar |
| Base de données | SQL Server 2019 |
| Gestion des secrets | OpenBao (AppRole) |
| Infrastructure | Docker, Docker Compose, Dev Containers |

## 📁 Structure du dépôt
 
```text
.
├── Backend/          # API .NET 10 (Clean Architecture), avec son DevContainer et sa doc (docs/, todo.md)
├── Frontend/         # Client Angular, avec son DevContainer
├── Database/         # Base de données
│   ├── init/         # Scripts d'init SQL (exécutés par le conteneur d'initialisation)
│   ├── Diagrams/     # Diagrammes du schéma (draw.io, dbml) et leur générateur
│   └── readme.md     # Description de la base
├── openbao/          # Configuration et policies OpenBao
├── certs/            # Certificat HTTPS de l'API (généré, non versionné)
├── .vscode/          # Tâches VS Code lancées depuis la racine (Docker, descellement d'OpenBao)
├── compose.yml       # Orchestration Docker (SQL Server, init DB, OpenBao, API, client)
├── .env.sample       # Modèle des variables d'environnement
├── unseal_vault.sh   # Descellement d'OpenBao (clés de dev)
├── docker.md         # Guide Docker, OpenBao et DevContainer
└── instructions.md   # Cahier des charges du projet
```

## 🚀 Démarrage rapide
 
### Prérequis
 
**Pour lancer l'application :**

- [Docker](https://docs.docker.com/get-docker/) et Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download), uniquement pour générer le certificat HTTPS (voir [docker.md](docker.md#generer-certificats))

**Pour développer :**

- [VS Code](https://code.visualstudio.com/) avec l'extension [Dev Containers](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers) (**requise**)

> [!NOTE]
> L'environnement de développement repose sur les DevContainers de `Backend/` et `Frontend/`. Ils montent le code source dans les conteneurs et exposent les ports utiles sur la machine. Celui du Backend passe aussi l'API en `Development` et ouvre les ports de l'API (7105), de SQL Server (1433) et d'OpenBao (8200). Celui du Frontend expose le serveur de dev Angular sur le port 8080. Le `compose.yml` seul ne le fait pas : il sert uniquement à lancer l'application. Voir [docker.md](docker.md#-travailler-avec-un-devcontainer).

### Préparer le dépôt

Ces étapes sont communes aux deux modes de lancement.

1. Cloner le dépôt :

```bash
git clone https://github.com/JonathanLefebvre-Pro/TFT_BikeShopManager.git
cd TFT_BikeShopManager
```

2. Créer le fichier d'environnement à partir du modèle, puis adapter les valeurs :

```bash
cp .env.sample .env
```

3. Générer le certificat HTTPS de l'API dans `certs/`, voir [docker.md](docker.md#generer-certificats).

### 🐳 Lancer en production (Docker uniquement)

1. Démarrer tous les conteneurs (SQL Server, initialisation de la base, OpenBao, API, client) :

```bash
docker compose up --build -d
```

2. Initialiser OpenBao lors du premier lancement (init, unseal, AppRole), puis le desceller à chaque redémarrage : voir [docker.md](docker.md#-openbao). Pour le descellement, le script `./unseal_vault.sh`, à la racine, fait le travail. Il faut le mettre à jour si les clés changent : voir [docker.md](docker.md#unseal-script).
3. Ouvrir l'application sur [http://localhost:8080](http://localhost:8080).

Pour arrêter l'ensemble :

```bash
docker compose down
```

### 💻 Lancer en développement (VS Code et Dev Containers)

> [!IMPORTANT]
> Arrêtez d'abord la stack de production (`docker compose down`) : les DevContainers réutilisent les mêmes noms de conteneurs.

**Backend** (à démarrer en premier) :

1. Ouvrir le dossier `Backend/` dans VS Code, puis lancer **Reopen in Container**. SQL Server, l'initialisation de la base, OpenBao et l'API (en `Development`) démarrent.
2. Desceller OpenBao en lançant `./unseal_vault.sh` depuis la racine du dépôt, sur la machine hôte. Ce script est à mettre à jour si les clés changent : voir [docker.md](docker.md#unseal-script).
3. Démarrer l'API, au choix :
   - **Avec F5 (conseillé pour déboguer)** : la configuration **C#: BikeShopManager Backend Debug** compile le projet, lance l'API avec le débogueur attaché (points d'arrêt, inspection des variables), puis ouvre Scalar dans le navigateur.
   - **Dans le terminal du conteneur**, avec rechargement automatique à chaque modification du code :

     ```bash
     dotnet watch run --project BikeShopManager.WebApi --no-launch-profile
     ```

4. Documentation de l'API (Scalar) : [https://localhost:7105/scalar](https://localhost:7105/scalar).

**Frontend**, dans une seconde fenêtre VS Code :

1. Ouvrir le dossier `Frontend/`, puis lancer **Reopen in Container**. Les dépendances sont installées automatiquement (`npm ci`).
2. Démarrer le serveur de développement :

```bash
npm start
```

3. Ouvrir le client sur [http://localhost:8080](http://localhost:8080). Les appels `/api` sont redirigés vers l'API du DevContainer Backend, qui doit donc être démarrée.

### 👑 Première connexion

Au démarrage, l'API crée un compte administrateur s'il n'existe pas encore, à partir de la section `AdminSeeder` de sa configuration (`appsettings.json`). Avec la configuration de développement :

| Identifiant | Mot de passe |
| --- | --- |
| `admin@bikeshop.be` | `Test1234=` |

Ce compte permet ensuite de créer les autres employés.

Le détail des commandes Docker, d'OpenBao, de la restauration de son volume et des DevContainers se trouve dans [docker.md](docker.md). Les étapes propres à chaque partie sont décrites dans [Backend/readme.md](Backend/readme.md#-démarrage-avec-le-devcontainer) et [Frontend/readme.md](Frontend/readme.md#-démarrage).
 
## 📖 Documentation
 
| Sujet | Lien |
| --- | --- |
| Backend (architecture, API) | [Backend/readme.md](Backend/readme.md) |
| Base de données (schéma, diagrammes) | [Database/readme.md](Database/readme.md) · [Diagrammes](Database/Diagrams/README.md) |
| Frontend (Angular) | [Frontend/readme.md](Frontend/readme.md) |
| Docker, OpenBao, DevContainer | [docker.md](docker.md) |
| Cahier des charges | [instructions.md](instructions.md) |
 
## 📄 Licence
 
Ce projet est distribué sous licence **GPL-3.0**. Voir le fichier [LICENSE.txt](LICENSE.txt).
