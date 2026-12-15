---
name: frontend-overview
description: Vue d'ensemble stable du frontend Angular BikeShopManager (architecture en couches, conventions de code, patterns services/mappers/formulaires signals/composants, rôles, styles, commandes). À charger avant de planifier ou d'implémenter une fonctionnalité du frontend, en particulier la gestion du stock (/main/stock).
---

# BikeShopManager : Frontend (vue d'ensemble)

Client Angular de l'API REST BikeShopManager (gestion d'un magasin de vélos). Les fonctionnalités Clients et Employés sont terminées et servent de **référence** pour toute nouvelle fonctionnalité. Stock (`/main/stock`) et Shop (`/main/shop`) sont des squelettes (`StockPage`, `ShopPage`).

Pour le contrat de l'API Stock, voir [references/stock-api.md](references/stock-api.md).

## Stack

- Angular **22** (standalone, signals, nouveau control flow `@if/@for/@defer`), TypeScript 6, RxJS 7.8
- Formulaires : **Signal Forms** (`@angular/forms/signals`), pas de Reactive Forms
- Styles : **SCSS par composant**. Tailwind 4 est installé (PostCSS) mais **n'est pas importé** dans `styles.scss` : il n'est pas utilisé en pratique
- Icônes : `@ng-icons/core` + `@ng-icons/material-icons/baseline`
- Tests : Vitest + jsdom via `ng test` (builder `@angular/build:unit-test`)
- Pas de dépôt git dans `/workspaces/frontend`

## Commandes

| But | Commande |
| --- | --- |
| Vérifier que tout compile | `npx ng build --configuration development` |
| Tests (une fois) | `npx ng test --watch=false` |
| Serveur de dev | `npm start` (port 4200, publié sur l'hôte en 8080) |

Le proxy `src/proxy.conf.json` envoie `/api` vers `https://bikeshopmanager-api:7105` (réseau Docker). Le contrat OpenAPI est lisible depuis le conteneur :
`curl -sk https://bikeshopmanager-api:7105/openapi/v1.json`. Il décrit les DTOs d'entrée, **pas les DTOs de retour** (réponses sans schéma).

## Architecture (`src/app`)

```
appCore/
  abstraction/repositories/  i<entity>-repository.ts  → interface I<Entity>Repository
  dtos/<entity>/             <entity>AddDto.ts, <entity>UpdateDto.ts, <entity>ReturnDto.ts (camelCase)
  dtos/shared/               pageResponseDto.ts (PageResponseDto<T>)
  enum/                      role-enum.ts (UserRoles)
  pipes/                     empty-string-placeholder-pipe.ts ('-' si vide)
domain/                      modèles métier (interfaces), un sous-dossier par domaine :
  Customers/customer.ts, Employees/employee.ts, Roles/role.ts, Shared/ (user.ts, entity-base.ts), Stock/*.ts
infrastructure/
  services/                  <entity>-service.ts : appels HTTP, implémente I<Entity>Repository
  guards/                    AuthGuard, LoginGuard, RoleGuard (RoleGuards.ts)
  interceptors/              authInterceptor (Bearer + refresh sur 401), logInterceptor (non branché)
  utilities/                 date-utility-service.ts
presentation/
  pages/                     composants ROUTÉS (déclarés dans un *.routes.ts), arborescence = URL :
    auth/login-page/, error/error-handler-page/
    main/main-page/, main/main.routes.ts
    main/<feature>/          <feature>-page (coquille sous-nav + router-outlet), <feature>-list|add|edit-page, <feature>.routes.ts
                             (customers, employees, stock/stock-page, shop/shop-page)
  components/                composants NON routés (inputs/outputs), par domaine, sans niveau main :
    auth/login-panel/, customers/, employees/, stock/, shop/ (panels, tables, lignes, search inputs)
    shared/                  form-text-input, form-number-input, form-date-input, form-checkbox-input, form-select-input
  forms/models/<feature>/    add<Entity>FormData.ts, update<Entity>FormData.ts
  forms/validations/<feature>/  <entity>ValidationSchema.ts (auth, customers, employees, users = partagé, stock)
  mappers/<feature>/         <entity>-dto-mapper.ts, <entity>-form-dto-mapper.ts
  directives/, styles/
```

Alias (`tsconfig.json`) : `@/*` → `src/*`, `@appCore/*`, `@domain/*`, `@infrastructure/*`, `@presentation/*`, `@components/*`, `@pages/*`, `@directives/*`, `@forms/*`, `@mappers/*`, `@styles/*`. Imports de composants/pages : `@components/<domaine>/<nom>/<nom>` et `@pages/...` ; le reste du code utilise surtout `@/app/...`.

Règle de tri : un composant déclaré dans un fichier de routes va dans `pages/` (suffixe `-page`, y compris les coquilles) ; tout le reste dans `components/`.

Flux de données : **API → ReturnDto → (DtoMapper) → modèle domain → composants** ; **formulaire → FormData → (FormDtoMapper) → Add/UpdateDto → service → API**.

## Conventions de nommage et de code

- Fichiers en kebab-case pour composants/services/mappers (`customer-service.ts`), camelCase pour DTOs/FormData/schémas (`customerAddDto.ts`).
- Composants : 4 fichiers séparés `.ts/.html/.scss/.spec.ts`, `templateUrl` + `styleUrl`, sélecteur `app-…`, **classe sans suffixe `Component`** (`CustomersTable`, `CustomerAddPanel`). Standalone avec `imports: [...]`.
- Services, mappers, utilitaires : décorateur **`@Service()`** de `@angular/core` (Angular 22), pas `@Injectable`.
- Injection par `inject()` dans les champs (`protected readonly x = inject(X)`). Exception héritée : `constructor(public datepipe: DatePipe)` dans les panels.
- État local en `signal()` / `computed()` ; entrées `input()` / `input.required()` ; sorties `output()` ; `viewChild()` / `viewChildren()`.
- Sorties nommées **`on<Action><Entity>Event`** (`onEditCustomerEvent`), gestionnaires **`handle<Action><Entity>`** (`handleEditCustomer`).
- Abonnements : `.pipe(takeUntilDestroyed(this.destroyRef))` avec `DestroyRef` injecté.
- Erreurs : `console.error` + signal `displayErrorMessage` affichant `'Something went wrong !'`.
- Libellés et messages UI en **anglais** (`'View Customers'`, `"Firstname is required !"`).
- Prettier : `printWidth: 100`, `singleQuote: true` ; indentation 2 espaces (le code existant n'est pas toujours conforme).

## Patterns de référence (copier depuis Customers)

### Service HTTP (`infrastructure/services/customer-service.ts`)

```ts
@Service()
export class CustomerService implements ICustomerRepository {
  readonly http = inject(HttpClient);
  public getCustomerById(id: number): Observable<CustomerReturnDto> {
    const url: string = `/${"api/Customer/GetAsync"}/${id}`;
    return this.http.get<CustomerReturnDto>(url);
  }
  public addCustomer(dto: CustomerAddDto): Observable<number> { /* post<number> : renvoie l'id */ }
  public updateCustomer(id: number, dto: CustomerUpdateDto): Observable<HttpResponse<Object>> {
    return this.http.put(url, dto, { observe: 'response' });
  }
  public disableCustomer(id: number): Observable<HttpResponse<Object>> {
    return this.http.patch(url, null, { observe: 'response' });
  }
}
```

URL relatives `/api/<Controller>/<Action>Async`. Ajout → `post<number>` (id créé). Update/Enable/Disable → `{ observe: 'response' }` typé `HttpResponse<Object>`. Pagination : `?keywords=…&pageNumber=…&pageSize=…` → `PageResponseDto<T>` (`data, pageNumber, pageSize, totalPages, totalRecords, hasNextPage, hasPreviousPage`).

### Interface repository (`appCore/abstraction/repositories/icustomer-repository.ts`)
Une méthode par endpoint, mêmes signatures que le service.

### Mappers (`presentation/mappers/customers/`)
- `CustomerDtoMapper` : `ToCustomerEntity(dto)`, `ToCustomerEntities(dtos)` ; les dates string sont converties en `new Date(...)`.
- `CustomerFormDtoMapper` : `ToCustomerAddDto(formData)`, `ToCustomerUpdateDto(formData)` ; `"" → null` pour les champs optionnels, dates en `toISOString().substring(0,10)`.

### Formulaires Signal Forms (`customer-add-panel.ts`)

```ts
private readonly INITIAL_MODEL = { firstName: '', /* … */, birthDate: null };
protected customerModel = signal<AddCustomerFormData>({ ...this.INITIAL_MODEL });
protected customerForm = form(this.customerModel, (p) => {
  apply(p.firstName, firstnameValidationSchema);
  validate(p.contractEndAt, ({ value, valueOf }) => /* règle croisée */ undefined);
}, {
  submission: { action: async (model) => {
    this.service.add(this.formDtoMapper.ToXAddDto(model().value()))
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({ next: () => { model().reset({ ...this.INITIAL_MODEL });
                                 this.routerService.navigate(['..', 'list'], { relativeTo: this.routeService }); },
                   error: () => this.displayErrorMessage.set(true) });
  } }
});
```

Template : `<form [formRoot]="customerForm">` + composants partagés `<app-form-text-input label="…" id="…" [field]="customerForm.x" [fieldState]="customerForm.x()"/>` ; submit `[disabled]="customerForm().invalid()"`.
- Schémas réutilisables dans `forms/validations/<feature>/*ValidationSchema.ts` : `schema<T>((path) => { required(...), minLength(...), maxLength(...), pattern(...) })`, avec constantes de longueurs alignées sur le backend.
- Champs requis : les inputs partagés (text, number, select, date) affichent un astérisque rouge entre le libellé et le champ quand `fieldState().required()` est vrai, c.-à-d. dès qu'une règle `required(...)` s'applique (rien à faire dans les formulaires). Mise en page commune : `styles/forms/_form-field.scss`.
- Composants partagés : `FormTextInput` (`type`: text|email|password), `FormNumberInput` (`FieldTree<number>` ou `FieldTree<number | null>` : un champ vidé écrit `null` ; `step` = indication UI, `FormRoot` met `novalidate`), `FormDateInput`, `FormCheckboxInput`, `FormSelectInput<T>` (`[options]` = `SelectOption<T>[]` = `{ value, label }` de `forms/models/shared/selectOption.ts`, la vraie valeur est écrite dans le champ ; `[emptyOption]` facultatif affiché en premier, ex. `{ value: null, label: 'None' }`).

### Composants d'une fonctionnalité (Customers)

| Composant | Rôle |
| --- | --- |
| `pages/main/customers/customers-page` | Conteneur routé : sous-nav (`List`, `Add`) + `<router-outlet>` |
| `pages/main/customers/customers-list-page` | Smart : appelle le service, signaux de pagination (`pageNumber`, `totalPages`, `hasNextPage`…, `pageSize` constant), recherche, enable/disable, navigation vers `../edit/:id` |
| `customers-table` | Présentation : `input.required` des données, en-têtes, `@for … @empty`, pagination `<`/`>` en `tfoot`, relaie les events |
| `customer-table-row` | Ligne + panneau de détails dépliable, boutons d'action `ng-icon` (`provideIcons` dans `providers`) |
| `customer-search-input` | Champ + `Search`/`Clear`, émet `onSearchCustomers` / `onClearSearchCustomers` |
| `pages/main/customers/customers-add-page` + `components/customers/customer-add-panel` | Formulaire d'ajout (le panel appelle directement le service) |
| `pages/main/customers/customers-edit-page` + `components/customers/customer-edit-panel` | La page charge via `:id`, `@defer (when …)` ; le panel émet `{id, obj: UpdateDto}`, la page appelle le service |

Routes : `main.routes.ts` déclare `{ path: 'customers', component: CustomersPage, loadChildren: () => import('…/customers.routes').then(m => m.routes) }` ; le fichier enfant déclare `list`, `add`, `edit/:id`, et `''` → `list`.

### Écrans Stock (gabarit : Brands, à répliquer pour chaque ressource)

- Routes : `pages/main/stock/stock.routes.ts` charge `<resources>/stock-<resources>.routes.ts` (`''` = liste avec bouton `+ Add`, `add`, `edit/:id`), **pas de 3ᵉ barre de nav**. Rôles (mêmes règles appliquées par l'API, `[Authorize]`) : constantes + service `StockPermissions` (`canAccessReferenceData`, `canWrite`, `canDelete`) dans `infrastructure/services/stock/stock-permissions-service.ts`. Lecture : tous ; add / edit / enable-disable : `STOCK_WRITE_ROLES` (Admin, Manager, Seller) ; delete : `STOCK_DELETE_ROLES` (Admin) ; Brands, Categories, Locations, VAT rates : `STOCK_REFERENCE_DATA_ROLES` (pas de Mechanic). `RoleGuard` sur les routes `add` / `edit/:id` de chaque ressource et sur les 4 référentiels ; lien « + Add » **masqué** sans `canWrite` ; boutons d'action des lignes **toujours affichés**, désactivés si le rôle les refuse, info-bulle = `permissions.writeDeniedReason()` / `deleteDeniedReason()` (prioritaire) sinon la raison liée à l'état (vendu, enfants, unités, inactif), sinon le nom de l'action. Tests : `provideTestAuthRole(role)` (`testing/test-auth.ts`) dans les specs des lignes / tables.
- Pages : `pages/main/stock/<resources>/stock-<resources>-{list,add,edit}-page`. Composants : `components/stock/<resources>/stock-<resources>-table`, `stock-<resource>-table-row`, `stock-<resource>-{add,edit}-panel`.
- Les panels **n'appellent pas le service** : ils émettent `on{Add,Update}Stock<Resource>Event` ; la page appelle le service puis `panel.handleDisplayErrorMessage()` en cas d'erreur.
- Liste : l'API renvoie tout → recherche (nom, `includes` insensible à la casse) et pagination (`pageSize` 10) **côté client** via `computed`. Suppression : `components/shared/confirm-dialog` (`<dialog>` natif ; la page tient `<resource>ToDelete = signal<T | null>`, `[isOpen]="x() !== null"`, `onConfirmEvent`/`onCancelEvent`, `[danger]="true"`) puis `delete` ; **jamais `window.confirm()`** (refusé par l'utilisateur), message dédié si 409 (supposé : ressource référencée, non vérifié).
- Erreurs (`infrastructure/utilities/api-error-utility.ts`) : suppression → `getDeleteErrorMessage(error, nom)` (409 `InUse` → « cannot be deleted : it is still used by 1 categories… ») ; add/edit → `isAlreadyExistsError` sinon `getSaveErrorMessage(error)` (messages du 400/422). Erreur sans traitement particulier → `getErrorMessage(error)` : un 403 (rôle refusé par l'API) donne `'You are not allowed to do this action !'` (`FORBIDDEN_ERROR_MESSAGE`), sinon `'Something went wrong !'`. `getSaveErrorMessage` et `getDeleteErrorMessage` gèrent aussi le 403. `panel.handleDisplayErrorMessage(message?)` affiche un message précis (défaut `'Something went wrong !'`) ; les pages add/edit traduisent `isAlreadyExistsError(error)` en `A <resource> named "x" already exists !` / `Another <resource> is already named "x" !`.
- Composant partagé `components/shared/search-input` (`onSearchEvent`, `onClearSearchEvent`).
- Styles partagés (`presentation/styles/`) : `tables/_data-table.scss` (`dt.table($rowSelector, $columns)`, `dt.row($columns)`), `forms/_form-panel.scss` (`fp.form-panel`, `<form class="form-panel">`), `layout/_stock-list-page.scss` ; colonnes de grille dans `components/stock/<resources>/_stock-<resources>-columns.scss`.
- Ressources « produit » (Article, puis BikeModel) : `pages/main/stock/stock-reference-data-loader.ts` (`StockReferenceDataLoader.loadProductReferenceData()` → brands, categories, vatRates en entités) ; la page construit des `Map` id → libellé pour le tableau. Champs du formulaire factorisés dans `stock-article-form-fields` (reçoit le `FieldTree`), les panels gardent `[formRoot]` et les boutons. Selects requis : `emptyOption` à `value: 0` (refusé par `stockRequiredIdValidationSchema`). Ligne dépliable (détails), enable/disable (`matToggleOn/Off`), édition désactivée si inactif (comme Customers), stock en rouge si `availableQuantity <= minQuantity`.
- Masquer les prix d'achat (écran montré à un client) : `pages/main/stock/stock-display-settings.ts` (`StockDisplaySettings.showPurchasePrices`, signal persisté en `localStorage` clé `stock.showPurchasePrices`). Listes Articles et Bike models : bouton « Hide/Show purchase prices » (style `.toolbar` / `.toggle-purchase` dans `_stock-list-page.scss`) + colonnes « Purchase price » / « VAT » avant « Sale price » ; table et ligne reçoivent `showPurchasePrices` et basculent la grille via `:host(.show-purchase-prices)` (`$columns-with-purchase`). Le prix d'achat n'est plus dans les détails dépliables.
- BikeModels : même structure qu'Articles (`stock-bike-model-form-fields`, catégories du domaine Bike, colonnes Name + Model séparées, pas de quantités) ; la liste charge aussi les BikeUnits pour une colonne Units et désactive Delete si le modèle a des unités. Message de doublon basé sur l'EAN (`getEanAlreadyExistsMessage`, idem Articles).
- BikeUnits : `StockReferenceDataLoader.loadBikeUnitReferenceData()` (bikeModels, brands, locations). Formulaire : modèles **actifs** seulement (+ le modèle actuel en édition, marqué « (inactive) »), libellé « Marque Nom Modèle » (`getStockBikeModelLabel`), statut par défaut `InStock`. Liste : filtres statut (boutons avec compteurs) et emplacement (select) + recherche n° de série / modèle, badge de statut coloré. Edit et Delete désactivés pour une unité `Sold`, Delete seul désactivé pour `Reserved` (repasser en `InStock` d'abord) (boutons seulement côté frontend : l'URL `edit/:id` reste accessible).
- Images : **pas d'écran ni de route** ; gérées dans les détails dépliables des lignes Articles et Bike models (liens externes uniquement, pas d'upload). `components/stock/images/stock-image-gallery` (vignettes cliquables, « Image unavailable » si le lien ne charge pas, `+ Add image`, Edit, Delete via `confirm-dialog`) **appelle lui-même `StockImageService`** (exception : imbriqué dans une ligne, il affiche ses erreurs sur place) puis émet `onStockImagesChangedEvent`, relayé par la ligne et la table jusqu'à la page, qui recharge les images. `stock-image-form-panel` (nom, URL, aperçu ; `owner` `StockImageOwner` fixé, `image` null = ajout). La page charge toutes les images (`GetAsync`) et les groupe par produit (`imagesByArticle` / `imagesByBikeModel`). SQL : aucune unicité, pas de maximum, un seul propriétaire. Un produit qui a des images ne peut pas être supprimé (409 InUse) : Delete désactivé, info-bulle `Delete its N image(s) first` (`deleteBlockedReason` des lignes ; BikeModel : les unités passent avant).
- Fixtures de test : `TEST_STOCK_<RESOURCE>` dans `testing/test-fixtures.ts`.

## Authentification et rôles

- `AuthService` : signaux `AccessToken`, `IsAuthenticated`, `Role`, `AuthUserId` ; `hasAnyRoles<T>(roles)`. Token en mémoire, refresh au démarrage (`provideAppInitializer`).
- Rôles : `UserRoles` = `Admin`, `Manager`, `Seller`, `Mechanic`.
- Protection d'une route : `canActivate: [RoleGuard], data: { roles: ['Admin', 'Manager'] }` (redirige vers `/error` sinon).
- Permissions par écran (même modèle que `StockPermissions`, règles confirmées par l'utilisateur = celles de l'API) : `CustomerPermissions` (`infrastructure/services/customers/customer-permissions-service.ts` : lecture tous, `CUSTOMER_WRITE_ROLES` = Admin/Manager/Seller pour add/edit/enable-disable) et `EmployeePermissions` (`…/employees/employee-permissions-service.ts` : `EMPLOYEE_READ_ROLES` et `EMPLOYEE_WRITE_ROLES` = Admin/Manager, tous les endpoints `/api/Employee` ; « My Profile » passe par `/api/AuthUser`, ouvert à tous). Constantes utilisées par le `RoleGuard` des routes ET par les écrans : lien « + Add » masqué sans `canWrite`, boutons des lignes désactivés avec info-bulle (`writeDeniedReason()` prioritaire). Message commun : `getRoleDeniedReason(roles)` dans `infrastructure/utilities/role-permission-utility.ts`.
- Masquer un lien selon le rôle : passer par le service de permissions de l'écran (`permissions.canRead()` dans `employees-page`).

## Styles

- Global : `presentation/styles/styles.scss` (reset, police Sora via `global/fonts.scss`, `:root` avec les tailles de texte). `global/reset.scss` ne doit jamais être modifié. `stylePreprocessorOptions.includePaths` permet `@use 'tokens/colors' as c;` etc. dans tout composant. Sous-dossiers : `tokens/` (colors, typography, spacing, sizes, breakpoints), `global/` (reset, fonts), `shared/` (buttons, messages), `forms/` (form-controls, form-field, form-panel), `tables/` (data-table), `layout/` (sub-nav, list-page-header, stock-list-page), `features/` (stock-bike-unit-status).
- **Aucune valeur en dur** dans les composants : couleurs, tailles/graisses de texte, espacements, arrondis et ombres passent par les fichiers de variables :
  - `_colors.scss` (`c.`) : palette **Cobalt** (choisie par l'utilisateur pour son contraste : bleu cobalt, orange brûlé, neutres chauds) puis couleurs sémantiques (`$color-text|-muted|-soft|-inverse`, `$color-background`, `$color-surface|-alt`, `$color-border|-control`, `$color-primary|-hover|-tint`, `$color-accent`, `$color-success|warning|danger` + `-hover`, `$color-error`, `$color-nav*`, `$color-table-header`…). Les composants n'utilisent que les sémantiques.
  - `_typography.scss` (`t.`) : `$font-family-primary`, `$font-weight-*`, `$line-height-body|heading`, `$text-xs|sm|base|lg|xl` (= `var(--text-*)`, paliers par breakpoint définis dans la map `$font-sizes`).
  - `_spacing.scss` (`s.`) : `$space-2xs…xl`, `$radius-sm|md|lg|pill`, `$border-width`, `$focus-ring-width|offset`.
  - `_sizes.scss` (`sz.`) : largeur max du contenu, des formulaires, des dialogues, colonne de libellé, cible tactile 44px / bouton d'action 32px (dès `lg`), images.
- **Flat design** : aplats de couleur, pas de dégradé ni d'ombre portée (séparation par bordures/couleurs). Focus clavier global via `:focus-visible` dans `styles.scss`. Contraste WCAG AA obligatoire (4.5:1 texte, 3:1 bordures de champs/éléments d'interface).
  - `_breakpoints.scss` (`bp.`) : `sm 576 / md 768 / nav 800 / lg 1024 / xl 1280 / 2xl 1536`, mixin `bp.up(md) { … }`. **Mobile first** : style de base = mobile, media queries `min-width` uniquement.
  - Menus de navigation (barre principale `variant="bar"`, onglets Customers/Employees/Stock) : composant `components/shared/nav-menu` (`<app-nav-menu label="Stock">` + liens projetés). Menu hamburger vertical **jusqu’à 799px** (tablettes comprises ; les 7 onglets Stock occupent ~778px), liens en ligne à partir du breakpoint dédié `nav: 800px` (`bp.up(nav)`). Le composant gère le bouton, le fond et la disposition ; en `variant="tabs"`, il se **masque s'il contient moins de 2 liens `routerLink`** (compte dynamique via `contentChildren`, `@if` compris) ; le parent garde le style des `a` (`_sub-nav.scss`, `main-page.scss`).
- Contrôles natifs : `forms/_form-controls.scss` (inclus par `styles.scss`) style tous les `button`, `input`, `select`, `textarea`, `a` dans `@layer base` → un style de composant gagne toujours, quelle que soit sa spécificité. `<input type=submit>`/`<button>` = bouton plein primaire, `<input type=button|reset>` = bouton contour. Pour une autre variante : `@use 'shared/buttons' as btn;` puis `@include btn.filled($bg, $hover)` ou `btn.outlined`.
- Mixins partagés : `tables/_data-table.scss` (`table`, `row`, `row-details`, `action-buttons`), `_form-panel.scss` (`form-panel`, `fieldset-groups`), `_form-field.scss`, `_messages.scss` (`error-message($toggleable)`, `hint`), `_sub-nav.scss` (onglets des pages Stock/Customers/Employees), `_list-page-header.scss` (`.title` + `.add-button` « + Add » des pages liste Stock/Customers/Employees ; plus de lien Add dans les sous-menus), `_stock-list-page.scss` (l'inclut), `_stock-bike-unit-status.scss`.
- Tableaux : `display: grid` sur `tr` avec `$columns` défini dans un `_xxx-columns.scss` à côté des composants, partagé entre le tableau et la ligne.
- **Budget de build** : `anyComponentStyle` avertissement à 4 kB, erreur à 8 kB par composant (configuration `production` seulement : `ng serve` n'est pas concerné). Factoriser les styles communs si un composant grossit.
  - **Prévenir l'utilisateur dès qu'un fichier de style de composant dépasse 7 kB** : après un `ng build` (production), lire les avertissements de budget et signaler tout fichier au-delà de 7 kB, avec sa taille. Décision de l'utilisateur (2026-12-14) : laisser le problème de côté tant que le seuil n'est pas atteint. Au 2026-12-14 : `stock-article-table-row.scss` 6,61 kB, `stock-bike-model-table-row.scss` 7,11 kB ; mesures et pistes dans la tâche « Alléger le CSS des lignes Articles et Modèles de vélo » du backlog (`docs/todo-details.md#d-style-budget`).

## Pièges connus

- `RoleService.getRoleById` appelle `api/Role/GetAsync/{id}` alors que l'API expose `api/Role/GetByIdAsync/{id}`.
- Les contrôleurs Stock n'ont pas les mêmes conventions que Customer/Employee (`GetByIdAsync`, `GetByNameAsync`, pas de pagination) : voir [references/stock-api.md](references/stock-api.md).
- Entités Stock dans `domain/Stock/` (fichiers kebab-case préfixés `stock-` : `stock-article.ts`, `stock-bike-model.ts`…, interfaces étendant `StockEntityBase` → `EntityBase` de `Shared/entity-base.ts`), **toutes préfixées `Stock`** (`StockArticle`, `StockBikeModel`, `StockBikeUnit`, `StockBrand`, `StockCategory`, `StockImage`, `StockLocation`, `StockVatRate`). Décision de l'utilisateur : le préfixe évite la collision avec les types globaux du DOM `Location` et `Image` ; pas de `namespace` ni de barrel.
