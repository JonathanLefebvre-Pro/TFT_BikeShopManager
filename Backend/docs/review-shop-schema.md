# 🛒 Revue du schéma Shop (`init_Shop.sql`)

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📜 [Changelog](todo-changelog.md) | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-scalar-checklist.md) | 📍 [**Reviews**](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 8 · 🟢 10 · ⚪ 4</sub> | <sub>8 tâches détaillées</sub> | <sub>51 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

> [!NOTE]
> Le schéma `Shop` (devis / commandes, bons de livraison, ventes, factures, paiements, journal d'audit) **n'est pas terminé** et aucun code ne l'utilise encore. Les points ci-dessous ont été relevés le 2026-12-08 en générant les [diagrammes de la base](../../Database/Diagrams/README.md) : à reprendre **avant** d'écrire les entités, repositories et handlers du Shop.
>
> Après chaque correction du script : relancer `dotnet run Database/Diagrams/GenerateDiagrams.cs` et retirer de `Config.ImplicitRefs` les colonnes qui ont maintenant leur clé étrangère.
>
> Un point réglé est retiré d'ici et ajouté au [changelog](todo-changelog.md).

## 1. ⬜ À faire

<a id="sql-order"></a>

- [ ] `1.1` 🟠 **Ordre d'exécution des scripts SQL** *(aussi dans le [todo](../todo.md) : concerne déjà la création d'une base neuve)* — `init_Shop.sql` fait référence à `Stock.Articles`, `Stock.BikeModels` et `Stock.BikeUnits` : il doit être lancé **après** `init_Stock.sql` (et `init_Persons.sql`).
  - `Database/init/init.sql` les enchaîne déjà dans cet ordre (`:r init_Persons.sql`, `:r init_Stock.sql`, puis `:r init_Shop.sql`, encore commenté) : à vérifier au moment d'activer Shop, puis clore ce point.
  - Penser à mettre à jour les noms de fichiers dans `Database/Diagrams/GenerateDiagrams.cs` en cas de renommage.
  - Tester le script pour de vrai sur une base neuve (supprimer le volume `bikeshopmanager-db-data`, puis `docker compose up`) : les corrections du 2026-12-09 n'ont été vérifiées que par relecture et par le générateur de diagrammes.
- [ ] `1.2` 🟠 **Clé étrangère de `AuditLogs.EmployeeId`** — référence `Persons.Employees(Id)` sans contrainte `FOREIGN KEY` (affichée en rouge `FK?` dans les diagrammes). À décider : un journal d'audit se passe parfois volontairement de FK pour survivre à la suppression d'un employé. Les autres clés étrangères manquantes ont été ajoutées le 2026-12-09.

- [ ] `1.3` 🟠 **Suppression dans le stock : références du schéma `Shop`** — à faire quand le schéma `Shop` sera branché : ajouter aux `GetReferencesAsync` les articles, modèles et exemplaires utilisés par `Shop.OrderLines` (`ArticleId`, `BikeModelId`, `BikeUnitId`), et par `Shop.SaleLines` (`ArticleId`, `BikeUnitId`, clés étrangères ajoutées le 2026-12-09). `StockBikeUnitRepository` devra alors redéfinir `GetReferencesAsync` (aujourd'hui : version de base, dictionnaire vide).
- [ ] `1.4` 🟠 **Factures reliées à rien** — `Shop.Invoices` n'a ni `SaleId` ni `OrderId` : impossible de savoir ce qui est facturé ni pour quel client.
  - À décider : une facture par vente (`SaleId` + `UNIQUE`) ? par commande ? avoirs (factures négatives) ?
- [ ] `1.5` 🟠 **Valeurs autorisées des colonnes texte** — aucune contrainte `CHECK` (le script contient d'ailleurs `--Check on Status` dans `Sales`) :
  - `Status` de `Orders`, `OrderLines`, `DeliveryNotes`, `Sales`, `Invoices` ;
  - `OrderLines.Type`, `Payments.PaymentMethod`.
  - Définir d'abord les valeurs (enums dans Domain, comme `Domain` des catégories), puis ajouter les `CK_…` correspondants, comme `CK_BikeUnits_Status`.
- [ ] `1.6` 🟠 **Cohérence des lignes de commande** — à exprimer en `CHECK` une fois les valeurs de `Type` décidées (point 1.5), sur le modèle de `CK_Images_SingleOwner` : quelles références selon `Type` (article → `ArticleId`, vélo → `BikeModelId` et/ou `BikeUnitId`, main-d'œuvre / divers → `Label` seul).
  - Déjà en place : `CK_SaleLines_SingleProduct` (au plus un de `ArticleId` / `BikeUnitId`) et `CK_Payments_Reference` (au moins un de `SaleId` / `OrderId`). Reste à décider si un paiement peut porter les deux (acompte sur commande, puis rattaché à la vente).
- [ ] `1.7` 🟢 **Index sur les clés étrangères** — aucun index dans le schéma Shop, alors que Persons et Stock en ont (`IX_Articles_BrandId`…). À ajouter : `Orders(CustomerId)`, `Orders(EmployeeId)`, `OrderLines(OrderId)`, `Sales(CustomerId)`, `Sales(EmployeeId)`, `SaleLines(SaleId)`, `Payments(SaleId)`, `Payments(OrderId)`, `AuditLogs(EntityName, EntityId)`.
- [ ] `1.8` 🟢 **TVA des lignes : deux approches différentes** — `OrderLines` garde une référence (`VatRateId`), `SaleLines` une copie du taux (`VatRate DECIMAL(5,2)`).
  - Recommandé : copier le taux (et le libellé) dans les deux tables, pour qu'un changement de `Stock.VatRates` ne modifie pas les anciens documents.
  - Attention aussi à l'arrondi : le stock enregistre `SalePriceInclVat`, les lignes `UnitPriceExclVat`.
- [ ] `1.9` 🟢 **Unicité de `Sales.DeliveryNoteId`** — sans `UNIQUE`, un même bon de livraison peut être rattaché à plusieurs ventes : voulu ? Si non, index unique filtré (`WHERE DeliveryNoteId IS NOT NULL`), comme `UX_Orders_CommandNumber`.
- [ ] `1.10` 🟢 **Longueurs des colonnes** :
  - `Label NVARCHAR(50)` dans `OrderLines` / `SaleLines`, alors que `Stock.Articles.Name` et `Stock.BikeModels.Name` acceptent 100 caractères ;
  - `Label` facultatif dans `OrderLines`, obligatoire dans `SaleLines` ;
  - `Invoices.Status` et `Payments.PaymentMethod` en `NVARCHAR(20)`, alors que la convention est `NVARCHAR(50)` (voir `Database/readme.md`) ; `InvoiceNumber` 20, `QuoteNumber` 50.
- [ ] `1.11` 🟢 **Documentation du schéma Shop** — réécrire la section Shop de [`Database/readme.md`](../../Database/readme.md) avec les noms SQL (anglais), les types et les contraintes, comme Persons et Stock, une fois les points 1.4 à 1.6 tranchés.

## 2. 💡 Optionnel

- [ ] `2.1` ⚪ **Totaux des ventes** — `CHECK (TotalInclVat = TotalExclVat + TotalVat)` sur `Sales`, ou totaux calculés à partir des lignes plutôt qu'enregistrés.
- [ ] `2.2` ⚪ **`AuditLogs` dans son propre schéma** (ex : `Audit`) — le journal concerne aussi le stock et les personnes, pas seulement la gestion commerciale.
