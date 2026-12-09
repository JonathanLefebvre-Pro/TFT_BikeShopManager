# 🚲 BikeShopManager - Backend - ToDo

<!-- nav:start -->
| 📍 **To-do** | ⚖️ [Décisions](docs/decisions.md) | 🧪 [Tests Scalar](docs/tests/scalar-checklist.md) | 🛒 [Revue Shop](docs/shop-schema-review.md) | 📜 [Changelog](docs/changelog.md) |
|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 9 · 🟢 9 · ⚪ 4</sub> | <sub>5 en attente</sub> | <sub>3 / 50 cas vérifiés</sub> | <sub>13 points ouverts</sub> | <sub>48 faits</sub> |

<sub>Compteurs calculés le 2026-12-09 par `.claude/skills/todo/scripts/progress.sh`</sub>
<!-- nav:end -->

> **Objectif de la phase actuelle : stabiliser le backend avant la gestion du stock dans le frontend.**
> Le schéma `Shop` (commandes, ventes, paiements) viendra plus tard.

> [!NOTE]
> **Règles du fichier :** une ligne par tâche, rangée par priorité. Les détails vont dans [📎 Détails](#details) en bas. Une tâche terminée est **retirée** d'ici et ajoutée, datée, au [changelog](docs/changelog.md).

---

## 1. 🔴 Maintenant

- [ ] `1.1` **Remettre `[Authorize]` sur les routes du stock** — rôles [décidés](docs/decisions.md#prises) · [détail](#d-authorize)
- [ ] `1.2` **Scalar : suppression dans le stock** — les 6 requêtes `GetReferencesAsync` n'ont jamais tourné sur SQL Server · [checklist](docs/tests/scalar-checklist.md#delete)
- [ ] `1.3` **Scalar : catégories** — propre parent, doublons, domaine, cycles, éléments rattachés · [checklist](docs/tests/scalar-checklist.md#categories)
- [ ] `1.4` **Scalar : authentification** · [checklist](docs/tests/scalar-checklist.md#auth)

## 2. 🟠 Ensuite

- [ ] `2.1` **Email unique client / employé** — `UX_Users_Email` violé → `500` avec le message SQL au lieu de `409` · [détail](#d-email)
- [ ] `2.2` **Supprimer les espaces en début et fin de texte** (Name, Email…) dans les mappers — *avant que le front ne crée des données*
- [ ] `2.3` **Routes supplémentaires selon les écrans du front** — ⏸️ [à définir ensemble](docs/decisions.md#en-attente) · [détail](#d-routes)
- [ ] `2.4` **Filtre actif / inactif** des articles et des modèles — `GetAsync` renvoie aussi les éléments désactivés
- [ ] `2.5` **Déconnexion incomplète** (`LogoutUserCommandHandler`, deux `#warning`) · [détail](#d-logout)
- [ ] `2.6` **Tests unitaires des validateurs Persons : compléter la couverture** · [détail](#d-tests-persons)
- [ ] `2.7` **Ordre d'exécution des scripts SQL** — Shop doit passer après Stock et Persons : `Database/init/init.sql` les enchaîne déjà dans cet ordre, à vérifier en activant Shop · [détail](docs/shop-schema-review.md#sql-order)
- [ ] `2.8` **Scalar : article / modèle, image, recherche par nom** · [checklist](docs/tests/scalar-checklist.md#article)
- [ ] `2.9` **Scalar : client / employé** (3 cas sur 8 déjà vérifiés) · [checklist](docs/tests/scalar-checklist.md#persons)

## 3. 🟢 Plus tard

- [ ] `3.1` **Longueur minimale des noms** — `Article.Name` a `MinimumLength(2)`, pas `BikeModel.Name`, `BikeModel.Model` ni `Category.Name`
- [ ] `3.2` **Validateur commun client / employé** — regrouper les règles de `Users` (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate) avec `Include(...)`
- [ ] `3.3` **Rôles** — `RoleAddDto` / `RoleUpdateDto` vides et inutilisés : les supprimer, ou les implémenter avec une future route de rôle
- [ ] `3.4` **Retirer le `#warning`** de `ValidatorExtensions.MustBeValidPassword` — la [décision](docs/decisions.md#prises) est prise
- [ ] `3.5` **Listes paginées clients / employés : `User` manquant et N+1** · [détail](#d-n-plus-1)
- [ ] `3.6` **Pagination et recherche partielle dans les listes du stock** · [détail](#d-pagination)
- [ ] `3.7` **Scalar : taux de TVA / exemplaire** · [checklist](docs/tests/scalar-checklist.md#vat)
- [ ] `3.8` **Revue du schéma Shop** — 11 points (+ 2 idées) à reprendre avant d'écrire le code du Shop · [revue](docs/shop-schema-review.md)
- [ ] `3.9` **Index manquants sur des clés étrangères du stock** — `Stock.Articles(VatRateId)`, `Stock.BikeModels(VatRateId)`, `Stock.BikeUnits(LocationId)` (sans effet sur une base existante : script idempotent, voir `Database/readme.md`)

## 4. ⚪ Idées (seulement si besoin)

- [ ] `4.1` **Validateur de catégorie : performances** — charge des tables entières puis filtre en mémoire · [détail](#d-category-perf)
- [ ] `4.2` **Aligner le SQL sur `SalePriceInclVat > 0`** · [détail](#d-sale-price)
- [ ] `4.3` **`AuthUserUpdatePasswordDto`** — refuser un `NewPassword` identique à `OldPassword`
- [ ] `4.4` **Extensions de la gestion commerciale** — notes de crédit (corriger une facture émise), fournisseurs et commandes fournisseurs, mouvements de stock détaillés, garanties / retours / atelier, livraisons partielles

---

<a id="details"></a>

## 5. 📎 Détails

<a id="d-authorize"></a>

### 1.1 Remettre `[Authorize]` sur le stock

`[Authorize]` est en commentaire dans `StockControllerBase` et `StockActivableControllerBase`, et absent des `AddAsync` / `UpdateAsync` des 8 contrôleurs du stock : n'importe qui peut ajouter, modifier, supprimer, activer ou désactiver du stock sans jeton.
- Remettre les attributs selon la [décision](docs/decisions.md#prises) du 2026-12-08 :
  - lecture (`GetAsync`, `GetByIdAsync`, `GetByNameAsync`) : `Admin, Manager, Seller, Mechanic` ;
  - ajout et modification (`AddAsync`, `UpdateAsync`) : `Admin, Manager, Seller` ;
  - suppression (`DeleteAsync`) : `Admin` seul ;
  - activation / désactivation (`EnableAsync`, `DisableAsync`) : ⏸️ rôles à préciser.
- Puis refaire la [checklist Scalar](docs/tests/scalar-checklist.md) en étant connecté, et vérifier `401` (sans jeton) et `403` (mauvais rôle).

<a id="d-email"></a>

### 2.1 Email unique client / employé

`UX_Users_Email` sur `Persons.Users` n'est pas vérifié avant le SQL :
- ajout : un email déjà utilisé par **une autre** personne (identité différente) → l'insertion échoue en SQL ;
- modification : aucune vérification → mettre l'email d'une autre personne échoue en SQL ;
- les deux finissent en `500` avec le message SQL brut → vérifier d'abord avec `GetUserByMail` et renvoyer une erreur `AlreadyExists` claire.

<a id="d-routes"></a>

### 2.3 Routes supplémentaires selon les écrans du front

Listes filtrées par parent : aujourd'hui, il faut tout charger puis filtrer.
- images d'un article ou d'un modèle (ex : `GET api/Stock/Image/ByArticle/{id}`, `ByBikeModel/{id}`) ;
- exemplaires d'un modèle de vélo (ex : `GET api/Stock/BikeUnit/ByBikeModel/{id}`).

<a id="d-logout"></a>

### 2.5 Déconnexion incomplète

Seul le refresh token envoyé est révoqué :
- le `SecurityStamp` est généré mais jamais enregistré (variable inutilisée) : l'enregistrer avec `UpdateEmployeeSecurityStamp`, comme `DisableEmployeeCommandHandler` ;
- révoquer aussi tous les refresh tokens actifs de l'employé (`RevokeAllActiveTokensAsync`, en commentaire) — ⏸️ [à décider](docs/decisions.md#en-attente) : tous les appareils, ou seulement l'appareil courant ?
- retirer ensuite les deux `#warning`.

<a id="d-tests-persons"></a>

### 2.6 Tests des validateurs Persons (Customer / Employee / Login / UpdatePassword)

- Aujourd'hui, seules les règles modifiées pendant la revue sont testées : email, téléphone, contrat, mot de passe.
- Manquent : expressions régulières de FirstName / LastName / City / ZipCode / Country / VatNumber, BirthDate, longueurs.

<a id="d-n-plus-1"></a>

### 3.5 Listes paginées des clients et des employés : `User` manquant

`GetCustomersQueryHandler`, `GetEmployeesQueryHandler` (`//TODO`) — pour chaque ligne, une requête `GetUserById` (et `GetEmployeeRole` pour les employés) :
- un client / employé sans `User` est renvoyé avec `User = null` (l'échec de toute la requête est en commentaire) ; un employé sans rôle fait échouer **toute** la liste (`EmployeeRoleError.NotFound` → `404`) ;
- recommandé : une seule requête avec `JOIN` sur `Persons.Users` (et `EmployeeRoles`) dans le repository → plus de requête par ligne (N+1), et une ligne sans `User` ne peut plus apparaître (`UserId` est `NOT NULL` avec une clé étrangère : `FK_Customers_Users`, `FK_Employees_Users`) ;
- retirer ensuite les `//TODO`.

<a id="d-pagination"></a>

### 3.6 Pagination et recherche dans les listes du stock

Elles existent pour les clients et les employés (`PageResponse`), pas pour le stock. Pas gênant tant qu'il y a quelques centaines d'articles.
- Recherche partielle : `LIKE '%name%'` au lieu de la correspondance exacte de `GetByNameAsync/{name}`.

<a id="d-category-perf"></a>

### 4.1 Validateur de catégorie : performances

`StockCategoryEntityValidator` charge des tables entières puis filtre en mémoire :
- **éléments rattachés** (`HasAttachedItemsAsync` charge tous les articles et tous les modèles) → réutiliser `StockCategoryRepository.GetReferencesAsync`, qui compte déjà en SQL les `Articles` et `BikeModels` de la catégorie (ajouté pour la suppression) : aucun nouveau repository nécessaire, `IStockRepository<Category>` est déjà injecté (les repositories Article et BikeModel ne seraient alors plus utiles dans ce validateur) ;
- **domaine des sous-catégories** (`GetAsync()` + LINQ) → requête dédiée `EXISTS ... WHERE ParentCategoryId = @Id AND Domain <> @Domain`, via un nouveau `IStockCategoryRepository : IStockRepository<Category>` (à enregistrer dans la DI et à injecter dans le validateur).

<a id="d-sale-price"></a>

### 4.2 Article / modèle : `SalePriceInclVat = 0`

Refusé par les validateurs, autorisé par le SQL (`>= 0`).
- Règle métier voulue : éviter de vendre gratuitement par erreur (un article offert = une remise sur la vente).
- Si besoin, aligner le SQL sur la règle : `SalePriceInclVat > 0` dans `CK_Articles_Prices` et `CK_BikeModels_Prices`.
