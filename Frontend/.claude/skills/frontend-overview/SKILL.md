---
name: frontend-overview
description: Vue d'ensemble stable du frontend Angular BikeShopManager (architecture en couches, conventions de code, patterns services/mappers/formulaires signals/composants, rôles, styles, commandes). À charger avant de planifier ou d'implémenter une fonctionnalité du frontend, en particulier la gestion du stock (/main/stock).
---

# BikeShopManager : Frontend (vue d'ensemble)

Client Angular de l'API REST BikeShopManager (gestion d'un magasin de vélos). Les fonctionnalités Clients et Employés sont terminées et servent de **référence** pour toute nouvelle fonctionnalité. Stock (`/main/stock`) et Shop (`/main/shop`) sont des squelettes (`DisplayStock`, `DisplayShop`).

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
  components/main/<feature>/ composants de la fonctionnalité + pages/ + <feature>.routes.ts
  components/shared/         form-text-input, form-number-input, form-date-input, form-checkbox-input, form-select-input, error-handler-page
  forms/models/<feature>/    add<Entity>FormData.ts, update<Entity>FormData.ts
  forms/validations/         <entity>ValidationSchema.ts
  mappers/<feature>/         <entity>-dto-mapper.ts, <entity>-form-dto-mapper.ts
  directives/, styles/
```

Alias (`tsconfig.json`) : `@/*` → `src/*`, `@appCore/*`, `@domain/*`, `@infrastructure/*`, `@presentation/*`, `@components/*`, `@directives/*`, `@forms/*`, `@mappers/*`, `@styles/*`. Le code existant utilise surtout `@/app/...` et `@presentation/...`.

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
- Schémas réutilisables dans `forms/validations/*ValidationSchema.ts` : `schema<T>((path) => { required(...), minLength(...), maxLength(...), pattern(...) })`, avec constantes de longueurs alignées sur le backend.
- Composants partagés : `FormTextInput` (`type`: text|email|password), `FormNumberInput` (`FieldTree<number>`), `FormDateInput`, `FormCheckboxInput`, `FormSelectInput` (options `string[]`, **valeur = index + 1**, donc suppose des ids contigus à partir de 1 ; à adapter pour des listes id/libellé réelles).

### Composants d'une fonctionnalité (Customers)

| Composant | Rôle |
| --- | --- |
| `pages/customers-page` | Conteneur routé : sous-nav (`List`, `Add`) + `<router-outlet>` |
| `pages/customers-list-page` | Smart : appelle le service, signaux de pagination (`pageNumber`, `totalPages`, `hasNextPage`…, `pageSize` constant), recherche, enable/disable, navigation vers `../edit/:id` |
| `customers-table` | Présentation : `input.required` des données, en-têtes, `@for … @empty`, pagination `<`/`>` en `tfoot`, relaie les events |
| `customer-table-row` | Ligne + panneau de détails dépliable, boutons d'action `ng-icon` (`provideIcons` dans `providers`) |
| `customer-search-input` | Champ + `Search`/`Clear`, émet `onSearchCustomers` / `onClearSearchCustomers` |
| `pages/customers-add-page` + `customer-add-panel` | Formulaire d'ajout (le panel appelle directement le service) |
| `pages/customers-edit-page` + `customer-edit-panel` | La page charge via `:id`, `@defer (when …)` ; le panel émet `{id, obj: UpdateDto}`, la page appelle le service |

Routes : `main.routes.ts` déclare `{ path: 'customers', component: CustomersPage, loadChildren: () => import('…/customers.routes').then(m => m.routes) }` ; le fichier enfant déclare `list`, `add`, `edit/:id`, et `''` → `list`.

## Authentification et rôles

- `AuthService` : signaux `AccessToken`, `IsAuthenticated`, `Role`, `AuthUserId` ; `hasAnyRoles<T>(roles)`. Token en mémoire, refresh au démarrage (`provideAppInitializer`).
- Rôles : `UserRoles` = `Admin`, `Manager`, `Seller`, `Mechanic`.
- Protection d'une route : `canActivate: [RoleGuard], data: { roles: ['Admin', 'Manager'] }` (redirige vers `/error` sinon).
- Masquer un lien selon le rôle (voir `employees-page`) : exposer `protected UserRolesEnum = UserRoles` et `hasAnyRoles(roles)` qui délègue à `authService`, puis `@if (hasAnyRoles([UserRolesEnum.Admin])) { … }`.

## Styles

- Global : `presentation/styles/styles.scss` (reset + police `Radio Canada`). `stylePreprocessorOptions.includePaths` permet `@use 'variables' as var;` dans tout composant.
- Variables (`_variables.scss`) : `$primary-background-color`, `$primary-text-color`, `$selected-text-color`, `$selected-background-color`, `$hover-background-color`, `$primary-error-color`, `$error-font-size`, etc.
- Tableaux : `display: grid` sur `tr` avec `grid-template-columns` identiques entre `thead` et la ligne ; boutons d'action 30×30 colorés en `oklch` (`.edit`, `.enable`, `.disable`).
- **Budget de build** : `anyComponentStyle` avertissement à 4 kB, erreur à 8 kB par composant. Factoriser les styles communs si un composant grossit.

## Pièges connus

- `RoleService.getRoleById` appelle `api/Role/GetAsync/{id}` alors que l'API expose `api/Role/GetByIdAsync/{id}`.
- Les contrôleurs Stock n'ont pas les mêmes conventions que Customer/Employee (`GetByIdAsync`, `GetByNameAsync`, pas de pagination) : voir [references/stock-api.md](references/stock-api.md).
- Plusieurs `.spec.ts` importent des noms de classes obsolètes (`DisplayCustomers`, `CustomerFormRow`, `CustomersPage` dans le spec de l'edit page, `./display-employees`…) : `ng test` ne compile pas tant qu'ils ne sont pas corrigés. Le build applicatif, lui, passe.
- `FormSelectInput` mappe la valeur sur l'index + 1, pas sur un id réel.
- Entités Stock dans `domain/Stock/` (fichiers kebab-case préfixés `stock-` : `stock-article.ts`, `stock-bike-model.ts`…, interfaces étendant `StockEntityBase` → `EntityBase` de `Shared/entity-base.ts`), **toutes préfixées `Stock`** (`StockArticle`, `StockBikeModel`, `StockBikeUnit`, `StockBrand`, `StockCategory`, `StockImage`, `StockLocation`, `StockVatRate`). Décision de l'utilisateur : le préfixe évite la collision avec les types globaux du DOM `Location` et `Image` ; pas de `namespace` ni de barrel.
