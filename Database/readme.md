# Database Description

## Informations générales

    Database : bikeshopmanager
    ORM : Dapper
    Backend : ASP.NET Core 10
    Système de database : SqlServer 2019

## Contenu du dossier

| Élément | Rôle |
| --- | --- |
| [`init/`](init/) | Scripts de création de la base, exécutés automatiquement par Docker |
| [`Diagrams/`](Diagrams/README.md) | Diagrammes du schéma (draw.io, dbml) et leur générateur |
| `readme.md` | Ce fichier : description du modèle de données |

## Initialisation par Docker

Le dossier `init/` est monté en lecture seule dans le conteneur `bikeshopmanager-db-init` (voir [`compose.yml`](../compose.yml)). Au lancement de `docker compose up`, ce conteneur attend que SQL Server soit prêt, puis exécute `init.sql` avec `sqlcmd`. L'API ne démarre que si cette initialisation s'est terminée sans erreur.

`init.sql` crée la base `bikeshopmanager` si elle n'existe pas, puis inclut les scripts de chaque schéma (`:r`), dans cet ordre :

1. `init_Persons.sql` : utilisateurs, clients, employés, rôles, refresh tokens
2. `init_Stock.sql` : TVA, marques, catégories, emplacements, articles, modèles, exemplaires, images
3. `init_Shop.sql` : devis, commandes, ventes, factures, paiements. **Encore désactivé** (ligne commentée dans `init.sql`), car le schéma n'est pas terminé : voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md).

L'ordre compte : Shop référence des tables de Persons et de Stock.

Des données de départ sont insérées seulement si la table est vide :

- `Persons.Roles` : Admin, Manager, Seller, Mechanic
- `Stock.VatRates` : Standard (21 %), Reduced (6 %)
- `Stock.Locations` : Showroom, Stock

Le compte administrateur n'est pas créé ici : c'est l'API qui l'ajoute au démarrage (`AdminSeederHostedService`).

Les scripts sont **idempotents** : un schéma, une table ou un index n'est créé que s'il n'existe pas encore (`IF OBJECT_ID(...) IS NULL`, `IF NOT EXISTS (...)`). Ils sont donc relancés sans risque à chaque `docker compose up` et ne touchent pas aux données existantes. Conséquence : **modifier une table déjà créée n'a aucun effet** sur une base existante. Pour repartir d'une base neuve, supprimer le volume `bikeshopmanager-db-data`.

Après une modification d'un script, régénérer les diagrammes :

```bash
dotnet run Database/Diagrams/GenerateDiagrams.cs
```

## Conventions

Conventions appliquées dans les scripts `init/`. Persons et Stock les respectent entièrement. Shop (encore désactivé) respecte le nommage et les types, mais ses colonnes `Status` n'ont pas encore de contrainte `CHECK` : voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md).

### Nommage

- Schémas, tables et colonnes en **anglais**, en PascalCase. Tables au pluriel : `Persons.Users`, `Stock.BikeUnits`.
- Clés étrangères nommées `<TableRéférencée au singulier>Id` : `UserId`, `BrandId`, `BikeModelId`.
- Valeurs textuelles (statuts, domaines, données de départ) en anglais : `'InStock'`, `'Bike'`, `'Seller'`.

### Types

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

### Contraintes et index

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

## Features

    1. Authentification et rôles : Connexion des employés (JWT), autorisations par rôle. Ex : un vendeur ne peut modifier que ses propres devis et commandes.
    2. Catalogue et stock : Gestion des articles, modèles de vélos et leurs exemplaires.
    3. Clients - Création et recherche de clients.
    4. Devis -> Commande -> Bon de livraison : Confirmation d'un devis avec réservation d'un vélo, création du bon de livraison.
    5. Facturation et paiement : Création de la vente et de la facture depuis le bon de livraison, numérotation continue, facture immuable, acomptes et paiement final.
    6. (Bonus) Vente au comptoir d'accessoires : Vente sans commande ni facture avec modification du stock

    INFOS : 
    - L'ajout d'images n'ajoute rien pour l'instant à la démonstration.
    - L'envoi d'un e-mail au client peut être simulé via l'utilisation d'un faux service qui écrit dans les logs.

## Magasin

Les tables ci-dessous décrivent les scripts `init_Persons.sql` et `init_Stock.sql`. Les colonnes `CreatedAt` / `UpdatedAt` sont présentes partout, sauf mention contraire.

### Tables du Schéma Persons

    Persons.Users - Liste de toutes les personnes, clients et employés confondus
        - Id (PK Identity)
        - FirstName NVARCHAR(100) (Non Null)
        - LastName NVARCHAR(100) (Non Null)
        - Email NVARCHAR(256) (Null, index unique filtré UX_Users_Email) (Obligatoire pour un employé car c'est son identifiant de connexion, vérifié par l'API)
        - PhoneNumber NVARCHAR(20) (Null)
        - Address NVARCHAR(200) (Null)
        - City NVARCHAR(50) (Null)
        - ZipCode NVARCHAR(10) (Null)
        - Country NVARCHAR(50) (Null)
        - BirthDate DATE (Null)
        - AllowMarketing BIT (Non Null, défaut 0) (Accepte de recevoir des infos marketing)
        - CreatedAt, UpdatedAt
        **Index** : IX_Users_LastName_FirstName (recherche par nom)

    Persons.Customers - Liste des utilisateurs étant des clients
        - Id (PK Identity)
        - UserId (FK Users, UQ, Non Null)
        - VatNumber NVARCHAR(20) (Null) (Pour les clients pro)
        - IsActive BIT (Non Null, défaut 1) (Pour archiver un client)
        - CreatedAt, UpdatedAt

    Persons.Employees - Liste des utilisateurs étant des employés
        - Id (PK Identity)
        - UserId (FK Users, UQ, Non Null)
        - PasswordHash NVARCHAR(255) (Non Null)
        - SecurityStamp NVARCHAR(64) (Non Null) (Valeur aléatoire, régénérée pour invalider les sessions, par exemple à la désactivation de l'employé)
        - AccessFailedCount INT (Non Null, défaut 0) (Nombre d'échecs de connexion)
        - LockoutEnd DATETIMEOFFSET (Null) (Fin du verrouillage du compte)
        - HiredAt DATE (Non Null) (Date d'embauche)
        - ContractEndAt DATE (Null) (Date de fin de contrat)
        - IsActive BIT (Non Null, défaut 1) (Pour garder les anciens employés)
        - CreatedAt, UpdatedAt
        **Check** : CK_Employees_Contract, ContractEndAt est vide ou postérieure ou égale à HiredAt.
        **Info** : Le login est l'email de l'utilisateur. Les rôles passent par Roles et EmployeeRoles.

    Persons.Roles - Liste des rôles
        - Id (PK Identity)
        - Name NVARCHAR(50) (Non Null, UQ)
        - NormalizedName NVARCHAR(50) (Non Null, UQ) (Nom en majuscules)
        - CreatedAt, UpdatedAt
        **Données de départ** : Admin, Manager, Seller, Mechanic

    Persons.EmployeeRoles - Rôles attribués à chaque employé
        - EmployeeId (FK Employees, Non Null)
        - RoleId (FK Roles, Non Null)
        - CreatedAt (pas de UpdatedAt : une ligne est ajoutée ou supprimée, jamais modifiée)
        - Clé primaire composite (EmployeeId, RoleId)
        **Index** : IX_EmployeeRoles_RoleId

    Persons.RefreshTokens - Refresh tokens des employés (rotation des tokens)
        - Id (PK Identity)
        - EmployeeId (FK Employees ON DELETE CASCADE, Non Null)
        - TokenHash NVARCHAR(255) (Non Null, UQ) (Seul le hash du token est stocké)
        - ExpiresAt DATETIME2 (Non Null) (Date d'expiration)
        - RevokedAt DATETIME2 (Null) (Date de révocation)
        - ReplacedByTokenHash NVARCHAR(255) (Null) (Hash du token qui l'a remplacé lors de la rotation)
        - CreatedAt (pas de UpdatedAt)
        **Index** : IX_RefreshTokens_EmployeeId


### Tables du Schéma Stock

    Stock.VatRates - Taux de TVA
        - Id (PK Identity)
        - Label NVARCHAR(50) (Non Null, UQ) (Standard, Reduced, ...)
        - Rate DECIMAL(5,2) (Non Null) (21.00, 6.00, ...)
        - CreatedAt, UpdatedAt
        **Check** : CK_VatRates_Rate, taux compris entre 0 et 100.
        **Données de départ** : Standard (21 %), Reduced (6 %)

    Stock.Brands - Liste des marques d'articles et de vélos
        - Id (PK Identity)
        - Name NVARCHAR(50) (Non Null, UQ)
        - CreatedAt, UpdatedAt

    Stock.Categories - Catégories d'articles et de vélos, en arborescence
        - Id (PK Identity)
        - Name NVARCHAR(50) (Non Null)
        - Description NVARCHAR(255) (Null)
        - ParentCategoryId (FK Categories, Null) (Catégorie parente)
        - Domain NVARCHAR(50) (Non Null) ('Article' ou 'Bike')
        - CreatedAt, UpdatedAt
        **UQ** : UQ_Categories_Domain_ParentCategoryId_Name, un nom est unique sous un même parent et dans un même domaine.
        **Check** : CK_Categories_Domain (valeurs permises), CK_Categories_NotOwnParent (une catégorie n'est pas son propre parent).
        **Info** : Une sous-catégorie doit avoir le même Domain que son parent. Règle vérifiée par l'API, pas par le SQL.

    Stock.Locations - Emplacements physiques des vélos
        - Id (PK Identity)
        - Name NVARCHAR(50) (Non Null, UQ)
        - CreatedAt, UpdatedAt
        **Données de départ** : Showroom, Stock

    Stock.Articles - Liste des accessoires dans le stock du magasin
        - Id (PK Identity)
        - Name NVARCHAR(100) (Non Null)
        - BrandId (FK Brands, Non Null)
        - Description NVARCHAR(255) (Null)
        - CategoryId (FK Categories, Non Null)
        - PurchasePriceExclVat DECIMAL(10,2) (Non Null) (Prix d'achat HTVA)
        - SalePriceInclVat DECIMAL(10,2) (Non Null) (Prix de vente TVAC)
        - VatRateId (FK VatRates, Non Null) (Diffère selon le type d'article : nourriture 6 %, vêtements ou autres 21 %)
        - AvailableQuantity INT (Non Null, défaut 0) (Quantité disponible)
        - MinQuantity INT (Non Null, défaut 0) (Seuil de réapprovisionnement)
        - MaxQuantity INT (Null)
        - EAN NVARCHAR(13) (Null, index unique filtré UX_Articles_EAN)
        - IsActive BIT (Non Null, défaut 1) (Pour archiver un article)
        - CreatedAt, UpdatedAt
        **Check** : CK_Articles_Prices (prix >= 0), CK_Articles_EAN (chiffres uniquement), CK_Articles_Quantities (quantités >= 0 et MaxQuantity >= MinQuantity).
        **Index** : IX_Articles_BrandId, IX_Articles_CategoryId

    Stock.BikeModels - Liste des modèles de vélos (fiche catalogue)
        - Id (PK Identity)
        - Name NVARCHAR(100) (Non Null)
        - BrandId (FK Brands, Non Null)
        - Model NVARCHAR(100) (Non Null)
        - Description NVARCHAR(255) (Null)
        - CategoryId (FK Categories, Non Null)
        - PurchasePriceExclVat DECIMAL(10,2) (Non Null) (Prix d'achat HTVA)
        - SalePriceInclVat DECIMAL(10,2) (Non Null) (Prix de vente TVAC)
        - VatRateId (FK VatRates, Non Null)
        - EAN NVARCHAR(13) (Null, index unique filtré UX_BikeModels_EAN)
        - IsActive BIT (Non Null, défaut 1)
        - CreatedAt, UpdatedAt
        **Check** : CK_BikeModels_Prices (prix >= 0), CK_BikeModels_EAN (chiffres uniquement).
        **Index** : IX_BikeModels_BrandId, IX_BikeModels_CategoryId

    Stock.BikeUnits - Liste des vélos physiques dans le stock du magasin
        - Id (PK Identity)
        - BikeModelId (FK BikeModels, Non Null)
        - SerialNumber NVARCHAR(100) (Non Null, UQ) (Numéro de série)
        - LocationId (FK Locations, Non Null)
        - Status NVARCHAR(50) (Non Null, défaut 'InStock') ('InStock', 'Reserved', 'Sold')
        - CreatedAt, UpdatedAt
        **Check** : CK_BikeUnits_Status (valeurs permises).
        **Index** : IX_BikeUnits_BikeModelId

    Stock.Images - Images d'un article ou d'un modèle de vélo
        - Id (PK Identity)
        - ArticleId (FK Articles, Null)
        - BikeModelId (FK BikeModels, Null)
        - Url NVARCHAR(255) (Non Null)
        - ImageName NVARCHAR(100) (Non Null) (Texte affiché si l'image ne s'affiche pas)
        - CreatedAt, UpdatedAt
        **Check** : CK_Images_SingleOwner, exactement un des deux champs (ArticleId ou BikeModelId) est renseigné.
        **Index** : IX_Images_ArticleId, IX_Images_BikeModelId

### Tables du Schéma Gestion commerciale (`Shop`)

Cette section décrit le modèle **visé**, pas encore le script `init_Shop.sql` : celui-ci est désactivé et incomplet (valeurs des `Status` sans contrainte `CHECK`, factures reliées à rien, noms anglais du SQL à reporter ici). Voir la [revue du schéma Shop](../Backend/docs/shop-schema-review.md).

    GestionCommerciale.Commandes - Fiches de commande d'un client (Devis=Commande avec status Devis)
        - Id (PK)
        - Id du client (Non Null)
        - Id de l'employé en charge de la commande (Non Null)
        - Status (Non Null) (Devis, Confirmée, Facturée, Annulée, Expirée)
        - Numéro de devis (UQ, Non Null)
        - Numéro de commande (Null, Index unique filtré)
        - Date de validité du devis (Null)
        - Date de confirmation (Null)
        - Date d'ajout
        - Date de mise à jour
    
    GestionCommerciale.CommandeLignes - Lignes d'une commande
        - Id (PK)
        - Id de la commande (Non Null)
        - Type de ligne (Non Null) (Article, vélo, main-d'œuvre ?)
        - Id de l'article (Null)
        - Id du vélo (Null)
        - Id de l'exemplaire physique du vélo (Null) (renseigné à la confirmation, quand le vélo est réservé)
        - Libellé (Null) (obligatoire pour la main-d'œuvre)
        - Quantité (Non null, CHECK > 0)
        - Prix unitaire (HTVA) (Non Null)
        - Id du taux de TVA (Non Null)
        - Status de l'article (Non Null) (En stock, en commande, inconnu, ...)
        **Check** selon le type de ligne : Article exige l'id de l'article, Vélo exige l'id du vélo et Main-d'œuvre exige le libellé sans id d'article ni de vélo.

    GestionCommerciale.BonLivraison - Bons de livraison d'un client
        - Id (PK)
        - Id de la commande (UQ, Non Null)
        - Status (Non Null) (Prêt, Facturé, Annulé)
        - Date de notification au client (Null)
        - Date d'ajout
        - Date de mise à jour

    GestionCommerciale.Ventes
        - Id (PK)
        - Id du client (Null) (normalement nullable mais devient obligatoire lors de la vente d'un vélo, une facture et une garantie ont besoin d'un client identifié.)
        - Id de l'employé en charge de la vente (Non Null)
        - Id du bon de livraison (Null, Index unique filtré)
        - Status (Non Null) (En cours, Payée, Annulée)
        - Total HTVA (Non Null)
        - Total TVA (Non Null)
        - Total TVAC (Non Null)
        - Date de la vente (Non Null)
        - Date d'ajout
        - Date de mise à jour

    **Info** : 
        - Une vente qui contient une ligne avec l'id d'un exemplaire de vélo (voir ci-dessous) ne peut pas passer au statut 'Payée' tant qu'aucune facture n'y est rattachée.
        - Une vente qui contient un vélo doit avoir un id client
        - Le statut de la ligne VeloExemplaire (physique) passe à 'Vendu' uniquement à l'émission de la facture et pas à la création de la vente.
    
    GestionCommerciale.VenteLignes - Lignes d'une vente
        - Id (PK)
        - Id de la vente (Non Null)
        - Libellé (Non Null)
        - Quantité (Non Null, CHECK > 0)
        - Prix unitaire HTVA (Non Null)
        - Id du taux de TVA ou copie du taux ? (Non Null)
        - Id de l'article (Null)
        - Id d'un vélo (physique) (Null) (Un vélo ne peut pas être vendu hors facture)

    GestionCommerciale.Factures - Factures d'un client
        - Id (PK)
        - Numéro de facture (UQ, Non Null)
        - Status (Non Null) (Émise, payée, annulée)
        - Date d'émission (Non Null)
        - Date d'ajout
        - Date de mise à jour
        - INFO : Retirer le droit DELETE

    GestionCommerciale.Paiements - Paiements d'un client
        - Id (PK)
        - Id de la vente (Null)
        - Id d'une commande (Null) (Pour acomptes)
        - Montant (Non Null, CHECK > 0)
        - Mode de paiement (Non Null) (Espèces, Carte, Virement, Autre)
        - Date de paiement (Non Null)
    **Contrainte** : L'un des deux champs (VenteId/CommandeId) doit être renseigné.

    **Info** : Les commandes sont converties en bon de livraison puis en factures. Une facture ne peut pas être supprimée.

    **Info** : Le total d'une ligne et d'une commande ne sont pas stockés mais calculés (quantité * prix)

    **Info** : Le montant déjà payé et le reste à payer sont également calculés sur base de la somme des paiements

    GestionCommerciale.AuditLogs - Journal des actions importantes
        - Id (PK)
        - Id de l'employé (Null) Auteur de l'action
        - Action effectuée (Non Null) (Confirmation d'une commande, Émission d'une facture, Annulation d'une facture, ...)
        - Entité (Non Null) (L'objet concerné, par exemple la commande 42)
        - Id de l'entité (Null)
        - Détails (Null) JSON ?
        - Adresse IP (Null)
        - Date de l'action (Non Null, défaut SysUTCDatetime())

### Audit Logs
    C'est le journal des actions importantes : qui a fait quoi, sur quel objet, et quand. 
    Si une facture est annulée ou un vélo disparaît de la réserve, on peut retrouver l'auteur et le moment. 
    La consigne demande des « logs d'audit », et c'est aussi un argument concret pour le jury, car le Manager peut contrôler l'activité de son équipe.

### Règles métier

- Un devis confirmé réserve les exemplaires d'un vélo (statut Réservé).
- Un devis expiré ou annulé libère le statut d'un exemplaire de vélo.
- Un bon de livraison se crée uniquement depuis une commande Confirmée, puis le client est prévenu.
- Facturer depuis un bon de livraison crée la **"Vente"**, ses lignes et la facture.
- Le bon passe à **"Facturé"**, la commande à **"Facturée"** et les exemplaires à **"Vendu"**.
- Une vente contenant un vélo exige l'id du bon de livraison et l'id du client, et ne passe à **"Payée"** qu'avec une facture.
- Les acomptes sont déduits du solde au paiement final.
- Totaux de ligne, totaux de commande, montant payé et reste à payer sont calculés, jamais stockés. (Sauf les totaux de Ventes ?)
- Chaque action sensible écrit une entrée dans AuditLogs, dans la même transaction.
- Une sous-catégorie doit avoir le même Domain que son parent.


### Trucs en plus

- Note de crédit (Pour corriger une facture émise)
- Fournisseurs et commandes fournisseurs
- Mouvements de stock détaillés
- Garanties, retours et atelier
- Livraisons partielles