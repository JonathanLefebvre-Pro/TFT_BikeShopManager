# 🚲 BikeShopManager - Frontend - ToDo

<!-- nav:start -->
| 📍 **To-do** | 📜 [Changelog](docs/changelog.md) | 🅰️ [Revue Angular](docs/angular-review-2026-12-11.md) | 🎨 [Revue UI](docs/ui-review-2026-12-14.md) |
|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 15 · 🟢 26 · ⚪ 2</sub> | <sub>1 faits</sub> | <sub>code, patterns, tests · 11/12</sub> | <sub>interface, états, accessibilité · 14/12</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

**Sommaire :** [🐞 Bug](#bug) · [♿ Accessibilité](#a11y) · [🎨 Design et UX](#design) · [🧪 Tests](#tests) · [✅ Bonnes pratiques](#practices) · [🧩 Code](#code) · [🏗️ Architecture](#architecture) · [🛠️ Outillage](#tooling) · [📎 Détails](#details)

---

<a id="bug"></a>

## 1. 🐞 Bug

- **Réparer les pages d'édition Customers / Employees** · `#1.1` 🔴\
  URL littérale <samp>edit/:id</samp> en cas d'erreur, <samp>params.subscribe</samp> imbriqué, <samp>@defer</samp> utilisé comme loader · [détail](#d-edit-pages) · 2026-12-11

- **Encoder la recherche Customers / Employees avec <samp>HttpParams</samp>** · `#1.2` 🔴\
  <samp>keywords</samp> non encodé, envoie <samp>"null"</samp> · 2026-12-11

- **Réinitialiser toute la session au logout** · `#1.3` 🔴\
  <samp>clearSession()</samp> laisse <samp>Role</samp> et <samp>AuthUserId</samp> · 2026-12-11

- **Réparer la liste Customers** · `#1.4` 🔴\
  <samp>pageSize = 3</samp>, pagination jamais désactivée aux bornes et affichée dès 1 page, recherche qui ne part pas avec Entrée (→ <samp>app-search-input</samp>, idem Employees) · 2026-12-11

<a id="a11y"></a>

## 2. ♿ Accessibilité

- **Refaire le motif « tableau + ligne dépliable »** · `#2.1` 🟠\
  HTML invalide, détails inaccessibles au clavier · [détail](#d-table) · 2026-12-14

- **<samp>aria-label</samp> sur les boutons icône, la pagination et les champs de recherche** · `#2.2` 🟠\
  Seuls un <samp>title</samp> ou un placeholder les nomment · 2026-12-14

- **Rendre visible la raison d'un bouton désactivé** · `#2.3` 🟠\
  <samp>title</samp> d'un bouton <samp>disabled</samp> invisible au tactile (→ <samp>aria-disabled</samp> ou texte d'aide) · 2026-12-14

- **Signaler le stock bas autrement que par la couleur** · `#2.4` 🟠\
  Icône ou texte <samp>Low</samp> (WCAG 1.4.1) · 2026-12-14

- **Écran de connexion** · `#2.5` 🟠\
  Vrais <samp>&lt;label&gt;</samp>, afficher le mot de passe, <samp>role="alert"</samp> sur l'erreur, texte propre au produit au lieu du gabarit générique · 2026-12-14

<a id="design"></a>

## 3. 🎨 Design et UX

- **Créer <samp>app-list-state</samp>** (chargement, vide, aucun résultat, erreur + *Retry*) · `#3.1` 🟠\
  Une liste en cours de chargement affiche aujourd'hui un faux état vide · [détail](#d-list-state) · 2026-12-14

- **Ajouter un service de notifications** (toast + <samp>aria-live</samp>) · `#3.2` 🟠\
  Aucune création, modification, activation ou suppression n'est confirmée · 2026-12-14

- **État *pending* sur les boutons submit** (<samp>Saving…</samp>) · `#3.3` 🟠\
  Empêche les doubles envois · 2026-12-14

- **Bouton *Retry* quand les données de référence d'un formulaire échouent** · `#3.4` 🟠\
  Article, Bike model, Bike unit affichent <samp>Loading...</samp> / un texte sans action · 2026-12-14

- **Harmoniser les textes** · `#3.5` 🟠\
  <samp> !</samp> en fin de message, titres et libellés incohérents · [détail](#d-texts) · 2026-12-14

- **Revoir la barre principale** · `#3.6` 🟠\
  Masquer Shop tant qu'il est vide, remplacer l'onglet Logout par un menu utilisateur (nom, rôle → *My profile*, *Log out*) · 2026-12-14

- **Distinguer la page 404 de « accès refusé »** · `#3.7` 🟢\
  La route <samp>\*\*</samp> mène à la même page · 2026-12-11

- **Lisibilité des tableaux** · `#3.8` 🟢\
  Badge <samp>Active</samp> / <samp>Inactive</samp> au lieu d'une case grisée, nombres à droite en <samp>tabular-nums</samp>, pagination <samp>Previous</samp> / <samp>Next</samp> + <samp>Page 2 of 5</samp> · 2026-12-14

- **Formulaire Customer en <samp>fieldset</samp>** (*Identity*, *Contact*, *Address*, *Preferences*) · `#3.9` 🟢\
  Comme le formulaire Article · 2026-12-14

- **Laisser le submit actif** · `#3.10` 🟢\
  Au clic, marquer les champs comme touchés et placer le focus sur le premier en erreur · 2026-12-14

- **Confirmer *Cancel* quand le formulaire a été modifié** · `#3.11` 🟢\
  Réutiliser <samp>confirm-dialog</samp> · 2026-12-14

- **Confirmation ou *Undo* sur la désactivation** · `#3.12` 🟢\
  Aujourd'hui immédiate, bouton rouge comme *Delete* · 2026-12-14

- **Une seule convention d'icônes enable / disable** · `#3.13` 🟢\
  <samp>matToggleOn/Off</samp> (Stock) contre <samp>matNoAccounts</samp> (Customers) · 2026-12-14

- **Regrouper les référentiels Stock sous *Settings*** · `#3.14` 🟢\
  Brands, Categories, Locations, VAT rates ; 7 onglets au même niveau aujourd'hui · 2026-12-14

- **Écran d'accueil « Today »** · `#3.15` 🟢\
  <samp>/main</samp> ouvre la liste Customers · [détail](#d-today) · 2026-12-14

- **<samp>autocomplete</samp> et <samp>inputmode="decimal"</samp>** sur les champs adaptés · `#3.16` 🟢\
  2026-12-14

- **Lien retour sur les pages d'ajout et d'édition** (<samp>← Articles</samp>) · `#3.17` 🟢\
  2026-12-14

- **Filtrer à la frappe dans les listes Stock** · `#3.18` ⚪\
  Filtrage côté client, croix dans le champ au lieu de *Search* / *Clear* · 2026-12-14

<a id="tests"></a>

## 4. 🧪 Tests

- **Tester la logique critique** · `#4.1` 🟠\
  Refresh sur 401 de l'<samp>authInterceptor</samp>, guards, mappers, pagination · 2026-12-11

- **Compléter les specs vides** · `#4.2` 🟢\
  Environ 40 specs ne testent que « should be created » · 2026-12-11

<a id="practices"></a>

## 5. ✅ Bonnes pratiques

- **Activer <samp>strictTemplates</samp>** (et <samp>strict</samp> explicite) dans <samp>tsconfig.json</samp> · `#5.1` 🟠\
  Aurait détecté le <samp>isLoading()</samp> privé des pages d'édition · 2026-12-11

- **Supprimer les <samp>console.log</samp> et centraliser la gestion d'erreur** · `#5.2` 🟠\
  <samp>ErrorHandler</samp>, service de notifications ou intercepteur · 2026-12-11

- **Retirer l'injection inutile de <samp>DatePipe</samp>** · `#5.3` 🟢\
  4 panels et <samp>app.config.ts</samp> · 2026-12-11

- **<samp>logInterceptor</samp>** · `#5.4` 🟢\
  Le brancher en dev seulement, ou le supprimer · 2026-12-11

<a id="code"></a>

## 6. 🧩 Code

- **Aligner Customers et Employees sur le modèle Stock** · `#6.1` 🟠\
  [détail](#d-modernize) · 2026-12-11

- **Activer <samp>withComponentInputBinding()</samp>** · `#6.2` 🟢\
  <samp>id</samp> des pages d'édition en <samp>input</samp> · 2026-12-11

- **Réduire la duplication du Stock** · `#6.3` 🟢\
  [détail](#d-stock-dup) · 2026-12-11

- **Typer <samp>hasAnyRoles</samp> et <samp>route.data['roles']</samp> avec <samp>UserRoles</samp>** · `#6.4` 🟢\
  Le générique et le cast <samp>as T</samp> masquent les erreurs · 2026-12-11

- **Petites anomalies de code** · `#6.5` 🟢\
  [détail](#d-small-fixes) · 2026-12-11

- **<samp>ConfirmDialog</samp> : <samp>afterRenderEffect</samp> au lieu de <samp>effect()</samp>** pour le DOM · `#6.6` 🟢\
  2026-12-11

<a id="architecture"></a>

## 7. 🏗️ Architecture

- **Ranger les fichiers** · `#7.1` 🟢\
  Casse kebab-case partout, services et pipe déplacés hors de <samp>pages/</samp>, <samp>appCore/</samp> et <samp>infrastructure/services</samp> · [détail](#d-files) · 2026-12-11

- **Une seule forme d'alias pour les imports** · `#7.2` 🟢\
  Mélange de <samp>@/app/presentation/...</samp>, <samp>@presentation/...</samp>, <samp>@mappers/...</samp> · 2026-12-11

- **Interfaces <samp>I…Repository</samp>** · `#7.3` 🟢\
  Les brancher par <samp>InjectionToken</samp>, ou les supprimer · 2026-12-11

- **Pages coquilles en <samp>loadComponent</samp>** · `#7.4` 🟢\
  <samp>CustomersPage</samp>, <samp>EmployeesPage</samp>, <samp>StockPage</samp> · 2026-12-11

- **Réorganiser le projet par fonctionnalité** (<samp>features/customers/{data, ui, pages, forms}</samp>) · `#7.5` ⚪\
  Seulement si la navigation dans le code devient pénible · 2026-12-11

<a id="tooling"></a>

## 8. 🛠️ Outillage

- **Ajouter ESLint** (<samp>@angular-eslint</samp>) · `#8.1` 🟢\
  Automatiserait une partie des points ci-dessus · 2026-12-11

- **Retirer <samp>libs/ui/\*\*</samp> de <samp>tsconfig.app.json</samp>** · `#8.2` 🟢\
  Chemin inexistant · 2026-12-11

- **Tailwind : l'adopter ou le retirer** · `#8.3` 🟢\
  Installé mais jamais importé · 2026-12-11

---

<a id="details"></a>

## 9. 📎 Détails

<a id="d-edit-pages"></a>

### 1.1 Pages d'édition Customers / Employees

[customers-edit-page.ts](src/app/presentation/pages/main/customers/customers-edit-page/customers-edit-page.ts), [employees-edit-page.ts](src/app/presentation/pages/main/employees/employees-edit-page/employees-edit-page.ts) et leurs templates :
- en cas d'erreur, `navigate` vers le segment littéral `edit/:id` → rediriger vers `../../list` ou `/error` ;
- `routeService.params.subscribe(...)` sans `takeUntilDestroyed`, avec un `subscribe` imbriqué → `withComponentInputBinding()` + `rxResource` / `httpResource` ;
- `@defer (when isLoading())` : `@defer` charge du code, pas des données ; `isLoading()` vaut `true` quand les données **sont** chargées et elle est `private` → `@if (customer(); as c) { … } @else { … }` ;
- le `@placeholder` « Please select a Customer to edit his details ! » n'a pas de sens quand on arrive par l'URL, et `Loading error !` n'offre aucune action → utiliser `app-list-state`.

<a id="d-table"></a>

### 2.1 Motif « tableau + ligne dépliable »

Utilisé par les 9 listes :
- aujourd'hui, `<tbody>` contient des `<app-…-table-row>`, un `<p>` (état vide) et un `<div class="details">` ; `<tfoot>` contient des `<input>` sans `<tr>`/`<td>` ;
- le `<tr>` porte `(click)` sans `tabindex`, `aria-expanded` ni chevron : sur mobile, les colonnes masquées ne sont accessibles qu'au clic ;
- proposition : composant ligne en `tbody[app-…-row]` (un tableau peut avoir plusieurs `<tbody>`) avec le `<tr>` principal (bouton chevron `aria-expanded` / `aria-controls`) et un `<tr>` de détails à un seul `<td colspan>` contenant un `<dl>` ;
- état vide et pagination dans un `<tr><td colspan>` ; les mixins `dt.table` / `dt.row` restent valables ;
- commencer par Brands, puis propager aux 8 autres listes.

<a id="d-list-state"></a>

### 3.1 États des écrans

- Modèle à suivre : la page « My Profile » (squelette `aria-busy`, erreur + *Retry*, état vide).
- Pendant le chargement, les tableaux affichent `There is nothing to display !` (articles) ou le message d'erreur par défaut (customers).
- Une recherche sans résultat doit dire `No article matches "xyz"` et proposer *Clear search*, au lieu du même texte qu'un stock vide.

<a id="d-texts"></a>

### 3.5 Textes

- Supprimer les ` !` : `There is nothing to display !`, `Customer details are loading !`, `Something went wrong !`, `Firstname is required !`.
- Une erreur dit quoi faire : `Customers could not be loaded. Check your connection and retry.`
- Titres : `Customers`, `New customer`, `Edit customer · Jean Dupont` (au lieu de `View Customers`, `Edit Selected Customer`, `Add Article`).
- Libellés : `First name`, `Last name`, `Zip code`, `VAT number`, sans ` : ` dans le texte (au lieu de `FirstName : `, `Lastname : `, `Zip Code : `, `VAT : `).

<a id="d-today"></a>

### 3.15 Écran d'accueil « Today »

Contrat de design complet : [revue UI, section 4](docs/ui-review-2026-12-14.md#4-à-changer-complètement).
- Uniquement des données existantes : articles actifs sous leur minimum, vélos `Reserved`, contrats qui se terminent bientôt (Admin / Manager), raccourcis.
- Hors périmètre tant que Shop n'existe pas : chiffre d'affaires, ventes, graphiques.
- Un bloc par sujet, chacun avec son squelette, son état vide et son erreur + *Retry* ; blocs masqués selon le rôle.

<a id="d-modernize"></a>

### 6.1 Aligner Customers et Employees sur le modèle Stock

- Lecture par `httpResource` / `rxResource` au lieu de `subscribe` + `signal.set`.
- `linkedSignal` dans les panels d'édition au lieu de copier l'input dans `ngOnInit`.
- Erreurs via `api-error-utility` au lieu du message en dur.
- Erreur passée au panel en `input` au lieu d'un appel `viewChild` (`handleDisplayErrorMessage()`).

<a id="d-stock-dup"></a>

### 6.3 Duplication du Stock

- 7 pages liste de 130 à 235 lignes répètent `keywords`, `pageNumber`, `filtered`, `paged`, `totalPages` → `createClientPagination(source, pageSize, filterFn)`.
- 8 services implémentent la même interface CRUD → classe de base `StockCrudService<TRes, TAdd, TUpd>(baseUrl)`.
- Mappers `@Service()` sans état → fonctions pures exportées (`toStockBrand(dto)`).

<a id="d-small-fixes"></a>

### 6.5 Petites anomalies de code

- URLs écrites `` `/${"api/Customer/GetAsync"}` `` (interpolation inutile).
- Virgules entre les `apply(...)` dans les schémas de formulaire (opérateur virgule).
- `var` dans `DateUtilityService`.
- Code commenté (`baseUrl`, route `**` dans `main.routes.ts`).

<a id="d-files"></a>

### 7.1 Organisation des fichiers

- Casse : guards en PascalCase (`AuthGuard.ts`, `RoleGuards.ts`), dossiers `domain/Customers|Stock|Shared`, DTO et FormData en camelCase (`customerAddDto.ts`) → `auth-guard.ts`, `domain/customers/`, `customer-add-dto.ts`.
- Pipe de présentation dans `appCore/pipes/` → `presentation/pipes/`.
- Services de permissions dans `infrastructure/services` alors qu'ils ne font aucun appel HTTP → `core/auth` ou la fonctionnalité concernée.
- `stock-display-settings.ts` et `stock-reference-data-loader.ts` sont des services rangés dans `pages/`.
