# 🧪 Checklist des tests manuels avec Scalar

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📜 [Changelog](todo-changelog.md) | ⚖️ [Décisions](todo-decisions.md) | 📍 **Tests** | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 9 · 🟢 10 · ⚪ 4</sub> | <sub>9 tâches détaillées</sub> | <sub>50 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Procédure réutilisable. Cocher un cas quand il se comporte comme prévu. Quand **tous** les cas d'un groupe sont cochés, retirer la tâche correspondante du [todo](../todo.md) et l'ajouter au [changelog](todo-changelog.md).

## 1. Préparation

1. Déverrouiller le Vault.
2. Lancer `dotnet watch run --project BikeShopManager.WebApi --no-launch-profile`.
3. Ouvrir `https://localhost:7105/scalar`.

Toutes les routes, stock compris, demandent un jeton : se connecter d'abord avec `POST api/Auth/LoginAsync`. Les rôles autorisés par route sont dans le [readme](../readme.md#stock-endpoints).

## 2. Codes HTTP attendus

| Cas | Code |
|---|:---:|
| `AddAsync` réussi | `200` + id créé |
| `UpdateAsync` réussi | `204` |
| Erreur de format du DTO (forme, longueur, format) | `400` |
| Liste sans résultat (`GetAsync` sur une table vide, `GetByNameAsync` sans correspondance) | `200 []` |
| Introuvable (id de la route) | `404` |
| `DeleteAsync` réussi | `204` |
| Existe déjà (doublon sur un champ unique) ou suppression d'un élément encore utilisé | `409` |
| Validateur d'entité (id référencé inconnu, mauvais domaine, cycle…) | `422` |
| Identifiants ou jeton invalides, ou route appelée sans jeton | `401` |
| Connecté, mais rôle non autorisé sur la route | `403` |
| Exception (erreur SQL…) ou opération sans effet | `500` |

Le corps de chaque erreur est `{ "code": "…", "message": "…" }` (sauf la `400` de validation des DTO, un `ValidationProblem`). Pour la `422` d'un validateur d'entité, le détail est dans `errors`, regroupé par champ : `{ "code": "…", "message": "… entity validation failed !", "errors": { "CategoryId": ["…"] } }`.

Vérifier aussi le **message d'erreur**, pas seulement le code.

---

<a id="stock-roles"></a>

## 3. 🔴 Rôles du stock (`api/Stock/<Entité>`)

`[Authorize]` remis sur toutes les routes du stock le 2026-12-10 (voir la [décision](todo-decisions.md#prises)). Prévoir un compte par rôle, ou au moins `Admin` et `Mechanic`.

- [ ] `3.1` Sans jeton : `GetAsync`, `AddAsync`, `DeleteAsync` → `401`.
- [ ] `3.2` `Mechanic` : `GetAsync`, `GetByIdAsync`, `GetByNameAsync` → `200`.
- [ ] `3.3` `Mechanic` : `AddAsync`, `UpdateAsync`, `EnableAsync`, `DisableAsync` (Article ou BikeModel) → `403`, rien n'est modifié.
- [ ] `3.4` `Mechanic` : `DeleteAsync` sur les 8 entités → `403`, l'élément est toujours là. *(2026-12-10 : `403` et élément toujours présent vérifiés sur VatRate, Location, Category, Brand, BikeUnit, BikeModel, Article ; reste Image.)*
- [ ] `3.5` `Seller` (ou `Manager`) : `AddAsync`, `UpdateAsync`, `EnableAsync`, `DisableAsync` → `200` / `204`.
- [ ] `3.6` `Seller` (ou `Manager`) : `DeleteAsync` → `403`, l'élément est toujours là.
- [ ] `3.7` `Admin` : `DeleteAsync` d'un élément libre → `204`.

<a id="delete"></a>

## 4. 🔴 Suppression dans le stock (`api/Stock/<Entité>/DeleteAsync/{id}`)

Le code et les tests unitaires sont faits (voir le [changelog](todo-changelog.md#validators-sql)), mais les 6 requêtes `GetReferencesAsync` n'ont encore jamais été exécutées sur SQL Server (aucun test ne les couvre).

- [ ] `4.1` Id inconnu (n'importe quelle entité) → `404`.
- [ ] `4.2` **Brand** utilisée par un article et / ou un modèle → `409`, `errors` : `Articles`, `BikeModels` ; la marque est toujours là. Marque libre → `204`.
- [ ] `4.3` **Category** parente d'une sous-catégorie → `409`, `errors` : `Categories`. Catégorie utilisée par un article / modèle → `409`, `errors` : `Articles` / `BikeModels`. Catégorie libre → `204`.
- [ ] `4.4` **VatRate** utilisé par un article et / ou un modèle → `409`, `errors` : `Articles`, `BikeModels`. Taux libre → `204`.
- [ ] `4.5` **Location** utilisée par un exemplaire → `409`, `errors` : `BikeUnits`. Emplacement libre → `204`.
- [ ] `4.6` **BikeModel** utilisé par un exemplaire et / ou une image → `409`, `errors` : `BikeUnits`, `Images`. Modèle libre → `204`.
- [ ] `4.7` **Article** utilisé par une image → `409`, `errors` : `Images`. Article libre → `204`.
- [ ] `4.8` **Image** et **BikeUnit** → `204` (aucune référence dans le schéma `Stock`).
- [ ] `4.9` Vérifier le message de chaque `409` (ex : « Brand is used by 3 Articles, 1 BikeModels ! ») et l'absence de `0` dans `errors`.

<a id="categories"></a>

## 5. 🔴 Catégories (`api/Stock/Category`)

Propre parent (`StockCategoryEntityValidator`), doublons (`StockCategoryRepository.ExistAsync` / `ExistAndDifAsync`, `UQ_Categories_Domain_ParentCategoryId_Name`), domaine, cycles, éléments rattachés.

- [ ] `5.1` Ajouter `{ "name": "Test", "parentCategoryId": null, "domain": "bike" }` → `200`, `GetByIdAsync` affiche `"domain": "Bike"` (normalisé).
- [ ] `5.2` Ajouter la même catégorie une deuxième fois → `409` (existe déjà).
- [ ] `5.3` Modifier une catégorie avec le nom / parent / domaine d'une autre → `409` (existe déjà).
- [ ] `5.4` Modifier une catégorie avec `parentCategoryId` = son propre id → `422` « ParentCategoryId must be different from Category Id. ».
- [ ] `5.5` Ajouter une catégorie avec un `parentCategoryId` inconnu → `422` « ParentCategory id does not exists. ».
- [ ] `5.6` Ajouter une catégorie `Bike` sous un parent `Article` → `422` « ParentCategory must belong to the same domain. ».
- [ ] `5.7` Donner à un parent l'un de ses enfants (ou petits-enfants) comme `parentCategoryId` → `422` « …would create a cycle… ».
- [ ] `5.8` Changer le domaine d'une catégorie qui a des sous-catégories → `422` « …some child categories belong to another domain. ».
- [ ] `5.9` Changer le domaine d'une catégorie qui contient des articles ou des modèles → `422` « …some Articles or BikeModels are attached to this category. ».
- [ ] `5.10` Renommer cette même catégorie sans changer son domaine → `204`.

<a id="auth"></a>

## 6. 🔴 Authentification (`api/Auth`, `api/AuthUser`)

- [ ] `6.1` Connexion avec un mot de passe de moins de 5 caractères → `400`.
- [ ] `6.2` Connexion avec un employé valide → `200` + jeton, cookie du jeton de rafraîchissement posé.
- [ ] `6.3` `AuthUser/UpdatePasswordAsync` avec un nouveau mot de passe de moins de 5 caractères → `400`.

<a id="article"></a>

## 7. 🟠 Article / modèle (`api/Stock/Article`, `api/Stock/BikeModel`)

- [ ] `7.1` Ajouter un article avec une catégorie `Bike` → `422` « Category must belong to the Article domain. ».
- [ ] `7.2` Ajouter un modèle avec une catégorie `Article` → `422` « Category must belong to the Bike domain. ».
- [ ] `7.3` Modifier un article / modèle existant vers une catégorie du mauvais domaine → `422`.
- [ ] `7.4` Ajouter avec un `categoryId` inconnu → `422` « Category id does not exists. » seulement (pas d'erreur de domaine).
- [ ] `7.5` Ajouter avec des références valides et le bon domaine → `200`.
- [ ] `7.6` `GetByIdAsync` d'un article → vrais `createdAt` / `updatedAt` (avant : `0001-01-01T00:00:00`).
- [ ] `7.7` `purchasePriceExclVat = 0` → accepté ; `salePriceInclVat = 0` → `400`.
- [ ] `7.8` EAN avec un mauvais chiffre de contrôle (ex : `4006381333932`) → `400` ; EAN valide (ex : `4006381333931`) → accepté.
- [ ] `7.9` Modification d'un modèle avec un prix à 3 décimales (ex : `10.999`) → `400`.
- [ ] `7.10` `EnableAsync` / `DisableAsync` d'un article ou d'un modèle avec un id inconnu → `404` (avant : aucune vérification d'existence).

<a id="image"></a>

## 8. 🟠 Image (`api/Stock/Image`)

- [ ] `8.1` `articleId` et `bikeModelId` renseignés tous les deux, ou aucun → `400`.
- [ ] `8.2` `articleId` / `bikeModelId` inconnu → `422`.
- [ ] `8.3` Deux images avec le même `imageName` → `200` pour les deux.

<a id="search"></a>

## 9. 🟠 Recherche par nom (`GetByNameAsync/{name}`)

- [ ] `9.1` La réponse est une **liste JSON**, même avec un seul résultat.
- [ ] `9.2` Noms en double (deux images, deux articles, deux modèles, deux catégories de domaines différents) → toutes les lignes, triées par id (avant : `500` ou une ligne au hasard).
- [ ] `9.3` Nom inconnu → `200 []`.
- [ ] `9.4` `GetAsync` sur une table vide (ex : `api/Stock/Location` sans emplacement) → `200 []`.
- [ ] `9.5` Erreur inattendue (ex : base arrêtée) → `500` `{ "code": "Error.Exception", "message": "An unexpected error occurred…" }`, détail de l'exception dans les logs uniquement.

<a id="persons"></a>

## 10. 🟠 Client / employé (`api/Customer`, `api/Employee`)

- [ ] `10.1` Client avec `"email": null` → accepté ; avec `"email": ""` → `400`.
- [ ] `10.2` Employé sans email → `400`.
- [ ] `10.3` Numéros `+33 6 12 34 56 78`, `0032 470 12 34 56`, `0470 12.34.56` → acceptés ; `12345` → `400`.
- [ ] `10.4` Employé avec `contractEndAt` = `hiredAt` (contrat d'un jour) → accepté ; `contractEndAt` avant `hiredAt` → `400`.
- [ ] `10.5` Création d'un employé avec un mot de passe de 4 caractères → `400`.
- [x] `10.6` Création d'un employé : même identité (email, prénom, nom) qu'un employé existant, ex : l'admin → `409` « Employee already exists ! » (avant : `500`, voir le [seeder de l'admin](todo-changelog.md#validators-sql)).
- [x] `10.7` Création d'un employé : même identité qu'un **client** existant → `200`, l'employé est rattaché au même `User` (pas de nouvelle ligne dans `Persons.Users`).
- [x] `10.8` Création d'un employé avec un `roleId` inconnu → `404` « Role not found ! », aucun employé créé.

<a id="vat"></a>

## 11. 🟢 Taux de TVA / exemplaire (`api/Stock/VatRate`, `api/Stock/BikeUnit`)

- [ ] `11.1` Taux de TVA avec `rate = 0` → `200`.
- [ ] `11.2` Exemplaire avec un `bikeModelId` ou un `locationId` inconnu → `422`.
