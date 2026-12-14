# 📎 BikeShopManager - Backend - Détails des tâches

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📍 **Détails** | 📜 [Changelog](todo-changelog.md) | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-scalar-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 9 · 🟢 10 · ⚪ 4</sub> | <sub>9 tâches détaillées</sub> | <sub>50 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Ce qui ne tient pas dans les deux lignes d'une tâche du [todo](../todo.md) : diagnostic, fichiers concernés, pistes. Chaque bloc porte le numéro de sa tâche.

<a id="d-logout"></a>

## 2.1 Déconnexion incomplète

Seul le refresh token envoyé est révoqué :
- le `SecurityStamp` est généré mais jamais enregistré (variable inutilisée) : l'enregistrer avec `UpdateEmployeeSecurityStamp`, comme `DisableEmployeeCommandHandler` ;
- révoquer aussi tous les refresh tokens actifs de l'employé (`RevokeAllActiveTokensAsync`, en commentaire) — ⏸️ [à décider](todo-decisions.md#en-attente) : tous les appareils, ou seulement l'appareil courant ?
- retirer ensuite les deux `#warning`.

<a id="d-email"></a>

## 3.2 Email unique client / employé

`UX_Users_Email` sur `Persons.Users` n'est pas vérifié avant le SQL :
- ajout : un email déjà utilisé par **une autre** personne (identité différente) → l'insertion échoue en SQL ;
- modification : aucune vérification → mettre l'email d'une autre personne échoue en SQL ;
- les deux finissent en `500` avec le message SQL brut → vérifier d'abord avec `GetUserByMail` et renvoyer une erreur `AlreadyExists` claire.

<a id="d-bikeunit-sold"></a>

## 3.5 Exemplaire vendu ou réservé : suppression et désactivation

Aujourd'hui, seule l'interface du front protège ces exemplaires : un appel direct à l'API (`DeleteAsync`, `DisableAsync` de `StockBikeUnitController`) passe.
- `Sold` : un `BikeUnit` vendu ne doit être ni supprimé ni désactivé (il devra rester lié à sa vente).
- `Reserved` : un `BikeUnit` réservé ne doit pas être supprimé.
- Vérifier le statut côté API avant ces actions, et renvoyer une erreur métier claire (`409`) au lieu de les exécuter.
- Ajouter les tests unitaires et les cas Scalar correspondants.

<a id="d-tests-persons"></a>

## 4.5 Tests des validateurs Persons (Customer / Employee / Login / UpdatePassword)

- Aujourd'hui, seules les règles modifiées pendant la revue sont testées : email, téléphone, contrat, mot de passe.
- Manquent : expressions régulières de FirstName / LastName / City / ZipCode / Country / VatNumber, BirthDate, longueurs.

<a id="d-routes"></a>

## 5.1 Routes supplémentaires selon les écrans du front

Listes filtrées par parent : aujourd'hui, il faut tout charger puis filtrer.
- images d'un article ou d'un modèle (ex : `GET api/Stock/Image/ByArticle/{id}`, `ByBikeModel/{id}`) ;
- exemplaires d'un modèle de vélo (ex : `GET api/Stock/BikeUnit/ByBikeModel/{id}`).

<a id="d-pagination"></a>

## 5.3 Pagination et recherche dans les listes du stock

Elles existent pour les clients et les employés (`PageResponse`), pas pour le stock. Pas gênant tant qu'il y a quelques centaines d'articles.
- Recherche partielle : `LIKE '%name%'` au lieu de la correspondance exacte de `GetByNameAsync/{name}`.

<a id="d-sale-price"></a>

## 7.4 Article / modèle : `SalePriceInclVat = 0`

Refusé par les validateurs, autorisé par le SQL (`>= 0`).
- Règle métier voulue : éviter de vendre gratuitement par erreur (un article offert = une remise sur la vente).
- Si besoin, aligner le SQL sur la règle : `SalePriceInclVat > 0` dans `CK_Articles_Prices` et `CK_BikeModels_Prices`.

<a id="d-n-plus-1"></a>

## 8.1 Listes paginées des clients et des employés : `User` manquant

`GetCustomersQueryHandler`, `GetEmployeesQueryHandler` (`//TODO`) — pour chaque ligne, une requête `GetUserById` (et `GetEmployeeRole` pour les employés) :
- un client / employé sans `User` est renvoyé avec `User = null` (l'échec de toute la requête est en commentaire) ; un employé sans rôle fait échouer **toute** la liste (`EmployeeRoleError.NotFound` → `404`) ;
- recommandé : une seule requête avec `JOIN` sur `Persons.Users` (et `EmployeeRoles`) dans le repository → plus de requête par ligne (N+1), et une ligne sans `User` ne peut plus apparaître (`UserId` est `NOT NULL` avec une clé étrangère : `FK_Customers_Users`, `FK_Employees_Users`) ;
- retirer ensuite les `//TODO`.

<a id="d-category-perf"></a>

## 8.2 Validateur de catégorie : performances

`StockCategoryEntityValidator` charge des tables entières puis filtre en mémoire :
- **éléments rattachés** (`HasAttachedItemsAsync` charge tous les articles et tous les modèles) → réutiliser `StockCategoryRepository.GetReferencesAsync`, qui compte déjà en SQL les `Articles` et `BikeModels` de la catégorie (ajouté pour la suppression) : aucun nouveau repository nécessaire, `IStockRepository<Category>` est déjà injecté (les repositories Article et BikeModel ne seraient alors plus utiles dans ce validateur) ;
- **domaine des sous-catégories** (`GetAsync()` + LINQ) → requête dédiée `EXISTS ... WHERE ParentCategoryId = @Id AND Domain <> @Domain`, via un nouveau `IStockCategoryRepository : IStockRepository<Category>` (à enregistrer dans la DI et à injecter dans le validateur).
