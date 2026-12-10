# 🎨 BikeShopManager : Frontend
 
![Angular](https://img.shields.io/badge/Angular-22-DD0031?logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-4-06B6D4?logo=tailwindcss&logoColor=white)
![Vitest](https://img.shields.io/badge/Vitest-5-6E9F18?logo=vitest&logoColor=white)
![Node.js](https://img.shields.io/badge/Node.js-24-5FA04E?logo=nodedotjs&logoColor=white)
![Nginx](https://img.shields.io/badge/Nginx-009639?logo=nginx&logoColor=white)
 
Client web **Angular** de l'API REST Bike Shop Manager : authentification JWT, gestion des clients et des employés, avec un accès aux pages selon le rôle de l'utilisateur connecté.
 
> [!NOTE]
> Pour la vue d'ensemble du projet, voir le [README principal](../readme.md). Pour l'API consommée par ce client, voir la [documentation du Backend](../Backend/readme.md).
 
> [!IMPORTANT]
> Les pages **Stock** et **Gestion commerciale** sont des squelettes en cours de développement.

## 📑 Sommaire
 
- [✨ Fonctionnalités](#-fonctionnalités)
- [🧱 Stack technique](#-stack-technique)
- [📁 Structure du projet](#-structure-du-projet)
- [🧭 Routes](#-routes)
- [🔐 Authentification et rôles](#-authentification-et-rôles)
- [🚀 Démarrage](#-démarrage)
- [📜 Scripts npm](#-scripts-npm)
- [🧪 Tests](#-tests)
- [🐳 Docker et Nginx](#-docker-et-nginx)

## ✨ Fonctionnalités
 
| | Fonctionnalité | Détail | Statut |
| --- | --- | --- | --- |
| 🔐 | Authentification | Connexion, renouvellement automatique du token, déconnexion | 🟢 Disponible |
| 👥 | Clients | Liste, ajout, édition | 🟢 Disponible |
| 🧑‍💼 | Employés | Liste, ajout, édition, profil | 🟢 Disponible |
| 📦 | Stock | Page squelette | 🚧 En cours |
| 🛒 | Gestion commerciale | Page squelette (devis, commandes, ventes, factures, paiements) | 🚧 En cours |

## 🧱 Stack technique
 
| Domaine | Technologies |
| --- | --- |
| 🅰️ Framework | Angular 22 (routing, formulaires, `HttpClient`) |
| 🔷 Langage | TypeScript 6 |
| 🎨 Styles | Tailwind CSS 4, SCSS |
| 🖼️ Icônes | `@ng-icons` (Material Icons) |
| ♻️ Réactif | RxJS, signals Angular |
| 🧪 Tests | Vitest, jsdom |
| 🧹 Formatage | Prettier |
| 🌐 Production | Nginx (conteneur non privilégié) |

## 📁 Structure du projet
 
Le code est organisé en couches dans `src/app` :
 
```text
src/app/
├── appCore/            # Cœur applicatif
│   ├── abstraction/    #   Interfaces des repositories
│   ├── dtos/           #   DTOs (auth, clients, employés, rôles…)
│   ├── enum/           #   Énumérations (rôles)
│   └── pipes/
├── domain/             # Modèles métier (customer, employee, role, user)
├── infrastructure/     # Accès à l'extérieur
│   ├── guards/         #   AuthGuard, LoginGuard, RoleGuard
│   ├── interceptors/   #   authInterceptor, logInterceptor
│   ├── services/       #   Services HTTP (auth, clients, employés, rôles)
│   └── utilities/
└── presentation/       # Interface utilisateur
    ├── components/     #   auth, main (customers, employees, stock, shop), shared
    ├── directives/
    ├── forms/          #   Modèles et validations de formulaires
    ├── mappers/
    └── styles/
```

Des alias de chemins sont définis dans `tsconfig.json` : `@/`, `@appCore/`, `@domain/`, `@infrastructure/`, `@presentation/`, `@components/`, `@directives/` et `@forms/`.

## 🧭 Routes
 
| Route | Page | Protection |
| --- | --- | --- |
| `/` | Connexion | `LoginGuard` |
| `/main/customers` | Clients : `list`, `add`, `edit/:id` | `AuthGuard` |
| `/main/employees` | Employés : `list`, `add`, `edit/:id`, `profile` | `AuthGuard` |
| `/main/stock` | Stock | `AuthGuard` |
| `/main/shop` | Gestion commerciale | `AuthGuard` |
| `/error` | Page d'erreur | Aucune |
 
`/main` redirige par défaut vers la liste des clients.
 
## 🔐 Authentification et rôles
 
- 🔑 Le **token d'accès JWT** est conservé en mémoire (signal Angular), pas dans le stockage du navigateur.
- 🔄 Le renouvellement passe par l'endpoint `api/Auth/RefreshAsync` avec `withCredentials`, y compris au démarrage de l'application.
- 🧷 L'`authInterceptor` ajoute l'en-tête `Authorization: Bearer …` à chaque requête. Sur une réponse `401`, il tente un renouvellement du token puis rejoue la requête. Si le renouvellement échoue, la session est effacée.
- 🛡️ `RoleGuard` autorise l'accès à une route selon les rôles attendus : `Admin`, `Manager`, `Seller`, `Mechanic`.
## 🚀 Démarrage
 
### 🐳 Avec la stack complète (Docker Compose)
 
Depuis la racine du dépôt, après avoir préparé `.env` et OpenBao (voir [docker.md](../docker.md)) :
 
```bash
docker compose up --build -d
```
 
Le client est alors disponible sur [http://localhost:8080](http://localhost:8080).
 
### 💻 Avec le DevContainer (développement)
 
1. Dans VS Code, ouvrez le dossier `Frontend` puis lancez **Reopen in Container**. Les dépendances sont installées automatiquement (`npm ci`).
2. Démarrez le serveur de développement :
```bash
npm start
```
 
Le port `4200` du conteneur est publié sur [http://localhost:8080](http://localhost:8080).
 
> [!WARNING]
> Les appels `/api` sont redirigés vers `https://bikeshopmanager-api:7105` (voir `src/proxy.conf.json`). Ce nom n'est résolu que dans le réseau Docker : l'API doit y être démarrée. Hors Docker, adaptez la propriété `target` du fichier.
 
### 📋 Prérequis hors Docker
 
- Node.js 24 (version utilisée par le `Dockerfile`)
- npm
## 📜 Scripts npm
 
| Commande | Description |
| --- | --- |
| `npm start` | Serveur de développement sur le port `4200`, accessible depuis l'extérieur du conteneur, avec rechargement automatique |
| `npm run build` | Build de production dans `dist/` |
| `npm run watch` | Build en continu (configuration `development`) |
| `npm test` | Tests unitaires |
 
## 🧪 Tests
 
Les tests unitaires s'exécutent avec [Vitest](https://vitest.dev/) :
 
```bash
npm test
```
 
## 🐳 Docker et Nginx
 
Le `Dockerfile` construit l'application en plusieurs étapes :
 
1. 🏗️ **Build** : `npm ci` puis `npm run build` avec Node 24.
2. 💻 **Dev** : image utilisée par le DevContainer.
3. 🌐 **Final** : les fichiers statiques sont servis par Nginx (non privilégié) sur le port `8080`.
`nginx.conf` gère le routage Angular (`index.html` en repli), le proxy `/api/` vers `bikeshopmanager-api:7105`, la compression gzip et le cache longue durée des fichiers statiques.
