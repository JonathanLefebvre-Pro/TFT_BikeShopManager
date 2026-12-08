# 🛒 Revue du schéma Shop (`Db_Schema_Shop.sql`)

<!-- nav:start -->
| 📋 [To-do](../todo.md) | ⚖️ [Décisions](decisions.md) | 🧪 [Tests Scalar](tests/scalar-checklist.md) | 📍 **Revue Shop** | 📜 [Changelog](changelog.md) |
|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 9 · 🟢 8 · ⚪ 3</sub> | <sub>5 en attente</sub> | <sub>3 / 50 cas vérifiés</sub> | <sub>13 points ouverts</sub> | <sub>43 faits</sub> |

<sub>Compteurs calculés le 2026-12-08 par `.claude/skills/todo/scripts/progress.sh`</sub>
<!-- nav:end -->

> [!NOTE]
> Le schéma `Shop` (devis / commandes, bons de livraison, ventes, factures, paiements, journal d'audit) **n'est pas terminé** et aucun code ne l'utilise encore. Les points ci-dessous ont été relevés le 2026-12-08 en générant les [diagrammes de la base](database/README.md) : à reprendre **avant** d'écrire les entités, repositories et handlers du Shop.
>
> Après chaque correction du script : relancer `dotnet run docs/database/GenerateDiagrams.cs` et retirer de `Config.ImplicitRefs` les colonnes qui ont maintenant leur clé étrangère.
>
> Un point réglé est retiré d'ici et ajouté au [changelog](changelog.md).

## 1. ⬜ À faire

<a id="sql-order"></a>

- [ ] `1.1` 🟠 **Ordre d'exécution des scripts SQL** *(aussi dans le [todo](../todo.md) : concerne déjà la création d'une base neuve)* — `Db_Schema_Shop.sql` fait référence à `Stock.Articles`, `Stock.BikeModels` et `Stock.BikeUnits` : il doit être lancé **après** `Db_Schema_Stock.sql` (et `Db_Schema_Persons.sql`), alors que l'ordre alphabétique des fichiers met Shop avant Stock.
  - Préfixer les fichiers (`01_Db_Schema_Persons.sql`, `02_Db_Schema_Stock.sql`, `03_Db_Schema_Shop.sql`) ou documenter l'ordre dans le `readme.md`.
  - Penser à mettre à jour les noms de fichiers dans `docs/database/GenerateDiagrams.cs` en cas de renommage.
- [ ] `1.2` 🟠 **Clés étrangères manquantes** — ces colonnes font référence à une autre table, mais aucune contrainte `FOREIGN KEY` ne les protège (affichées en rouge `FK?` dans les diagrammes) :

    | Colonne | Référence attendue |
    |---|---|
    | `OrderLines.VatRateId` | `Stock.VatRates(Id)` |
    | `SaleLines.SaleId` | `Shop.Sales(Id)` |
    | `SaleLines.ArticleId` | `Stock.Articles(Id)` |
    | `SaleLines.BikeUnitId` | `Stock.BikeUnits(Id)` |
    | `Payments.SaleId` | `Shop.Sales(Id)` |
    | `Payments.OrderId` | `Shop.Orders(Id)` |
    | `AuditLogs.EmployeeId` | `Persons.Employees(Id)` *(à décider : un journal d'audit se passe parfois volontairement de FK pour survivre à la suppression d'un employé)* |

- [ ] `1.3` 🟠 **Suppression dans le stock : références du schéma `Shop`** — à faire quand le schéma `Shop` sera branché : ajouter aux `GetReferencesAsync` les articles, modèles et exemplaires utilisés par `Shop.OrderLines` (`ArticleId`, `BikeModelId`, `BikeUnitId`), et par `Shop.SaleLines` une fois ses clés étrangères ajoutées (point précédent). `StockBikeUnitRepository` devra alors redéfinir `GetReferencesAsync` (aujourd'hui : version de base, dictionnaire vide).
- [ ] `1.4` 🟠 **Factures reliées à rien** — `Shop.Invoices` n'a ni `SaleId` ni `OrderId` : impossible de savoir ce qui est facturé ni pour quel client.
  - À décider : une facture par vente (`SaleId` + `UNIQUE`) ? par commande ? avoirs (factures négatives) ?
- [ ] `1.5` 🟠 **Valeurs autorisées des colonnes texte** — aucune contrainte `CHECK` (le script contient d'ailleurs `--Check on Status` dans `Sales`) :
  - `Status` de `Orders`, `OrderLines`, `DeliveryNotes`, `Sales`, `Invoices` ;
  - `OrderLines.Type`, `Payments.PaymentMethod`.
  - Définir d'abord les valeurs (enums dans Domain, comme `Domain` des catégories), puis ajouter les `CK_…` correspondants, comme `CK_BikeUnits_Status`.
- [ ] `1.6` 🟠 **Cohérence des lignes et des paiements** — à exprimer en `CHECK` une fois les règles décidées (sur le modèle de `CK_Images_SingleOwner`) :
  - `OrderLines` : quelles références selon `Type` (article → `ArticleId`, vélo → `BikeModelId` et/ou `BikeUnitId`, main-d'œuvre / divers → `Label` seul) ;
  - `SaleLines` : au plus un de `ArticleId` / `BikeUnitId` ;
  - `Payments` : `SaleId` et/ou `OrderId` (acompte sur commande puis solde sur la vente ?) — aujourd'hui un paiement peut n'être rattaché à rien.
- [ ] `1.7` 🟢 **Index sur les clés étrangères** — aucun index dans le schéma Shop, alors que Persons et Stock en ont (`IX_Articles_BrandId`…). À ajouter : `Orders(CustomerId)`, `Orders(EmployeeId)`, `OrderLines(OrderId)`, `Sales(CustomerId)`, `Sales(EmployeeId)`, `SaleLines(SaleId)`, `Payments(SaleId)`, `Payments(OrderId)`, `AuditLogs(EntityName, EntityId)`.
- [ ] `1.8` 🟢 **TVA des lignes : deux approches différentes** — `OrderLines` garde une référence (`VatRateId`), `SaleLines` une copie du taux (`VatRate DECIMAL(5,2)`).
  - Recommandé : copier le taux (et le libellé) dans les deux tables, pour qu'un changement de `Stock.VatRates` ne modifie pas les anciens documents.
  - Attention aussi à l'arrondi : le stock enregistre `SalePriceInclVat`, les lignes `UnitPriceExclVat`.
- [ ] `1.9` 🟢 **Unicité** :
  - `Orders.CommandNumber` : pas unique → index unique filtré (`WHERE CommandNumber IS NOT NULL`), comme `UX_Users_Email` ;
  - `Sales.DeliveryNoteId` : sans `UNIQUE`, un même bon de livraison peut être rattaché à plusieurs ventes : voulu ?
- [ ] `1.10` 🟢 **Longueurs des colonnes** :
  - `Label NVARCHAR(50)` dans `OrderLines` / `SaleLines`, alors que `Stock.Articles.Name` et `Stock.BikeModels.Name` acceptent 100 caractères ;
  - `Label` facultatif dans `OrderLines`, obligatoire dans `SaleLines` ;
  - `Invoices.Status` en `NVARCHAR(20)`, les autres `Status` en `NVARCHAR(50)` ; `InvoiceNumber` 20, `QuoteNumber` 50.
- [ ] `1.11` 🟢 **Nommage et coquilles du script** :
  - contraintes sans nom (noms générés par SQL Server, messages d'erreur illisibles) : `CHECK(Quantity > 0)` de `SaleLines`, `CHECK(Amount > 0)` de `Payments`, `UNIQUE` de `Invoices.InvoiceNumber` → `CK_SaleLines_Quantity`, `CK_Payments_Amount`, `UQ_Invoices_InvoiceNumber` ;
  - `CH_OrderLines_Quantity` → `CK_OrderLines_Quantity` (préfixe utilisé partout ailleurs) ;
  - `DECIMAl(12,2)` → `DECIMAL(12,2)` ; virgules en trop après `PRIMARY KEY (Id),` (`SaleLines`, `Invoices`, `Payments`, `AuditLogs`) ;
  - commentaire `--Delete StoShopck schema` → `Shop` ;
  - bloc `DROP` en commentaire dans le mauvais ordre (`Orders` avant `OrderLines` → échec sur la clé étrangère) : supprimer les enfants d'abord (`Payments`, `Invoices`, `SaleLines`, `Sales`, `DeliveryNotes`, `OrderLines`, `Orders`, `AuditLogs`).

## 2. 💡 Optionnel

- [ ] `2.1` ⚪ **Totaux des ventes** — `CHECK (TotalInclVat = TotalExclVat + TotalVat)` sur `Sales`, ou totaux calculés à partir des lignes plutôt qu'enregistrés.
- [ ] `2.2` ⚪ **`AuditLogs` dans son propre schéma** (ex : `Audit`) — le journal concerne aussi le stock et les personnes, pas seulement la boutique.
