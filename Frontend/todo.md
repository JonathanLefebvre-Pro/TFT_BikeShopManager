# 🚲 BikeShopManager - Frontend - ToDo

<!-- nav:start -->
| 📍 **To-do** | 📜 [Changelog](docs/changelog.md) | 🅰️ [Revue Angular](docs/angular-review-2026-12-11.md) | 🎨 [Revue UI](docs/ui-review-2026-12-14.md) |
|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 15 · 🟢 26 · ⚪ 2</sub> | <sub>1 faits</sub> | <sub>code, patterns, tests · 11/12</sub> | <sub>interface, états, accessibilité · 14/12</sub> |

<sub>Compteurs calculés le 2026-12-14 par `.claude/skills/todo/scripts/progress.sh`</sub>
<!-- nav:end -->

> **Objectif de la phase actuelle : stabiliser et harmoniser l'interface avant le module Shop.**
> Customers et Employees doivent rejoindre le niveau du module Stock (états, erreurs, accessibilité).

> [!NOTE]
> **Règles du fichier :** une ligne par tâche, rangée par priorité. Les détails vont dans [📎 Détails](#details) en bas, le diagnostic complet dans les deux revues. Une tâche terminée est **retirée** d'ici et ajoutée, datée, au [changelog](docs/changelog.md). Numéros et compteurs : `.claude/skills/todo/scripts/progress.sh --write`, jamais à la main.
>
> **Thèmes :** 🐞 Bug · 🎨 Design et UX · ♿ Accessibilité · 🏗️ Architecture · 🧩 Code · ✅ Bonnes pratiques · 🛠️ Outillage · 🧪 Tests
>
> Après chaque changement d'interface : vérifier le rendu à 375px, 800px et 1280px, et la navigation au clavier seul.

**Sommaire :** [🔴 Maintenant](#now) · [🟠 Ensuite](#next) · [🟢 Plus tard](#later) · [⚪ Idées](#ideas) · [📎 Détails](#details)

---

<a id="now"></a>

## 1. 🔴 Maintenant

- [ ] `1.1` 🐞 **Réparer les pages d'édition Customers / Employees** — URL littérale `edit/:id` en cas d'erreur, `params.subscribe` imbriqué, `@defer` utilisé comme loader · [détail](#d-edit-pages)
- [ ] `1.2` 🐞 **Encoder la recherche Customers / Employees avec `HttpParams`** — `keywords` non encodé, envoie `"null"`
- [ ] `1.3` 🐞 **Réinitialiser toute la session au logout** — `clearSession()` laisse `Role` et `AuthUserId`
- [ ] `1.4` 🐞 **Réparer la liste Customers** — `pageSize = 3`, pagination jamais désactivée aux bornes et affichée dès 1 page, recherche qui ne part pas avec Entrée (→ `app-search-input`, idem Employees)

<a id="next"></a>

## 2. 🟠 Ensuite

- [ ] `2.1` 🎨 **Créer `app-list-state`** (chargement, vide, aucun résultat, erreur + *Retry*) — une liste en cours de chargement affiche aujourd'hui un faux état vide · [détail](#d-list-state)
- [ ] `2.2` 🎨 **Ajouter un service de notifications** (toast + `aria-live`) — aucune création, modification, activation ou suppression n'est confirmée
- [ ] `2.3` 🎨 **État *pending* sur les boutons submit** (`Saving…`) — empêche les doubles envois
- [ ] `2.4` 🎨 **Bouton *Retry* quand les données de référence d'un formulaire échouent** — Article, Bike model, Bike unit affichent `Loading...` / un texte sans action
- [ ] `2.5` ♿ **Refaire le motif « tableau + ligne dépliable »** — HTML invalide, détails inaccessibles au clavier · [détail](#d-table)
- [ ] `2.6` ♿ **`aria-label` sur les boutons icône, la pagination et les champs de recherche** — seuls un `title` ou un placeholder les nomment
- [ ] `2.7` ♿ **Rendre visible la raison d'un bouton désactivé** — `title` d'un bouton `disabled` invisible au tactile (→ `aria-disabled` ou texte d'aide)
- [ ] `2.8` ♿ **Signaler le stock bas autrement que par la couleur** — icône ou texte `Low` (WCAG 1.4.1)
- [ ] `2.9` ♿ **Écran de connexion** — vrais `<label>`, afficher le mot de passe, `role="alert"` sur l'erreur, texte propre au produit au lieu du gabarit générique
- [ ] `2.10` 🎨 **Harmoniser les textes** — ` !` en fin de message, titres et libellés incohérents · [détail](#d-texts)
- [ ] `2.11` 🎨 **Revoir la barre principale** — masquer Shop tant qu'il est vide, remplacer l'onglet Logout par un menu utilisateur (nom, rôle → *My profile*, *Log out*)
- [ ] `2.12` 🧩 **Aligner Customers et Employees sur le modèle Stock** · [détail](#d-modernize)
- [ ] `2.13` ✅ **Activer `strictTemplates`** (et `strict` explicite) dans `tsconfig.json` — aurait détecté le `isLoading()` privé des pages d'édition
- [ ] `2.14` ✅ **Supprimer les `console.log` et centraliser la gestion d'erreur** — `ErrorHandler`, service de notifications ou intercepteur
- [ ] `2.15` 🧪 **Tester la logique critique** — refresh sur 401 de l'`authInterceptor`, guards, mappers, pagination

<a id="later"></a>

## 3. 🟢 Plus tard

- [ ] `3.1` 🎨 **Lisibilité des tableaux** — badge `Active` / `Inactive` au lieu d'une case grisée, nombres à droite en `tabular-nums`, pagination `Previous` / `Next` + `Page 2 of 5`
- [ ] `3.2` 🎨 **Formulaire Customer en `fieldset`** (*Identity*, *Contact*, *Address*, *Preferences*) — comme le formulaire Article
- [ ] `3.3` 🎨 **Laisser le submit actif** — au clic, marquer les champs comme touchés et placer le focus sur le premier en erreur
- [ ] `3.4` 🎨 **Confirmer *Cancel* quand le formulaire a été modifié** — réutiliser `confirm-dialog`
- [ ] `3.5` 🎨 **`autocomplete` et `inputmode="decimal"`** sur les champs adaptés
- [ ] `3.6` 🎨 **Confirmation ou *Undo* sur la désactivation** — aujourd'hui immédiate, bouton rouge comme *Delete*
- [ ] `3.7` 🎨 **Une seule convention d'icônes enable / disable** — `matToggleOn/Off` (Stock) contre `matNoAccounts` (Customers)
- [ ] `3.8` 🎨 **Regrouper les référentiels Stock sous *Settings*** — Brands, Categories, Locations, VAT rates ; 7 onglets au même niveau aujourd'hui
- [ ] `3.9` 🎨 **Lien retour sur les pages d'ajout et d'édition** (`← Articles`)
- [ ] `3.10` 🎨 **Distinguer la page 404 de « accès refusé »** — la route `**` mène à la même page
- [ ] `3.11` 🎨 **Écran d'accueil « Today »** — `/main` ouvre la liste Customers · [détail](#d-today)
- [ ] `3.12` 🧩 **Activer `withComponentInputBinding()`** — `id` des pages d'édition en `input`
- [ ] `3.13` 🧩 **Réduire la duplication du Stock** · [détail](#d-stock-dup)
- [ ] `3.14` 🧩 **`ConfirmDialog` : `afterRenderEffect` au lieu de `effect()`** pour le DOM
- [ ] `3.15` 🧩 **Typer `hasAnyRoles` et `route.data['roles']` avec `UserRoles`** — le générique et le cast `as T` masquent les erreurs
- [ ] `3.16` 🧩 **Petites anomalies de code** · [détail](#d-small-fixes)
- [ ] `3.17` ✅ **Retirer l'injection inutile de `DatePipe`** — 4 panels et `app.config.ts`
- [ ] `3.18` ✅ **`logInterceptor`** — le brancher en dev seulement, ou le supprimer
- [ ] `3.19` 🏗️ **Ranger les fichiers** — casse kebab-case partout, services et pipe déplacés hors de `pages/`, `appCore/` et `infrastructure/services` · [détail](#d-files)
- [ ] `3.20` 🏗️ **Une seule forme d'alias pour les imports** — mélange de `@/app/presentation/...`, `@presentation/...`, `@mappers/...`
- [ ] `3.21` 🏗️ **Interfaces `I…Repository`** — les brancher par `InjectionToken`, ou les supprimer
- [ ] `3.22` 🏗️ **Pages coquilles en `loadComponent`** — `CustomersPage`, `EmployeesPage`, `StockPage`
- [ ] `3.23` 🛠️ **Ajouter ESLint** (`@angular-eslint`) — automatiserait une partie des points ci-dessus
- [ ] `3.24` 🛠️ **Retirer `libs/ui/**` de `tsconfig.app.json`** — chemin inexistant
- [ ] `3.25` 🛠️ **Tailwind : l'adopter ou le retirer** — installé mais jamais importé
- [ ] `3.26` 🧪 **Compléter les specs vides** — environ 40 specs ne testent que « should be created »

<a id="ideas"></a>

## 4. ⚪ Idées (seulement si besoin)

- [ ] `4.1` 🎨 **Filtrer à la frappe dans les listes Stock** — filtrage côté client, croix dans le champ au lieu de *Search* / *Clear*
- [ ] `4.2` 🏗️ **Réorganiser le projet par fonctionnalité** (`features/customers/{data, ui, pages, forms}`) — seulement si la navigation dans le code devient pénible

---

<a id="details"></a>

## 5. 📎 Détails

<a id="d-edit-pages"></a>

### 1.1 Pages d'édition Customers / Employees

[customers-edit-page.ts](src/app/presentation/pages/main/customers/customers-edit-page/customers-edit-page.ts), [employees-edit-page.ts](src/app/presentation/pages/main/employees/employees-edit-page/employees-edit-page.ts) et leurs templates :
- en cas d'erreur, `navigate` vers le segment littéral `edit/:id` → rediriger vers `../../list` ou `/error` ;
- `routeService.params.subscribe(...)` sans `takeUntilDestroyed`, avec un `subscribe` imbriqué → `withComponentInputBinding()` + `rxResource` / `httpResource` ;
- `@defer (when isLoading())` : `@defer` charge du code, pas des données ; `isLoading()` vaut `true` quand les données **sont** chargées et elle est `private` → `@if (customer(); as c) { … } @else { … }` ;
- le `@placeholder` « Please select a Customer to edit his details ! » n'a pas de sens quand on arrive par l'URL, et `Loading error !` n'offre aucune action → utiliser `app-list-state`.

<a id="d-list-state"></a>

### 2.1 États des écrans

- Modèle à suivre : la page « My Profile » (squelette `aria-busy`, erreur + *Retry*, état vide).
- Pendant le chargement, les tableaux affichent `There is nothing to display !` (articles) ou le message d'erreur par défaut (customers).
- Une recherche sans résultat doit dire `No article matches "xyz"` et proposer *Clear search*, au lieu du même texte qu'un stock vide.

<a id="d-table"></a>

### 2.5 Motif « tableau + ligne dépliable »

Utilisé par les 9 listes :
- aujourd'hui, `<tbody>` contient des `<app-…-table-row>`, un `<p>` (état vide) et un `<div class="details">` ; `<tfoot>` contient des `<input>` sans `<tr>`/`<td>` ;
- le `<tr>` porte `(click)` sans `tabindex`, `aria-expanded` ni chevron : sur mobile, les colonnes masquées ne sont accessibles qu'au clic ;
- proposition : composant ligne en `tbody[app-…-row]` (un tableau peut avoir plusieurs `<tbody>`) avec le `<tr>` principal (bouton chevron `aria-expanded` / `aria-controls`) et un `<tr>` de détails à un seul `<td colspan>` contenant un `<dl>` ;
- état vide et pagination dans un `<tr><td colspan>` ; les mixins `dt.table` / `dt.row` restent valables ;
- commencer par Brands, puis propager aux 8 autres listes.

<a id="d-texts"></a>

### 2.10 Textes

- Supprimer les ` !` : `There is nothing to display !`, `Customer details are loading !`, `Something went wrong !`, `Firstname is required !`.
- Une erreur dit quoi faire : `Customers could not be loaded. Check your connection and retry.`
- Titres : `Customers`, `New customer`, `Edit customer · Jean Dupont` (au lieu de `View Customers`, `Edit Selected Customer`, `Add Article`).
- Libellés : `First name`, `Last name`, `Zip code`, `VAT number`, sans ` : ` dans le texte (au lieu de `FirstName : `, `Lastname : `, `Zip Code : `, `VAT : `).

<a id="d-modernize"></a>

### 2.12 Aligner Customers et Employees sur le modèle Stock

- Lecture par `httpResource` / `rxResource` au lieu de `subscribe` + `signal.set`.
- `linkedSignal` dans les panels d'édition au lieu de copier l'input dans `ngOnInit`.
- Erreurs via `api-error-utility` au lieu du message en dur.
- Erreur passée au panel en `input` au lieu d'un appel `viewChild` (`handleDisplayErrorMessage()`).

<a id="d-today"></a>

### 3.11 Écran d'accueil « Today »

Contrat de design complet : [revue UI, section 4](docs/ui-review-2026-12-14.md#4-à-changer-complètement).
- Uniquement des données existantes : articles actifs sous leur minimum, vélos `Reserved`, contrats qui se terminent bientôt (Admin / Manager), raccourcis.
- Hors périmètre tant que Shop n'existe pas : chiffre d'affaires, ventes, graphiques.
- Un bloc par sujet, chacun avec son squelette, son état vide et son erreur + *Retry* ; blocs masqués selon le rôle.

<a id="d-stock-dup"></a>

### 3.13 Duplication du Stock

- 7 pages liste de 130 à 235 lignes répètent `keywords`, `pageNumber`, `filtered`, `paged`, `totalPages` → `createClientPagination(source, pageSize, filterFn)`.
- 8 services implémentent la même interface CRUD → classe de base `StockCrudService<TRes, TAdd, TUpd>(baseUrl)`.
- Mappers `@Service()` sans état → fonctions pures exportées (`toStockBrand(dto)`).

<a id="d-small-fixes"></a>

### 3.16 Petites anomalies de code

- URLs écrites `` `/${"api/Customer/GetAsync"}` `` (interpolation inutile).
- Virgules entre les `apply(...)` dans les schémas de formulaire (opérateur virgule).
- `var` dans `DateUtilityService`.
- Code commenté (`baseUrl`, route `**` dans `main.routes.ts`).

<a id="d-files"></a>

### 3.19 Organisation des fichiers

- Casse : guards en PascalCase (`AuthGuard.ts`, `RoleGuards.ts`), dossiers `domain/Customers|Stock|Shared`, DTO et FormData en camelCase (`customerAddDto.ts`) → `auth-guard.ts`, `domain/customers/`, `customer-add-dto.ts`.
- Pipe de présentation dans `appCore/pipes/` → `presentation/pipes/`.
- Services de permissions dans `infrastructure/services` alors qu'ils ne font aucun appel HTTP → `core/auth` ou la fonctionnalité concernée.
- `stock-display-settings.ts` et `stock-reference-data-loader.ts` sont des services rangés dans `pages/`.
