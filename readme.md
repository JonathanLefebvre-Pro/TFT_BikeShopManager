# 🚲 Bike Shop Manager

API REST sécurisée pour la gestion commerciale d'un magasin de vélos, accompagnée de son client web Angular.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?logo=angular&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/license-GPL--3.0-blue)

## 📋 Contexte

Projet réalisé dans le cadre d'une formation .NET : une **API REST** complète, protégée par **authentification JWT**, destinée à gérer un magasin de vélos. Le client qui consomme l'API est développé avec **Angular**.

> ⚠️ **Environnement de développement uniquement** : les mots de passe, jetons et clés présents dans ce dépôt (notamment dans les fichiers de documentation) ne servent qu'au développement local. Ne les réutilisez jamais en production.

## ✨ Fonctionnalités
 
- **Clients** : gestion de la clientèle
- **Utilisateurs et rôles** : employés, contrôle d'accès par rôle
- **Stock** : articles, vélos et leur disponibilité
- **Commandes** : création et suivi des commandes
- **Sécurité** : authentification JWT et autorisation par rôle

## 🧱 Stack technique
 
| Couche | Technologies |
| --- | --- |
| Frontend | Angular, TypeScript |
| Backend | .NET 10, C#, Clean Architecture |
| Base de données | SQL Server |
| Gestion des secrets | OpenBao |
| Infrastructure | Docker, Docker Compose, Dev Containers |

## 📁 Structure du dépôt
 
```text
.
├── Backend/        # API .NET 10 (Clean Architecture)
├── Frontend/       # Client Angular
├── Database/       # Base de données
│   ├── init/       # Scripts d'init SQL (exécutés par le conteneur d'initialisation)
│   ├── Diagrams/   # Diagrammes du schéma (draw.io, dbml) et leur générateur
│   └── readme.md   # Description de la base
├── openbao/        # Configuration et policies OpenBao
├── .vscode/        # Configuration de l'éditeur
├── compose.yml     # Orchestration Docker (API, SQL Server, init DB, OpenBao)
├── .env.sample     # Modèle des variables d'environnement
├── docker.md       # Guide Docker, OpenBao et DevContainer
└── instructions.md # Cahier des charges du projet
```

## 🚀 Démarrage rapide
 
### Prérequis
 
- [Docker](https://docs.docker.com/get-docker/) et Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (pour générer les certificats de développement ou travailler hors conteneur)
- [VS Code](https://code.visualstudio.com/) avec l'extension Dev Containers (optionnel)

### Lancer l'application
 
1. Cloner le dépôt :
   
```bash
git clone https://github.com/JonathanLefebvre-Pro/TFT_BikeShopManager.git
cd TFT_BikeShopManager
```
 
2. Créer le fichier d'environnement à partir du modèle, puis adapter les valeurs :
```bash
cp .env.sample .env
```
 
3. Démarrer les conteneurs (API, SQL Server, initialisation de la base, OpenBao) :
```bash
docker compose up --build -d
```
 
4. Initialiser OpenBao (init, unseal, AppRole) en suivant la section dédiée de [docker.md](docker.md#openbao).
Pour arrêter l'ensemble :
 
```bash
docker compose down
```
 
Le détail des commandes Docker, la génération des certificats HTTPS, la restauration du volume OpenBao et l'utilisation des Dev Containers sont décrits dans [docker.md](docker.md).
 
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
