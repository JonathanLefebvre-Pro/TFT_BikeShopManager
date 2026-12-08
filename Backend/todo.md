# 🚲 BikeShopManager — To-Do du backend

> **Dernière mise à jour :** 2026-12-08 &nbsp;·&nbsp; **Progression :** `█████████░░░░░░░░░░░` **39 / 80 faits (49 %)**

### 🧭 Légende

| Statut | Signification | | Priorité | Signification |
|:---:|---|---|:---:|---|
| ✅ | Fait | | 🔴 | Haute — bug, sécurité ou risque sur les données |
| ⬜ | À faire | | 🟠 | Moyenne — à faire bientôt |
| 🔍 | Code présent, à vérifier | | 🟢 | Basse — nettoyage / cohérence |
| 💡 | Idée optionnelle | | ⚪ | Optionnelle — seulement si besoin |

### 📊 Vue d'ensemble

| Section | Faits | Ouverts | Prochaine étape |
|---|:---:|:---:|---|
| [📦 Fondations du stock](#stock) | 9 | 0 | — |
| [🗂️ Catégories](#categories) | 3 | 2 | 🔍 Vérifier les contrôles des catégories (Scalar) |
| [⚖️ Validateurs vs SQL](#validators-sql) | 8 | 3 | 🟠 Client / employé : email unique |
| [🔎 Recherche par nom](#search) | 1 | 1 | — |
| [🧾 Revue de la validation des DTO](#dto-review) | 6 | 8 | 🔴 Mots de passe des employés existants |
| [🧪 Tests](#tests) | 3 | 9 | 🔴 Tests manuels avec Scalar (dont les suppressions) |
| [🤝 Contrat de l'API pour le frontend](#api-contract) | 3 | 4 | 🟠 Routes supplémentaires *(à définir)* |
| [🧹 Comportement de l'API & qualité du code](#quality) | 4 | 1 | 🟢 `cancellationToken` ignoré (`GetAsync` Article / BikeModel) |
| [🔐 Sécurité](#security) | 2 | 1 | 🔴 `[Authorize]` du stock |
| [🛒 Schéma Shop *(brouillon)*](#shop) | 0 | 12 | 🟠 Ordre d'exécution des scripts SQL |

---

## 🔥 Prochaines étapes

> [!IMPORTANT]
> **Objectif : un backend stable avant d'implémenter la gestion du stock dans le frontend.**
> Les commandes, ventes et paiements (schéma `Shop`) viendront plus tard : les points déjà relevés dans le script sont regroupés dans [🛒 Schéma Shop](#shop).
>
> **Ordre proposé :**
> 1. ✅ ~~Suppression : vérifier les références avant de supprimer → `409`~~ *(code et tests unitaires faits le 2026-12-08)* — ⚠️ **reste la [vérification dans Scalar](#tests)** (groupe « Suppression dans le stock »).
> 2. 🔴 [Remettre `[Authorize]` sur le stock](#security) + [mots de passe à la connexion](#dto-review) *(décision sur les rôles d'abord)*
> 3. 🔴 [Vérification manuelle avec Scalar](#tests)
> 4. 🟠 [Routes supplémentaires selon les écrans du front](#api-contract) *(à définir ensemble)*

> [!NOTE]
> **❓ Décisions en attente**
> - **Rôles du stock** : qui peut lire, qui peut modifier ? *(proposition : lecture pour `Admin, Manager, Seller, Mechanic`, écriture pour `Admin, Manager`)*
> - **Routes supplémentaires** : lesquelles seront utiles aux écrans du front ?
> - **Erreurs des validateurs d'entité** : garder `422`, ou `400` comme les erreurs de format ? *(une ligne dans `ToStatusCode`)*
> - **Suppression d'un article / modèle encore utilisé** : `409` simple (actuel), ou message qui propose de le désactiver (`DisableAsync`) plutôt que de le supprimer ?

---

<a id="stock"></a>

## 📦 Fondations du stock

<details>
<summary>✅ <b>9 / 9 faits</b> — cliquer pour déplier</summary>

- [x] Contrôleurs du stock
- [x] DTO du stock
- [x] Mappers des DTO du stock
- [x] Champs obligatoires des DTO du stock
- [x] Validateurs des DTO du stock
- [x] Mise à jour dans les repositories du stock
- [x] Validation de l'EAN
- [x] Validation de l'URL
- [x] Validation asynchrone des ids des clés étrangères (validateurs d'entité dans AppCore, vérifiés en base)

</details>

---

<a id="categories"></a>

## 🗂️ Catégories

### ⬜ À faire

- [ ] 🔍 🔴 **Vérifier les contrôles des catégories déjà présents dans le code** → faire la [vérification manuelle avec Scalar du groupe Catégories](#tests), puis cocher ce point :
  - propre parent : `StockCategoryEntityValidator` (`CK_Categories_NotOwnParent`), testé unitairement ✔ ;
  - doublon à l'ajout : `StockCategoryRepository.ExistAsync` (Name + Domain + ParentCategoryId, `UQ_Categories_Domain_ParentCategoryId_Name`) ;
  - doublon à la modification : `StockCategoryRepository.ExistAndDifAsync`.

### 💡 Optionnel

- [ ] ⚪ **Validation du domaine, performances** — remplacer la vérification en mémoire des sous-catégories (`GetAsync()` + LINQ dans `StockCategoryEntityValidator`) par une requête SQL dédiée :
  - `EXISTS ... WHERE ParentCategoryId = @Id AND Domain <> @Domain`
  - via un nouveau `IStockCategoryRepository : IStockRepository<Category>` (à enregistrer dans la DI et à injecter dans le validateur) ;
  - idem pour les éléments rattachés (`HasAttachedItemsAsync` charge tous les articles et modèles) : `EXISTS (SELECT 1 FROM Stock.Articles WHERE CategoryId = @Id)`, idem pour `Stock.BikeModels`.

<details>
<summary>✅ <b>Faits</b></summary>

- [x] Recherche d'une catégorie par nom quand deux catégories ont le même nom → `GetByNameAsync/{name}` renvoie maintenant une liste pour toutes les entités du stock.
- [x] **Article / modèle : domaine de la catégorie** — `StockArticleEntityValidator` exige une catégorie du domaine `Article`, `StockBikeModelEntityValidator` une catégorie du domaine `Bike` (sans tenir compte de la casse, après la vérification d'existence, à l'ajout et à la modification) + tests unitaires.
- [x] **Catégorie : éléments rattachés** — `StockCategoryEntityValidator` refuse un changement de domaine tant que des articles ou des modèles (actifs ou non) sont rangés dans la catégorie. Vérifié seulement si le domaine change vraiment (sans tenir compte de la casse) : un renommage reste possible + tests unitaires.

</details>

---

<a id="validators-sql"></a>

## ⚖️ Validateurs vs SQL (`Db_Schema_Stock.sql`, `Db_Schema_Persons.sql`)

> [!TIP]
> **Règle de base :** un validateur peut être **plus strict** que le SQL (`400` propre), jamais **plus permissif** (l'exception SQL arrive jusqu'au client : `500` avec le message SQL brut).

### ⬜ À faire

- [ ] 🟠 **Client / employé : email unique** (`UX_Users_Email` sur `Persons.Users`) — pas vérifié avant le SQL :
  - ajout : un email déjà utilisé par **une autre** personne (identité différente) → l'insertion échoue en SQL ;
  - modification : aucune vérification → mettre l'email d'une autre personne échoue en SQL ;
  - les deux finissent en `500` avec le message SQL brut → vérifier d'abord avec `GetUserByMail` et renvoyer une erreur `AlreadyExists` claire.
- [ ] 🟢 **Suppression dans le stock : références du schéma `Shop`** — à faire quand le schéma `Shop` sera branché : ajouter aux `GetReferencesAsync` les articles, modèles et exemplaires utilisés par `Shop.OrderLines` (`ArticleId`, `BikeModelId`, `BikeUnitId`), et par `Shop.SaleLines` une fois ses clés étrangères ajoutées (voir [🛒 Schéma Shop](#shop)). `StockBikeUnitRepository` devra alors redéfinir `GetReferencesAsync` (aujourd'hui : version de base, dictionnaire vide).

### 💡 Optionnel

- [ ] ⚪ **Article / modèle : `SalePriceInclVat = 0`** — refusé par les validateurs, autorisé par le SQL (`>= 0`).
  - Règle métier voulue : éviter de vendre gratuitement par erreur (un article offert = une remise sur la vente).
  - Si besoin, aligner le SQL sur la règle : `SalePriceInclVat > 0` dans `CK_Articles_Prices` et `CK_BikeModels_Prices`.

<details>
<summary>✅ <b>8 faits</b> — cliquer pour déplier</summary>

- [x] **Suppression dans le stock : vérifier les références avant de supprimer** *(2026-12-08)* — `DeleteStockCommandHandler` vérifie dans l'ordre : existence (`ExistAsync` → `404`, contrôle retiré du contrôleur), références (`GetReferencesAsync` → `StockError<T>.InUse` → `409`), puis `DELETE`. Corps de la `409` : `{ "code": "StockBrandError.InUse", "message": "Brand is used by 3 Articles, 1 BikeModels !", "errors": { "Articles": ["3"], "BikeModels": ["1"] } }`. `"InUse"` ajouté à `ToStatusCode`. `IStockRepository.GetReferencesAsync` : version de base vide (Image, BikeUnit), redéfinie avec un `COUNT` par table (`UNION ALL`) dans Brand (Articles, BikeModels), Category (sous-catégories `Categories`, Articles, BikeModels), VatRate (Articles, BikeModels), Location (BikeUnits), BikeModel (BikeUnits, Images), Article (Images). Le `catch` reste un filet de sécurité (ligne ajoutée entre la vérification et le `DELETE` → `500`). `DeleteAsync` / `ExistAsync` de la base passent maintenant le `cancellationToken`. Tests unitaires : `DeleteStockCommandHandlerTest`, `StockErrorTest`, `ControllerBaseExtensionsTest`. ⚠️ **Requêtes SQL pas encore vérifiées dans Scalar** : voir le groupe [Suppression dans le stock](#tests) des tests manuels.
- [x] **Seeder de l'admin : `UQ_Employees_UserId` violée à chaque démarrage** *(2026-12-08)* — `AddEmployeeCommandHandler` renvoie `EmployeeError.AlreadyExists` (`409`) si le `User` existant est déjà employé, avant toute insertion (protège aussi `api/Employee/AddAsync`), et vérifie le rôle avant d'insérer l'employé. `AdminSeederHostedService` lit le `Result` et logue `Information` (admin créé / déjà présent) ou `Error` (code + message). Tests unitaires `AddEmployeeCommandHandlerTest` + fakes `FakeUserRepository`, `FakeEmployeeRepository`, `FakeRoleRepository`, `FakeEmployeeRoleRepository`. Vérifié au redémarrage (`[INF] The admin employee already exists.`) et dans Scalar (`409`, `200` avec un client existant, `404` pour un rôle inconnu).
- [x] **Image** : respect de `CK_Images_SingleOwner` (exactement un de `ArticleId` / `BikeModelId`) dans les validateurs de DTO Add/Update et dans `StockImageEntityValidator`.
- [x] **Taux de TVA** : `Rate = 0` autorisé (exonération à 0 %, le SQL autorise `Rate >= 0`).
- [x] **Modèle** : `PrecisionScale(10, 2)` sur les deux prix dans le validateur Update (sinon le SQL arrondit sans rien dire).
- [x] **Modèle** : `MustBeValidEan13()` au lieu de l'expression régulière (chiffre de contrôle de l'EAN, comme pour Article).
- [x] **Article / modèle** *(décision)* : `PurchasePriceExclVat = 0` autorisé, aligné sur le SQL (`SalePriceInclVat` inchangé).
- [x] **Suppression dans le stock** : `DeleteStockCommandHandler` attrape les exceptions (ex : violation de clé étrangère) et renvoie un `Result` en échec (annulation de la transaction, corps `Error` avec le message SQL, `500` depuis les codes HTTP de `FromResult`) au lieu d'une exception non gérée + tests unitaires.

</details>

---

<a id="search"></a>

## 🔎 Recherche par nom

### 💡 Optionnel

- [ ] ⚪ **Recherche partielle** — `LIKE '%name%'` au lieu d'une correspondance exacte sur `GetByNameAsync/{name}`. *(à rapprocher de la [pagination et recherche](#api-contract) si le front en a besoin)*

<details>
<summary>✅ <b>Faits</b></summary>

- [x] **Image** *(décision)* : les doublons de `ImageName` sont autorisés (pas de contrainte d'unicité, vérification commentée et inutile retirée de `StockImageRepository`).
  `GetByNameAsync/{name}` renvoie maintenant une liste (correspondance exacte, `404` si vide) pour toutes les entités du stock, au lieu de lever une exception (`500`) sur les doublons (Image, Article, BikeModel) ou de renvoyer une ligne au hasard (Category).

</details>

---

<a id="dto-review"></a>

## 🧾 Revue de la validation des DTO (2026-12-07)

### ⬜ À faire

> [!WARNING]
> **Impact sur les données :** un mot de passe de moins de 5 caractères (accepté avant par `EmployeeAddDto`) est maintenant **refusé à la connexion**.

- [ ] 🔴 **Employés existants avec un mot de passe de moins de 5 caractères** — ils ne peuvent plus se connecter.
  - Impossible à repérer en SQL : seul le hash Argon2 est stocké (`PasswordHash`).
  - Options : réinitialiser leur mot de passe (Admin), ou limiter `LoginRequestDtoValidator` à `NotEmpty` + `MaximumLength` *(recommandé : la politique de mot de passe s'applique quand on le **définit**, pas à la connexion)*.
- [ ] 🟠 **Bonnes pratiques pour les mots de passe** (`#warning` dans `ValidatorExtensions.MustBeValidPassword`) — longueur minimale / complexité plus fortes.
  - ⚠️ Si la règle devient plus stricte, `LoginRequestDto` ne doit vérifier que `NotEmpty` + `MaxLength`, sinon les employés avec un ancien mot de passe ne pourront plus se connecter.
- [ ] 🟠 **`AuthUserUpdatePasswordDto`** — `NewPassword` doit être différent de `OldPassword`.
- [ ] 🟠 **Supprimer les espaces en début et fin de texte** (Name, Email…) dans les mappers — `"  Shimano  "` est enregistré avec ses espaces. *(à faire avant que le front ne crée des données)*
- [ ] 🟢 **Cohérence : longueur minimale des noms** — `Article.Name` a `MinimumLength(2)`, `BikeModel.Name`, `BikeModel.Model` et `Category.Name` n'en ont pas.
- [ ] 🟢 **`EmployeeAddDtoValidator`** — retirer l'`IDispatcher` inutilisé (et ses `using`).
- [ ] 🟢 **Client / employé : validateur commun** — regrouper les règles communes de `Users` (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate) dans un seul validateur (`Include(...)`) pour éviter qu'elles divergent.
- [ ] 🟢 **Rôles** — `RoleAddDto` / `RoleUpdateDto` sont vides et inutilisés → les supprimer, ou les implémenter avec un validateur quand une route de rôle sera ajoutée.

<details>
<summary>✅ <b>6 faits</b> — cliquer pour déplier</summary>

- [x] **Mot de passe** : règle commune `MustBeValidPassword()` (5 à 100 caractères) pour `EmployeeAddDto`, `LoginRequestDto` et `AuthUserUpdatePasswordDto` (avant : un employé pouvait être créé avec un mot de passe refusé à la connexion).
- [x] **Email** : facultatif pour un client (envoyer `null` pour ne pas en mettre), toujours obligatoire pour un employé (connexion).
- [x] **Employé** : validation des dates `HiredAt` et `ContractEndAt`.
- [x] **Employé** : `ContractEndAt >= HiredAt` (contrat d'un jour autorisé, comme `CK_Employees_Contract`).
- [x] **Téléphone** : numéros belges et étrangers acceptés, règle commune `MustBeValidPhoneNumber()` (préfixe `+` ou `00`, 8 à 15 chiffres).
- [x] **Catégorie** : `Domain` normalisé avec le nom exact de l'enum dans les mappers Add/Update (`"bike"` → `"Bike"`).

</details>

---

<a id="tests"></a>

## 🧪 Tests

### ⬜ Tests unitaires

- [ ] 🟠 **Tests des validateurs Persons : compléter la couverture** (Customer / Employee / Login / UpdatePassword)
  - Aujourd'hui, seules les règles modifiées pendant la revue sont testées : email, téléphone, contrat, mot de passe.
  - Manquent : expressions régulières de FirstName / LastName / City / ZipCode / Country / VatNumber, BirthDate, longueurs.

### ⬜ Tests manuels avec Scalar

> [!NOTE]
> **Préparation :** déverrouiller le Vault, lancer `dotnet watch run --project BikeShopManager.WebApi --no-launch-profile`, ouvrir `https://localhost:7105/scalar`.
> Les routes du stock ne demandent pas de jeton (`[Authorize]` en commentaire, à refaire connecté une fois remis). Routes Customer / Employee / AuthUser : se connecter d'abord avec `POST api/Auth/LoginAsync`.
>
> **Codes HTTP attendus :**
>
> | Cas | Code |
> |---|:---:|
> | `AddAsync` réussi | `200` + id créé |
> | `UpdateAsync` réussi | `204` |
> | Erreur de format du DTO (forme, longueur, format) | `400` |
> | Liste sans résultat (`GetAsync` sur une table vide, `GetByNameAsync` sans correspondance) | `200 []` |
> | Introuvable (id de la route) | `404` |
> | `DeleteAsync` réussi | `204` |
> | Existe déjà (doublon sur un champ unique) ou suppression d'un élément encore utilisé | `409` |
> | Validateur d'entité (id référencé inconnu, mauvais domaine, cycle…) | `422` |
> | Identifiants ou jeton invalides | `401` |
> | Exception (erreur SQL…) ou opération sans effet | `500` |
>
> Le corps de chaque erreur est `{ "code": "…", "message": "…" }` (sauf la `400` de validation des DTO, un `ValidationProblem`). Pour la `422` d'un validateur d'entité, le détail est dans `errors`, regroupé par champ : `{ "code": "…", "message": "… entity validation failed !", "errors": { "CategoryId": ["…"] } }`.
>
> Vérifier aussi le **message d'erreur**, pas seulement le code. Cocher un groupe quand tous ses cas se comportent comme prévu.

- [ ] 🔴 **Catégories** (`api/Stock/Category`) — ferme aussi le point 🔍 de la section [Catégories](#categories).
  - [ ] Ajouter `{ "name": "Test", "parentCategoryId": null, "domain": "bike" }` → `200`, `GetByIdAsync` affiche `"domain": "Bike"` (normalisé).
  - [ ] Ajouter la même catégorie une deuxième fois → `409` (existe déjà).
  - [ ] Modifier une catégorie avec le nom / parent / domaine d'une autre → `409` (existe déjà).
  - [ ] Modifier une catégorie avec `parentCategoryId` = son propre id → `422` « ParentCategoryId must be different from Category Id. ».
  - [ ] Ajouter une catégorie avec un `parentCategoryId` inconnu → `422` « ParentCategory id does not exists. ».
  - [ ] Ajouter une catégorie `Bike` sous un parent `Article` → `422` « ParentCategory must belong to the same domain. ».
  - [ ] Donner à un parent l'un de ses enfants (ou petits-enfants) comme `parentCategoryId` → `422` « …would create a cycle… ».
  - [ ] Changer le domaine d'une catégorie qui a des sous-catégories → `422` « …some child categories belong to another domain. ».
  - [ ] Changer le domaine d'une catégorie qui contient des articles ou des modèles → `422` « …some Articles or BikeModels are attached to this category. ».
  - [ ] Renommer cette même catégorie sans changer son domaine → `204`.
  - [ ] `EnableAsync` / `DisableAsync` d'un article ou d'un modèle avec un id inconnu → `404` (avant : aucune vérification d'existence).
- [ ] 🟠 **Article / modèle** (`api/Stock/Article`, `api/Stock/BikeModel`)
  - [ ] Ajouter un article avec une catégorie `Bike` → `422` « Category must belong to the Article domain. ».
  - [ ] Ajouter un modèle avec une catégorie `Article` → `422` « Category must belong to the Bike domain. ».
  - [ ] Modifier un article / modèle existant vers une catégorie du mauvais domaine → `422`.
  - [ ] Ajouter avec un `categoryId` inconnu → `422` « Category id does not exists. » seulement (pas d'erreur de domaine).
  - [ ] Ajouter avec des références valides et le bon domaine → `200`.
  - [ ] `GetByIdAsync` d'un article → vrais `createdAt` / `updatedAt` (avant : `0001-01-01T00:00:00`).
  - [ ] `purchasePriceExclVat = 0` → accepté ; `salePriceInclVat = 0` → `400`.
  - [ ] EAN avec un mauvais chiffre de contrôle (ex : `4006381333932`) → `400` ; EAN valide (ex : `4006381333931`) → accepté.
  - [ ] Modification d'un modèle avec un prix à 3 décimales (ex : `10.999`) → `400`.
- [ ] 🔴 **Suppression dans le stock** (`api/Stock/<Entité>/DeleteAsync/{id}`) — ⚠️ **à faire** : le code et les tests unitaires sont faits (voir [Validateurs vs SQL](#validators-sql)), mais les 6 requêtes `GetReferencesAsync` n'ont encore jamais été exécutées sur SQL Server (aucun test ne les couvre).
  - [ ] Id inconnu (n'importe quelle entité) → `404`.
  - [ ] **Brand** utilisée par un article et / ou un modèle → `409`, `errors` : `Articles`, `BikeModels` ; la marque est toujours là. Marque libre → `204`.
  - [ ] **Category** parente d'une sous-catégorie → `409`, `errors` : `Categories`. Catégorie utilisée par un article / modèle → `409`, `errors` : `Articles` / `BikeModels`. Catégorie libre → `204`.
  - [ ] **VatRate** utilisé par un article et / ou un modèle → `409`, `errors` : `Articles`, `BikeModels`. Taux libre → `204`.
  - [ ] **Location** utilisée par un exemplaire → `409`, `errors` : `BikeUnits`. Emplacement libre → `204`.
  - [ ] **BikeModel** utilisé par un exemplaire et / ou une image → `409`, `errors` : `BikeUnits`, `Images`. Modèle libre → `204`.
  - [ ] **Article** utilisé par une image → `409`, `errors` : `Images`. Article libre → `204`.
  - [ ] **Image** et **BikeUnit** → `204` (aucune référence dans le schéma `Stock`).
  - [ ] Vérifier le message de chaque `409` (ex : « Brand is used by 3 Articles, 1 BikeModels ! ») et l'absence de `0` dans `errors`.
- [ ] 🟠 **Image** (`api/Stock/Image`)
  - [ ] `articleId` et `bikeModelId` renseignés tous les deux, ou aucun → `400`.
  - [ ] `articleId` / `bikeModelId` inconnu → `422`.
  - [ ] Deux images avec le même `imageName` → `200` pour les deux.
- [ ] 🟢 **Taux de TVA / exemplaire** (`api/Stock/VatRate`, `api/Stock/BikeUnit`)
  - [ ] Taux de TVA avec `rate = 0` → `200`.
  - [ ] Exemplaire avec un `bikeModelId` ou un `locationId` inconnu → `422`.
- [ ] 🟠 **Recherche par nom** (`GetByNameAsync/{name}`)
  - [ ] La réponse est une **liste JSON**, même avec un seul résultat.
  - [ ] Noms en double (deux images, deux articles, deux modèles, deux catégories de domaines différents) → toutes les lignes, triées par id (avant : `500` ou une ligne au hasard).
  - [ ] Nom inconnu → `200 []`.
  - [ ] `GetAsync` sur une table vide (ex : `api/Stock/Location` sans emplacement) → `200 []`.
  - [ ] Erreur inattendue (ex : base arrêtée) → `500` `{ "code": "Error.Exception", "message": "An unexpected error occurred…" }`, détail de l'exception dans les logs uniquement.
- [ ] 🟠 **Client / employé** (`api/Customer`, `api/Employee`)
  - [ ] Client avec `"email": null` → accepté ; avec `"email": ""` → `400`.
  - [ ] Employé sans email → `400`.
  - [ ] Numéros `+33 6 12 34 56 78`, `0032 470 12 34 56`, `0470 12.34.56` → acceptés ; `12345` → `400`.
  - [ ] Employé avec `contractEndAt` = `hiredAt` (contrat d'un jour) → accepté ; `contractEndAt` avant `hiredAt` → `400`.
  - [ ] Création d'un employé avec un mot de passe de 4 caractères → `400`.
  - [x] Création d'un employé : même identité (email, prénom, nom) qu'un employé existant, ex : l'admin → `409` « Employee already exists ! » (avant : `500`, voir le [seeder de l'admin](#validators-sql)).
  - [x] Création d'un employé : même identité qu'un **client** existant → `200`, l'employé est rattaché au même `User` (pas de nouvelle ligne dans `Persons.Users`).
  - [x] Création d'un employé avec un `roleId` inconnu → `404` « Role not found ! », aucun employé créé.
- [ ] 🔴 **Authentification** (`api/Auth`, `api/AuthUser`)
  - [ ] Connexion avec un mot de passe de moins de 5 caractères → `400` (voir l'[avertissement sur les mots de passe](#dto-review)).
  - [ ] Connexion avec un employé valide → `200` + jeton, cookie du jeton de rafraîchissement posé.
  - [ ] `AuthUser/UpdatePasswordAsync` avec un nouveau mot de passe de moins de 5 caractères → `400`.

<details>
<summary>✅ <b>Faits</b></summary>

- [x] Tests des validateurs de DTO : BikeModel, BikeUnit, Brand, Image, Location, VatRate (Add/Update).
- [x] Tests des validateurs d'entité (AppCore) : Category (propre parent, parent existant, même domaine, cycles y compris une boucle déjà en base, domaine des sous-catégories), Image, BikeUnit, BikeModel, Article. Outils partagés : `Fakes/FakeStockRepository<T>`, `TestHelpers/TestEntities`, `TestHelpers/ValidationAssert`.
- [x] Tests des mappers de DTO (WebApi) : tous les mappers Add / Update / Response du stock, Customer, Employee, Role. Outil partagé `TestHelpers/MappingAssert` (réflexion : chaque propriété du DTO doit être mappée, données de test sans valeur par défaut). **Bug trouvé et corrigé** : `StockArticleResponseDtoMapper` ne copiait pas `CreatedAt` / `UpdatedAt` (l'API renvoyait `0001-01-01`).

</details>

---

<a id="api-contract"></a>

## 🤝 Contrat de l'API pour le frontend

> [!IMPORTANT]
> Ce que le front va utiliser directement : à fixer **avant** d'écrire les écrans du stock, pour ne pas avoir à les reprendre.

### ⬜ À faire

- [ ] 🟠 **Routes supplémentaires selon les écrans du front** *(à définir ensemble)* — **images d'un article ou d'un modèle** (ex : `GET api/Stock/Image/ByArticle/{id}`) : aujourd'hui il faut charger toutes les images puis filtrer.
- [ ] 🟠 **Exemplaires d'un modèle de vélo** (ex : `GET api/Stock/BikeUnit/ByBikeModel/{id}`) — même problème que pour les images.
- [ ] 🟠 **Filtre actif / inactif** des articles et des modèles — `GetAsync` renvoie tout, y compris les éléments désactivés.
- [ ] 🟢 **Pagination et recherche dans les listes du stock** — elles existent pour les clients et les employés (`PageResponse`), pas pour le stock. Pas gênant tant qu'il y a quelques centaines d'articles ; voir aussi la [recherche partielle](#search).

<details>
<summary>✅ <b>Faits</b></summary>

- [x] **Liste vide → `200 []`** *(décision)* : `GetStockQueryHandler` (table vide) et `GetStockByNameQueryHandler` (aucune correspondance) renvoient une liste vide au lieu de `404`, les deux routes sont harmonisées. Tests unitaires.
- [x] **Formats d'erreur documentés** dans le `readme.md` (section « Contrat de l'API ») : `ValidationProblem` pour la `400` des DTO, `{ code, message }` pour le reste, correspondance type d'erreur → statut HTTP.
- [x] **Détails des erreurs des validateurs d'entité** *(2026-12-08)* : `StockError<T>.FromValidation` ne met plus les erreurs dans `message` sous forme de texte (les retours à la ligne apparaissaient en `\n` dans Scalar), mais dans une nouvelle propriété `Errors` (`IDictionary<string, string[]>?`, optionnelle) du record `Error`, avec un message fixe (« … entity validation failed ! »). Corps de la `422` : `{ code, message, errors: { "Champ": ["…"] } }`, même forme que le `ValidationProblem` des DTO ; `errors` est omis des autres erreurs (`JsonIgnore` `WhenWritingNull`). Tests de `UpdateStockCommandHandlerTest` adaptés (détail cherché dans `Errors`). Le `readme.md` (« détails dans `message` ») sera mis à jour lors de sa revue.

</details>

---

<a id="quality"></a>

## 🧹 Comportement de l'API & qualité du code

### ⬜ À faire

- [ ] 🟢 **`cancellationToken` ignoré** — `StockArticleRepository.GetAsync` et `StockBikeModelRepository.GetAsync` appellent `QueryAsync(sql, transaction:)` sans `CommandDefinition` : utiliser `new CommandDefinition(sql, null, _dbSession.Transaction, cancellationToken: cancellationToken)` comme les autres requêtes.

<details>
<summary>✅ <b>Faits</b></summary>

- [x] **`#warning` dans `UpdateStockCommandHandler`** *(2026-12-08)* : le handler ne modifie plus `command.Entity.Id`. Il passe l'id de la route au validateur d'entité via `ValidationContext.RootContextData["Id"]`. `StockCategoryEntityValidator` (le seul validateur qui a besoin de l'id de l'entité) le lit avec `GetIdFromContext` (repli sur `Entity.Id` si le contexte ne le contient pas) pour toutes ses règles : propre parent, cycle, domaine des sous-catégories, éléments rattachés. Tests unitaires : les tests d'update de `StockCategoryEntityValidatorTest` passent l'id par le contexte avec une entité `Id = 0` (comme le mapper), un test vérifie que l'id du contexte est prioritaire sur `Entity.Id`, et `UpdateStockCommandHandlerTest` couvre le handler (succès, `NotFound`, `AlreadyExists`, validation avec l'id de la commande, exception). `FakeStockRepository<T>` implémente maintenant `UpdateAsync` et `ExistAndDifAsync`.
- [x] **Diagrammes de la base** (2026-12-08) : `docs/database/schema.drawio` (draw.io : vue d'ensemble + un onglet par schéma) et `docs/database/schema.dbml` (dbdiagram.io), générés depuis les scripts `Db_Schema_*.sql` par `dotnet run docs/database/GenerateDiagrams.cs`. Les colonnes de référence sans contrainte FK apparaissent en rouge (`FK?`). Voir `docs/database/README.md`.
- [x] **Décorateur de logging du dispatcher** : le log des exceptions (`Result.Exception`) est sorti de `TransactionalDispatcherDecorator` (revenu à son seul rôle : transaction des commandes, requêtes transmises directement) dans `LoggingDispatcherDecorator`. Composition dans `AddApplicationServices` : `Logging` → `Transactional` → `Dispatcher` (log après la fin de la transaction, rollback compris). Une exception levée par le commit / rollback n'est pas attrapée par le décorateur : elle remonte à `GlobalExceptionHandler`, qui la logue (pas de double log). Tests unitaires avec `Fakes/FakeDispatcher` et `Fakes/RecordingLogger<T>` : résultat transmis sans modification, une erreur loguée avec l'exception et le nom de la requête, rien de logué en cas de succès ou d'échec sans exception.
- [x] **Codes HTTP** : `ControllerBaseExtensions.FromError` / `ToStatusCode` choisissent le code d'après le code d'erreur : `404` NotFound / TableIsEmpty, `409` AlreadyExists, `422` ValidationError (validateurs d'entité), `400` InvalidPassword, `401` AuthError, `500` Exception et opérations sans effet. Utilisé par `FromResult` et par tous les contrôleurs (plus de `NotFound(error)` en dur). `Enable` / `Disable` du stock vérifient maintenant que l'id existe (`404` au lieu de `500`). Tests unitaires, dont un qui vérifie que chaque erreur des catalogues a une correspondance explicite.

</details>

---

<a id="security"></a>

## 🔐 Sécurité

- [ ] 🔴 **Routes du stock sans authentification** *(décision en attente sur les rôles)* — `[Authorize]` est en commentaire dans `StockControllerBase` et `StockActivableControllerBase`, et absent des `AddAsync` / `UpdateAsync` des 8 contrôleurs du stock : n'importe qui peut ajouter, modifier, supprimer, activer ou désactiver du stock sans jeton.
  - Remettre les attributs (proposition : lecture pour `Admin, Manager, Seller, Mechanic`, écriture pour `Admin, Manager`), puis refaire la checklist Scalar en étant connecté.
  - À faire avec le point sur les [mots de passe à la connexion](#dto-review), sinon certains employés ne pourront pas utiliser le front.

<details>
<summary>✅ <b>Faits</b></summary>

- [x] **Messages d'exception bruts renvoyés au client** : une exception attrapée par un handler devient `Error.Exception` avec un message générique ; l'exception est gardée dans `Result.Exception` et écrite dans les logs (avec la pile d'appels) par `LoggingDispatcherDecorator`. Les exceptions non gérées sont rattrapées par `GlobalExceptionHandler` (`UseExceptionHandler`) : log + `500` avec le même corps `{ code, message }` ; une requête annulée par le client n'est pas traitée comme une erreur. Tests unitaires.
- [x] **Faille Pkcs** (`NU1903` haute — [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx), `NU1902` modérée — [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7)) : `Microsoft.Data.SqlClient` 7.1.1 → **7.1.2** (version corrective), qui embarque `System.Security.Cryptography.Pkcs` 9.0.21 au lieu de 9.0.18. `dotnet list package --vulnerable --include-transitive` : plus aucun paquet vulnérable.

</details>

---

<a id="shop"></a>

## 🛒 Schéma Shop (`Db_Schema_Shop.sql`) — brouillon, pas encore utilisé

> [!NOTE]
> Le schéma `Shop` (devis / commandes, bons de livraison, ventes, factures, paiements, journal d'audit) **n'est pas terminé** et aucun code ne l'utilise encore. Les points ci-dessous ont été relevés le 2026-12-08 en générant les [diagrammes de la base](#quality) : à reprendre **avant** d'écrire les entités, repositories et handlers du Shop.
>
> Après chaque correction du script : relancer `dotnet run docs/database/GenerateDiagrams.cs` et retirer de `Config.ImplicitRefs` les colonnes qui ont maintenant leur clé étrangère.

### ⬜ À faire

- [ ] 🟠 **Ordre d'exécution des scripts SQL** — `Db_Schema_Shop.sql` fait référence à `Stock.Articles`, `Stock.BikeModels` et `Stock.BikeUnits` : il doit être lancé **après** `Db_Schema_Stock.sql` (et `Db_Schema_Persons.sql`), alors que l'ordre alphabétique des fichiers met Shop avant Stock. Concerne déjà la création d'une base neuve.
  - Préfixer les fichiers (`01_Db_Schema_Persons.sql`, `02_Db_Schema_Stock.sql`, `03_Db_Schema_Shop.sql`) ou documenter l'ordre dans le `readme.md`.
  - Penser à mettre à jour les noms de fichiers dans `docs/database/GenerateDiagrams.cs` en cas de renommage.
- [ ] 🟠 **Clés étrangères manquantes** — ces colonnes font référence à une autre table, mais aucune contrainte `FOREIGN KEY` ne les protège (affichées en rouge `FK?` dans les diagrammes) :

    | Colonne | Référence attendue |
    |---|---|
    | `OrderLines.VatRateId` | `Stock.VatRates(Id)` |
    | `SaleLines.SaleId` | `Shop.Sales(Id)` |
    | `SaleLines.ArticleId` | `Stock.Articles(Id)` |
    | `SaleLines.BikeUnitId` | `Stock.BikeUnits(Id)` |
    | `Payments.SaleId` | `Shop.Sales(Id)` |
    | `Payments.OrderId` | `Shop.Orders(Id)` |
    | `AuditLogs.EmployeeId` | `Persons.Employees(Id)` *(à décider : un journal d'audit se passe parfois volontairement de FK pour survivre à la suppression d'un employé)* |

- [ ] 🟠 **Factures reliées à rien** — `Shop.Invoices` n'a ni `SaleId` ni `OrderId` : impossible de savoir ce qui est facturé ni pour quel client.
  - À décider : une facture par vente (`SaleId` + `UNIQUE`) ? par commande ? avoirs (factures négatives) ?
- [ ] 🟠 **Valeurs autorisées des colonnes texte** — aucune contrainte `CHECK` (le script contient d'ailleurs `--Check on Status` dans `Sales`) :
  - `Status` de `Orders`, `OrderLines`, `DeliveryNotes`, `Sales`, `Invoices` ;
  - `OrderLines.Type`, `Payments.PaymentMethod`.
  - Définir d'abord les valeurs (enums dans Domain, comme `Domain` des catégories), puis ajouter les `CK_…` correspondants, comme `CK_BikeUnits_Status`.
- [ ] 🟠 **Cohérence des lignes et des paiements** — à exprimer en `CHECK` une fois les règles décidées (sur le modèle de `CK_Images_SingleOwner`) :
  - `OrderLines` : quelles références selon `Type` (article → `ArticleId`, vélo → `BikeModelId` et/ou `BikeUnitId`, main-d'œuvre / divers → `Label` seul) ;
  - `SaleLines` : au plus un de `ArticleId` / `BikeUnitId` ;
  - `Payments` : `SaleId` et/ou `OrderId` (acompte sur commande puis solde sur la vente ?) — aujourd'hui un paiement peut n'être rattaché à rien.
- [ ] 🟢 **Index sur les clés étrangères** — aucun index dans le schéma Shop, alors que Persons et Stock en ont (`IX_Articles_BrandId`…). À ajouter : `Orders(CustomerId)`, `Orders(EmployeeId)`, `OrderLines(OrderId)`, `Sales(CustomerId)`, `Sales(EmployeeId)`, `SaleLines(SaleId)`, `Payments(SaleId)`, `Payments(OrderId)`, `AuditLogs(EntityName, EntityId)`.
- [ ] 🟢 **TVA des lignes : deux approches différentes** — `OrderLines` garde une référence (`VatRateId`), `SaleLines` une copie du taux (`VatRate DECIMAL(5,2)`).
  - Recommandé : copier le taux (et le libellé) dans les deux tables, pour qu'un changement de `Stock.VatRates` ne modifie pas les anciens documents.
  - Attention aussi à l'arrondi : le stock enregistre `SalePriceInclVat`, les lignes `UnitPriceExclVat`.
- [ ] 🟢 **Unicité** :
  - `Orders.CommandNumber` : pas unique → index unique filtré (`WHERE CommandNumber IS NOT NULL`), comme `UX_Users_Email` ;
  - `Sales.DeliveryNoteId` : sans `UNIQUE`, un même bon de livraison peut être rattaché à plusieurs ventes : voulu ?
- [ ] 🟢 **Longueurs des colonnes** :
  - `Label NVARCHAR(50)` dans `OrderLines` / `SaleLines`, alors que `Stock.Articles.Name` et `Stock.BikeModels.Name` acceptent 100 caractères ;
  - `Label` facultatif dans `OrderLines`, obligatoire dans `SaleLines` ;
  - `Invoices.Status` en `NVARCHAR(20)`, les autres `Status` en `NVARCHAR(50)` ; `InvoiceNumber` 20, `QuoteNumber` 50.
- [ ] 🟢 **Nommage et coquilles du script** :
  - contraintes sans nom (noms générés par SQL Server, messages d'erreur illisibles) : `CHECK(Quantity > 0)` de `SaleLines`, `CHECK(Amount > 0)` de `Payments`, `UNIQUE` de `Invoices.InvoiceNumber` → `CK_SaleLines_Quantity`, `CK_Payments_Amount`, `UQ_Invoices_InvoiceNumber` ;
  - `CH_OrderLines_Quantity` → `CK_OrderLines_Quantity` (préfixe utilisé partout ailleurs) ;
  - `DECIMAl(12,2)` → `DECIMAL(12,2)` ; virgules en trop après `PRIMARY KEY (Id),` (`SaleLines`, `Invoices`, `Payments`, `AuditLogs`) ;
  - commentaire `--Delete StoShopck schema` → `Shop` ;
  - bloc `DROP` en commentaire dans le mauvais ordre (`Orders` avant `OrderLines` → échec sur la clé étrangère) : supprimer les enfants d'abord (`Payments`, `Invoices`, `SaleLines`, `Sales`, `DeliveryNotes`, `OrderLines`, `Orders`, `AuditLogs`).

### 💡 Optionnel

- [ ] ⚪ **Totaux des ventes** — `CHECK (TotalInclVat = TotalExclVat + TotalVat)` sur `Sales`, ou totaux calculés à partir des lignes plutôt qu'enregistrés.
- [ ] ⚪ **`AuditLogs` dans son propre schéma** (ex : `Audit`) — le journal concerne aussi le stock et les personnes, pas seulement la boutique.
