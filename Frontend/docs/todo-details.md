# 📎 BikeShopManager - Frontend - Détails des tâches

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📍 **Détails** | 📜 [Changelog](todo-changelog.md) | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-ui-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 3 · 🟠 16 · 🟢 28 · ⚪ 2</sub> | <sub>10 tâches détaillées</sub> | <sub>7 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Ce qui ne tient pas dans les deux lignes d'une tâche du [todo](../todo.md) : diagnostic, fichiers concernés, pistes. Chaque bloc porte le numéro de sa tâche.

<a id="d-edit-pages"></a>

## 1.1 Pages d'édition Customers / Employees

[customers-edit-page.ts](../src/app/presentation/pages/main/customers/customers-edit-page/customers-edit-page.ts), [employees-edit-page.ts](../src/app/presentation/pages/main/employees/employees-edit-page/employees-edit-page.ts) et leurs templates :
- en cas d'erreur, `navigate` vers le segment littéral `edit/:id` → rediriger vers `../../list` ou `/error` ;
- `routeService.params.subscribe(...)` sans `takeUntilDestroyed`, avec un `subscribe` imbriqué → `withComponentInputBinding()` + `rxResource` / `httpResource` ;
- `@defer (when isLoading())` : `@defer` charge du code, pas des données ; `isLoading()` vaut `true` quand les données **sont** chargées et elle est `private` → `@if (customer(); as c) { … } @else { … }` ;
- le `@placeholder` « Please select a Customer to edit his details ! » n'a pas de sens quand on arrive par l'URL, et `Loading error !` n'offre aucune action → utiliser `app-list-state`.

<a id="d-table"></a>

## 2.1 Motif « tableau + ligne dépliable »

Utilisé par les 9 listes :
- aujourd'hui, `<tbody>` contient des `<app-…-table-row>`, un `<p>` (état vide) et un `<div class="details">` ; `<tfoot>` contient des `<input>` sans `<tr>`/`<td>` ;
- le `<tr>` porte `(click)` sans `tabindex`, `aria-expanded` ni chevron : sur mobile, les colonnes masquées ne sont accessibles qu'au clic ;
- proposition : composant ligne en `tbody[app-…-row]` (un tableau peut avoir plusieurs `<tbody>`) avec le `<tr>` principal (bouton chevron `aria-expanded` / `aria-controls`) et un `<tr>` de détails à un seul `<td colspan>` contenant un `<dl>` ;
- état vide et pagination dans un `<tr><td colspan>` ; les mixins `dt.table` / `dt.row` restent valables ;
- commencer par Brands, puis propager aux 8 autres listes.

<a id="d-list-state"></a>

## 3.1 États des écrans

- Modèle à suivre : la page « My Profile » (squelette `aria-busy`, erreur + *Retry*, état vide).
- Pendant le chargement, les tableaux affichent `There is nothing to display !` (articles) ou le message d'erreur par défaut (customers).
- Une recherche sans résultat doit dire `No article matches "xyz"` et proposer *Clear search*, au lieu du même texte qu'un stock vide.

<a id="d-texts"></a>

## 3.5 Textes

- Supprimer les ` !` : `There is nothing to display !`, `Customer details are loading !`, `Something went wrong !`, `Firstname is required !`.
- Une erreur dit quoi faire : `Customers could not be loaded. Check your connection and retry.`
- Titres : `Customers`, `New customer`, `Edit customer · Jean Dupont` (au lieu de `View Customers`, `Edit Selected Customer`, `Add Article`).
- Libellés : `First name`, `Last name`, `Zip code`, `VAT number`, sans ` : ` dans le texte (au lieu de `FirstName : `, `Lastname : `, `Zip Code : `, `VAT : `).

<a id="d-today"></a>

## 3.16 Écran d'accueil « Today »

Contrat de design complet : [revue UI, section 4](review-ui-2026-12-14.md#4-à-changer-complètement).
- Uniquement des données existantes : articles actifs sous leur minimum, vélos `Reserved`, contrats qui se terminent bientôt (Admin / Manager), raccourcis.
- Hors périmètre tant que Shop n'existe pas : chiffre d'affaires, ventes, graphiques.
- Un bloc par sujet, chacun avec son squelette, son état vide et son erreur + *Retry* ; blocs masqués selon le rôle.

<a id="d-modernize"></a>

## 6.1 Aligner Customers et Employees sur le modèle Stock

- Lecture par `httpResource` / `rxResource` au lieu de `subscribe` + `signal.set`.
- `linkedSignal` dans les panels d'édition au lieu de copier l'input dans `ngOnInit`.
- Erreurs via `api-error-utility` au lieu du message en dur.
- Erreur passée au panel en `input` au lieu d'un appel `viewChild` (`handleDisplayErrorMessage()`).

<a id="d-stock-dup"></a>

## 6.3 Duplication du Stock

- 7 pages liste de 130 à 235 lignes répètent `keywords`, `pageNumber`, `filtered`, `paged`, `totalPages` → `createClientPagination(source, pageSize, filterFn)`.
- 8 services implémentent la même interface CRUD → classe de base `StockCrudService<TRes, TAdd, TUpd>(baseUrl)`.
- Mappers `@Service()` sans état → fonctions pures exportées (`toStockBrand(dto)`).

<a id="d-small-fixes"></a>

## 6.5 Petites anomalies de code

- URLs écrites `` `/${"api/Customer/GetAsync"}` `` (interpolation inutile).
- Virgules entre les `apply(...)` dans les schémas de formulaire (opérateur virgule).
- `var` dans `DateUtilityService`.
- Code commenté (`baseUrl`, route `**` dans `main.routes.ts`).

<a id="d-files"></a>

## 7.1 Organisation des fichiers

- Casse : guards en PascalCase (`AuthGuard.ts`, `RoleGuards.ts`), dossiers `domain/Customers|Stock|Shared`, DTO et FormData en camelCase (`customerAddDto.ts`) → `auth-guard.ts`, `domain/customers/`, `customer-add-dto.ts`.
- Pipe de présentation dans `appCore/pipes/` → `presentation/pipes/`.
- Services de permissions dans `infrastructure/services` alors qu'ils ne font aucun appel HTTP → `core/auth` ou la fonctionnalité concernée.
- `stock-display-settings.ts` et `stock-reference-data-loader.ts` sont des services rangés dans `pages/`.

<a id="d-style-budget"></a>

## 8.4 Alléger le CSS des lignes Articles et Modèles de vélo

Budget `anyComponentStyle` d'[angular.json](../angular.json) (configuration `production` seulement, `ng serve` n'est pas concerné) : avertissement à 4 kB, **erreur à 8 kB**. Au dernier build du 2026-12-14 (badge de statut compris) : [stock-article-table-row.scss](../src/app/presentation/components/stock/articles/stock-article-table-row/stock-article-table-row.scss) 6,61 kB, [stock-bike-model-table-row.scss](../src/app/presentation/components/stock/bike-models/stock-bike-model-table-row/stock-bike-model-table-row.scss) **7,11 kB**. Les mesures par mixin ci-dessous datent d'avant l'ajout du badge.

Part de chaque mixin (Sass compressé, avant Angular, en octets) :

| Mixin | Articles | Modèles de vélo |
|---|---|---|
| `dt.row` | 2 018 | 2 143 |
| `dt.grid` (colonnes avec prix d'achat) | 1 148 | 1 319 |
| `dt.details-columns` sans prix d'achat | 849 | 929 |
| `dt.details-columns` avec prix d'achat | 1 433 | 1 607 |
| dont masquage des sections vides (7 règles `:has`) | 1 115 | 1 242 |
| `dt.details-sections` | 754 | 754 |
| `dt.row-details` | 78 | 78 |
| Règles propres au composant | 373 | 327 |

Pistes, de la plus rentable à la moins rentable :
- alléger le masquage des sections vides dans `details-columns` (≈ 1 kB) : ne générer la règle que pour les sections marquées dans le HTML comme ne contenant que des champs repris d'une colonne, avec des sélecteurs plus courts ;
- déplacer `details-sections` dans `styles.scss` (≈ 0,75 kB), au prix de styles globaux, contraire à la convention des mixins par composant ;
- relever `maximumError` dans `angular.json` (ces deux composants ont deux jeux de colonnes).
