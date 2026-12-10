# 🗄️ BikeShopManager : Base de données

![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927?logo=microsoftsqlserver&logoColor=white)
![Dapper](https://img.shields.io/badge/ORM-Dapper-0A66C2)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)

Base de données du projet Bike Shop Manager : création par Docker, conventions, tables et règles métier.

> [!NOTE]
> Pour la vue d'ensemble du projet, voir le [README principal](../readme.md). Les fonctionnalités et leur avancement y sont décrits dans [Fonctionnalités](../readme.md#-fonctionnalités). L'accès aux données (Dapper, repositories) est décrit dans la [documentation du Backend](../Backend/readme.md#-base-de-données).

## 📑 Sommaire

- [🧾 Informations générales](#-informations-générales)
- [🧩 Contenu du dossier](#-contenu-du-dossier)
- [🐳 Initialisation par Docker](#-initialisation-par-docker)
- [📏 Conventions](#-conventions)
- [📇 Tables](#-tables)
- [📜 Règles métier](#-règles-métier)

## 🧾 Informations générales

| | |
| --- | --- |
| Base | `bikeshopmanager` |
| Système | SQL Server 2019 |
| Accès aux données | Dapper (ORM) |
| Backend | ASP.NET Core 10 |

## 🧩 Contenu du dossier

```text
Database/
├── init/         # Scripts de création de la base, exécutés automatiquement par Docker
├── Diagrams/     # Diagrammes du schéma (draw.io, dbml) et leur générateur
└── readme.md     # Ce fichier : description du modèle de données
```

Les diagrammes et la façon de les ouvrir sont décrits dans [Diagrams/README.md](Diagrams/README.md).

## 🐳 Initialisation par Docker

Le dossier `init/` est monté en lecture seule dans le conteneur `bikeshopmanager-db-init` (voir [`compose.yml`](../compose.yml)). Au lancement de `docker compose up` :

1. Ce conteneur attend que SQL Server soit prêt, puis exécute `init.sql` avec `sqlcmd`.
2. `init.sql` crée la base `bikeshopmanager` si elle n'existe pas, puis inclut les scripts de chaque schéma (`:r`).
3. L'API ne démarre que si cette initialisation s'est terminée sans erreur.

Les scripts sont inclus dans cet ordre, car Shop référence des tables de Persons et de Stock :

| Ordre | Script | Contenu | État |
| :---: | --- | --- | --- |
| 1 | `init_Persons.sql` | Utilisateurs, clients, employés, rôles, refresh tokens | 🟢 Actif |
| 2 | `init_Stock.sql` | TVA, marques, catégories, emplacements, articles, modèles, exemplaires, images | 🟢 Actif |
| 3 | `init_Shop.sql` | Devis, commandes, bons de livraison, ventes, factures, paiements, journal d'audit | 📋 Désactivé (ligne commentée dans `init.sql`) : schéma pas terminé, voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md) |

Des données de départ sont insérées seulement si la table est vide :

| Table | Données |
| --- | --- |
| `Persons.Roles` | Admin, Manager, Seller, Mechanic |
| `Stock.VatRates` | Standard (21 %), Reduced (6 %) |
| `Stock.Locations` | Showroom, Stock |

Le compte administrateur n'est pas créé ici : c'est l'API qui l'ajoute au démarrage (`AdminSeederHostedService`), voir [Première connexion](../readme.md#-première-connexion).

> [!IMPORTANT]
> Les scripts sont **idempotents** : un schéma, une table ou un index n'est créé que s'il n'existe pas encore (`IF OBJECT_ID(...) IS NULL`, `IF NOT EXISTS (...)`). Ils sont donc relancés sans risque à chaque `docker compose up` et ne touchent pas aux données existantes.
>
> Conséquence : **modifier une table déjà créée n'a aucun effet** sur une base existante. Pour repartir d'une base neuve, supprimer le volume `bikeshopmanager-db-data`.

> [!TIP]
> Après une modification d'un script, régénérer les diagrammes :
>
> ```bash
> dotnet run Database/Diagrams/GenerateDiagrams.cs
> ```

## 📏 Conventions

Persons et Stock respectent toutes ces conventions. Shop, encore désactivé, respecte le nommage et les types, mais ses colonnes `Status` n'ont pas encore de contrainte `CHECK` : voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md).

### 🔤 Nommage

- Schémas, tables et colonnes en **anglais**, en PascalCase. Tables au pluriel : `Persons.Users`, `Stock.BikeUnits`.
- Clés étrangères nommées `<TableRéférencée au singulier>Id` : `UserId`, `BrandId`, `BikeModelId`.
- Valeurs textuelles (statuts, domaines, données de départ) en anglais : `'InStock'`, `'Bike'`, `'Seller'`.

### 🔢 Types

| Usage | Type |
| --- | --- |
| Clé primaire | `Id INT NOT NULL IDENTITY(1,1)`. Seule exception : `Persons.EmployeeRoles`, clé composite `(EmployeeId, RoleId)` |
| Date d'ajout | `CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()` |
| Date de mise à jour | `UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()`. Absente de `Persons.EmployeeRoles`, `Persons.RefreshTokens` et `Shop.AuditLogs` |
| Prix et montants | `DECIMAL(10,2)` (catalogue, lignes, totaux, paiements) |
| Taux de TVA | `DECIMAL(5,2)`, en pourcentage (21.00 = 21 %) |
| Statut, domaine | `NVARCHAR(50)` avec contrainte `CHECK` sur les valeurs permises, mappé en enum C# (stocké par son nom) |
| Booléen | `BIT NOT NULL` avec une valeur par défaut |
| Date sans heure | `DATE` (naissance, embauche, fin de contrat) |
| EAN | `NVARCHAR(13) NULL`, chiffres uniquement (`CHECK`), unique quand il est renseigné |

### 🔗 Contraintes et index

Toutes les contraintes et tous les index sont nommés :

| Préfixe | Rôle | Exemple |
| --- | --- | --- |
| `PK_<Table>` | Clé primaire | `PK_Users` |
| `FK_<Table>_<TableRéférencée>` | Clé étrangère | `FK_Articles_Brands` |
| `UQ_<Table>_<Colonnes>` | Contrainte unique | `UQ_Roles_Name` |
| `CK_<Table>_<Règle>` | Contrainte CHECK | `CK_BikeUnits_Status` |
| `DF_<Table>_<Colonne>` | Valeur par défaut | `DF_Users_CreatedAt` |
| `UX_<Table>_<Colonne>` | Index unique filtré (`WHERE <Colonne> IS NOT NULL`), pour une colonne unique mais facultative | `UX_Users_Email` |
| `IX_<Table>_<Colonnes>` | Index de recherche (clés étrangères les plus consultées, nom des utilisateurs) | `IX_Articles_BrandId` |

Les clés étrangères n'ont pas de suppression en cascade, sauf `RefreshTokens` → `Employees`. Les clients, employés, articles et modèles de vélos ont une colonne `IsActive` : on les archive (`IsActive = 0`) au lieu de les supprimer.

## 📇 Tables

Les tables de Persons et de Stock décrivent les scripts `init_Persons.sql` et `init_Stock.sql`.

> [!NOTE]
> Pour alléger les tableaux, les colonnes `CreatedAt` et `UpdatedAt` n'y figurent pas : elles sont présentes dans toutes les tables, sauf mention contraire (voir [Types](#-types)). Colonne **Requis** : ✔️ = `NOT NULL`.

### 👥 Schéma Persons

#### `Persons.Users`

Toutes les personnes, clients et employés confondus.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `FirstName` | `NVARCHAR(100)` | ✔️ | |
| `LastName` | `NVARCHAR(100)` | ✔️ | |
| `Email` | `NVARCHAR(256)` | | Unique quand il est renseigné (`UX_Users_Email`). Obligatoire pour un employé car c'est son identifiant de connexion (vérifié par l'API) |
| `PhoneNumber` | `NVARCHAR(20)` | | |
| `Address` | `NVARCHAR(200)` | | |
| `City` | `NVARCHAR(50)` | | |
| `ZipCode` | `NVARCHAR(10)` | | |
| `Country` | `NVARCHAR(50)` | | |
| `BirthDate` | `DATE` | | |
| `AllowMarketing` | `BIT` | ✔️ | Défaut 0. Accepte de recevoir des infos marketing |

**Index** : `IX_Users_LastName_FirstName` (recherche par nom).

#### `Persons.Customers`

Les utilisateurs qui sont des clients.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `UserId` | `INT` | ✔️ | FK → `Users`, unique |
| `VatNumber` | `NVARCHAR(20)` | | Pour les clients pro |
| `IsActive` | `BIT` | ✔️ | Défaut 1. Pour archiver un client |

#### `Persons.Employees`

Les utilisateurs qui sont des employés. Le login est l'email de l'utilisateur. Les rôles passent par `Roles` et `EmployeeRoles`.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `UserId` | `INT` | ✔️ | FK → `Users`, unique |
| `PasswordHash` | `NVARCHAR(255)` | ✔️ | |
| `SecurityStamp` | `NVARCHAR(64)` | ✔️ | Valeur aléatoire, régénérée pour invalider les sessions, par exemple à la désactivation de l'employé |
| `AccessFailedCount` | `INT` | ✔️ | Défaut 0. Nombre d'échecs de connexion |
| `LockoutEnd` | `DATETIMEOFFSET` | | Fin du verrouillage du compte |
| `HiredAt` | `DATE` | ✔️ | Date d'embauche |
| `ContractEndAt` | `DATE` | | Date de fin de contrat |
| `IsActive` | `BIT` | ✔️ | Défaut 1. Pour garder les anciens employés |

**Check** : `CK_Employees_Contract`, `ContractEndAt` est vide ou postérieure ou égale à `HiredAt`.

#### `Persons.Roles`

La liste des rôles.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(50)` | ✔️ | Unique |
| `NormalizedName` | `NVARCHAR(50)` | ✔️ | Unique. Nom en majuscules |

**Données de départ** : Admin, Manager, Seller, Mechanic.

#### `Persons.EmployeeRoles`

Les rôles attribués à chaque employé. Pas de `UpdatedAt` : une ligne est ajoutée ou supprimée, jamais modifiée.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `EmployeeId` | `INT` | ✔️ | Clé primaire composite, FK → `Employees` |
| `RoleId` | `INT` | ✔️ | Clé primaire composite, FK → `Roles` |

**Index** : `IX_EmployeeRoles_RoleId`.

#### `Persons.RefreshTokens`

Les refresh tokens des employés (rotation des tokens). Pas de `UpdatedAt`.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `EmployeeId` | `INT` | ✔️ | FK → `Employees`, `ON DELETE CASCADE` |
| `TokenHash` | `NVARCHAR(255)` | ✔️ | Unique. Seul le hash du token est stocké |
| `ExpiresAt` | `DATETIME2` | ✔️ | Date d'expiration |
| `RevokedAt` | `DATETIME2` | | Date de révocation |
| `ReplacedByTokenHash` | `NVARCHAR(255)` | | Hash du token qui l'a remplacé lors de la rotation |

**Index** : `IX_RefreshTokens_EmployeeId`.

### 📦 Schéma Stock

#### `Stock.VatRates`

Les taux de TVA.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Label` | `NVARCHAR(50)` | ✔️ | Unique. Standard, Reduced… |
| `Rate` | `DECIMAL(5,2)` | ✔️ | 21.00, 6.00… |

**Check** : `CK_VatRates_Rate`, taux compris entre 0 et 100.
**Données de départ** : Standard (21 %), Reduced (6 %).

#### `Stock.Brands`

Les marques d'articles et de vélos.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(50)` | ✔️ | Unique |

#### `Stock.Categories`

Les catégories d'articles et de vélos, en arborescence.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(50)` | ✔️ | |
| `Description` | `NVARCHAR(255)` | | |
| `ParentCategoryId` | `INT` | | FK → `Categories`. Catégorie parente |
| `Domain` | `NVARCHAR(50)` | ✔️ | `'Article'` ou `'Bike'` |

**Unique** : `UQ_Categories_Domain_ParentCategoryId_Name`, un nom est unique sous un même parent et dans un même domaine.
**Check** : `CK_Categories_Domain` (valeurs permises), `CK_Categories_NotOwnParent` (une catégorie n'est pas son propre parent).

> [!NOTE]
> Une sous-catégorie doit avoir le même `Domain` que son parent. Cette règle est vérifiée par l'API, pas par le SQL.

#### `Stock.Locations`

Les emplacements physiques des vélos.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(50)` | ✔️ | Unique |

**Données de départ** : Showroom, Stock.

#### `Stock.Articles`

Les accessoires en stock dans le magasin.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(100)` | ✔️ | |
| `BrandId` | `INT` | ✔️ | FK → `Brands` |
| `Description` | `NVARCHAR(255)` | | |
| `CategoryId` | `INT` | ✔️ | FK → `Categories` |
| `PurchasePriceExclVat` | `DECIMAL(10,2)` | ✔️ | Prix d'achat HTVA |
| `SalePriceInclVat` | `DECIMAL(10,2)` | ✔️ | Prix de vente TVAC |
| `VatRateId` | `INT` | ✔️ | FK → `VatRates`. Diffère selon le type d'article : nourriture 6 %, vêtements ou autres 21 % |
| `AvailableQuantity` | `INT` | ✔️ | Défaut 0. Quantité disponible |
| `MinQuantity` | `INT` | ✔️ | Défaut 0. Seuil de réapprovisionnement |
| `MaxQuantity` | `INT` | | |
| `EAN` | `NVARCHAR(13)` | | Unique quand il est renseigné (`UX_Articles_EAN`) |
| `IsActive` | `BIT` | ✔️ | Défaut 1. Pour archiver un article |

**Check** : `CK_Articles_Prices` (prix ≥ 0), `CK_Articles_EAN` (chiffres uniquement), `CK_Articles_Quantities` (quantités ≥ 0 et `MaxQuantity` ≥ `MinQuantity`).
**Index** : `IX_Articles_BrandId`, `IX_Articles_CategoryId`.

#### `Stock.BikeModels`

Les modèles de vélos (fiche catalogue).

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `Name` | `NVARCHAR(100)` | ✔️ | |
| `BrandId` | `INT` | ✔️ | FK → `Brands` |
| `Model` | `NVARCHAR(100)` | ✔️ | |
| `Description` | `NVARCHAR(255)` | | |
| `CategoryId` | `INT` | ✔️ | FK → `Categories` |
| `PurchasePriceExclVat` | `DECIMAL(10,2)` | ✔️ | Prix d'achat HTVA |
| `SalePriceInclVat` | `DECIMAL(10,2)` | ✔️ | Prix de vente TVAC |
| `VatRateId` | `INT` | ✔️ | FK → `VatRates` |
| `EAN` | `NVARCHAR(13)` | | Unique quand il est renseigné (`UX_BikeModels_EAN`) |
| `IsActive` | `BIT` | ✔️ | Défaut 1 |

**Check** : `CK_BikeModels_Prices` (prix ≥ 0), `CK_BikeModels_EAN` (chiffres uniquement).
**Index** : `IX_BikeModels_BrandId`, `IX_BikeModels_CategoryId`.

#### `Stock.BikeUnits`

Les vélos physiques en stock dans le magasin.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `BikeModelId` | `INT` | ✔️ | FK → `BikeModels` |
| `SerialNumber` | `NVARCHAR(100)` | ✔️ | Unique. Numéro de série |
| `LocationId` | `INT` | ✔️ | FK → `Locations` |
| `Status` | `NVARCHAR(50)` | ✔️ | Défaut `'InStock'`. Valeurs : `'InStock'`, `'Reserved'`, `'Sold'` |

**Check** : `CK_BikeUnits_Status` (valeurs permises).
**Index** : `IX_BikeUnits_BikeModelId`.

#### `Stock.Images`

Les images d'un article ou d'un modèle de vélo.

| Colonne | Type | Requis | Détail |
| --- | --- | :---: | --- |
| `Id` | `INT` | ✔️ | Clé primaire, identity |
| `ArticleId` | `INT` | | FK → `Articles` |
| `BikeModelId` | `INT` | | FK → `BikeModels` |
| `Url` | `NVARCHAR(255)` | ✔️ | |
| `ImageName` | `NVARCHAR(100)` | ✔️ | Texte affiché si l'image ne s'affiche pas |

**Check** : `CK_Images_SingleOwner`, exactement un des deux champs (`ArticleId` ou `BikeModelId`) est renseigné.
**Index** : `IX_Images_ArticleId`, `IX_Images_BikeModelId`.

### 🧾 Schéma Shop (gestion commerciale)

> [!WARNING]
> Cette section décrit le modèle **visé**, pas encore le script `init_Shop.sql` : celui-ci est désactivé et incomplet (valeurs des `Status` sans contrainte `CHECK`, factures reliées à rien, noms anglais du SQL à reporter ici). Voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md).

#### Commandes

Les fiches de commande d'un client. Un devis est une commande au statut Devis.

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id du client | ✔️ | |
| Id de l'employé en charge de la commande | ✔️ | |
| Status | ✔️ | Devis, Confirmée, Facturée, Annulée, Expirée |
| Numéro de devis | ✔️ | Unique |
| Numéro de commande | | Index unique filtré |
| Date de validité du devis | | |
| Date de confirmation | | |

#### Lignes de commande

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id de la commande | ✔️ | |
| Type de ligne | ✔️ | Article, vélo, main-d'œuvre ? |
| Id de l'article | | |
| Id du vélo | | |
| Id de l'exemplaire physique du vélo | | Renseigné à la confirmation, quand le vélo est réservé |
| Libellé | | Obligatoire pour la main-d'œuvre |
| Quantité | ✔️ | `CHECK > 0` |
| Prix unitaire HTVA | ✔️ | |
| Id du taux de TVA | ✔️ | |
| Status de l'article | ✔️ | En stock, en commande, inconnu… |

**Check** selon le type de ligne : Article exige l'id de l'article, Vélo exige l'id du vélo, Main-d'œuvre exige le libellé sans id d'article ni de vélo.

#### Bons de livraison

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id de la commande | ✔️ | Unique |
| Status | ✔️ | Prêt, Facturé, Annulé |
| Date de notification au client | | |

#### Ventes

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id du client | | Devient obligatoire pour la vente d'un vélo : une facture et une garantie ont besoin d'un client identifié |
| Id de l'employé en charge de la vente | ✔️ | |
| Id du bon de livraison | | Index unique filtré |
| Status | ✔️ | En cours, Payée, Annulée |
| Total HTVA | ✔️ | |
| Total TVA | ✔️ | |
| Total TVAC | ✔️ | |
| Date de la vente | ✔️ | |

- Une vente qui contient une ligne avec l'id d'un exemplaire de vélo ne peut pas passer au statut Payée tant qu'aucune facture n'y est rattachée.
- Une vente qui contient un vélo doit avoir un id client.
- Le statut de l'exemplaire de vélo passe à Vendu uniquement à l'émission de la facture, pas à la création de la vente.

#### Lignes de vente

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id de la vente | ✔️ | |
| Libellé | ✔️ | |
| Quantité | ✔️ | `CHECK > 0` |
| Prix unitaire HTVA | ✔️ | |
| Id du taux de TVA ou copie du taux ? | ✔️ | |
| Id de l'article | | |
| Id d'un vélo (physique) | | Un vélo ne peut pas être vendu hors facture |

#### Factures

Une facture ne peut pas être supprimée : retirer le droit `DELETE` sur la table.

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Numéro de facture | ✔️ | Unique |
| Status | ✔️ | Émise, Payée, Annulée |
| Date d'émission | ✔️ | |

#### Paiements

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id de la vente | | |
| Id d'une commande | | Pour les acomptes |
| Montant | ✔️ | `CHECK > 0` |
| Mode de paiement | ✔️ | Espèces, Carte, Virement, Autre |
| Date de paiement | ✔️ | |

**Contrainte** : l'un des deux champs (id de la vente ou id de la commande) doit être renseigné.

#### Journal d'audit (AuditLogs)

Le journal des actions importantes : qui a fait quoi, sur quel objet, et quand. Si une facture est annulée ou qu'un vélo disparaît de la réserve, on peut retrouver l'auteur et le moment. La consigne demande des « logs d'audit ». Le Manager peut ainsi contrôler l'activité de son équipe.

| Champ | Requis | Détail |
| --- | :---: | --- |
| Id | ✔️ | Clé primaire |
| Id de l'employé | | Auteur de l'action |
| Action effectuée | ✔️ | Confirmation d'une commande, émission d'une facture, annulation d'une facture… |
| Entité | ✔️ | L'objet concerné, par exemple la commande 42 |
| Id de l'entité | | |
| Détails | | JSON ? |
| Adresse IP | | |
| Date de l'action | ✔️ | Défaut `SYSUTCDATETIME()` |

## 📜 Règles métier

**Devis, commandes et livraison**

- Les commandes sont converties en bon de livraison, puis en factures.
- Un devis confirmé réserve les exemplaires d'un vélo (statut Réservé).
- Un devis expiré ou annulé libère le statut d'un exemplaire de vélo.
- Un bon de livraison se crée uniquement depuis une commande Confirmée, puis le client est prévenu.

**Facturation et paiement**

- Facturer depuis un bon de livraison crée la **Vente**, ses lignes et la facture.
- Le bon passe à **Facturé**, la commande à **Facturée** et les exemplaires à **Vendu**.
- Une vente contenant un vélo exige l'id du bon de livraison et l'id du client, et ne passe à **Payée** qu'avec une facture.
- Une facture ne peut pas être supprimée.
- Les acomptes sont déduits du solde au paiement final.

**Calculs**

- Totaux de ligne, totaux de commande, montant payé et reste à payer sont calculés, jamais stockés (sauf les totaux des ventes ?).
- Le total d'une ligne vaut quantité × prix. Le montant déjà payé et le reste à payer sont calculés à partir de la somme des paiements.

**Audit et stock**

- Chaque action sensible écrit une entrée dans le journal d'audit, dans la même transaction.
- Une sous-catégorie doit avoir le même `Domain` que son parent.
