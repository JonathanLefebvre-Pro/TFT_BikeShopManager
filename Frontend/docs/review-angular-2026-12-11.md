# Analyse du frontend BikeShopManager (Angular 22) : 11/12/2026

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📜 [Changelog](todo-changelog.md) | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-ui-checklist.md) | 📍 [**Reviews**](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 3 · 🟠 16 · 🟢 29 · ⚪ 2</sub> | <sub>10 tâches détaillées</sub> | <sub>8 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Revue de l'organisation des fichiers, du code et des design patterns, faite à partir des recommandations de la skill `angular-developer`. Aucun fichier n'a été modifié pendant cette analyse.

**État au moment de l'analyse :** `ng build` passe sans erreur et `ng test` aussi (125 fichiers, 225 tests).

## 1. Points forts

- **Une stack moderne et appliquée partout.** Composants standalone, `input()`, `output()` et `viewChild()` en signaux, `inject()`, `@Service()`, nouveau control flow (aucun `*ngIf` ni `ngClass`), Signal Forms, guards et intercepteurs fonctionnels, lazy loading par fonctionnalité.
- **Une architecture en couches claire.** Le flux est explicite : DTO → mapper → modèle domain → composant. Des alias de chemins existent (`@components`, `@pages`…) et la règle « routé = `pages/`, sinon `components/` » est respectée.
- **Un nommage cohérent avec le style Angular v20+.** Pas de suffixe `Component` ni `.component.ts`.
- **Des styles structurés.** Tokens SCSS, mixins partagés, approche mobile first, `@layer base`.
- **Un module Stock plus abouti que Customers/Employees.** Erreurs typées (`api-error-utility`), permissions centralisées, `ConfirmDialog` natif, pagination client en `computed`.

## 2. Bugs et risques concrets (priorité haute)

| # | Problème | Où | Recommandation |
|---|---|---|---|
| 1 | Navigation vers le segment littéral `edit/:id` en cas d'erreur de chargement : l'URL produite est fausse | [customers-edit-page.ts:40](../src/app/presentation/pages/main/customers/customers-edit-page/customers-edit-page.ts#L40), [employees-edit-page.ts:59](../src/app/presentation/pages/main/employees/employees-edit-page/employees-edit-page.ts#L59) | Rediriger vers `../../list` ou vers `/error` |
| 2 | `routeService.params.subscribe(...)` sans `takeUntilDestroyed`, avec un `subscribe` imbriqué | mêmes fichiers, lignes 28 et 49 | Utiliser `withComponentInputBinding()` avec `id = input.required({ transform: numberAttribute })`, puis `rxResource` ou `httpResource` |
| 3 | `@defer (when isLoading())` sert d'état de chargement de données. `@defer` est fait pour le chargement paresseux de code, pas pour ça. En plus, `isLoading()` renvoie `true` quand les données sont chargées (nom inversé) et elle est `private` alors que le template l'utilise | [customers-edit-page.html](../src/app/presentation/pages/main/customers/customers-edit-page/customers-edit-page.html), [employees-edit-page.html](../src/app/presentation/pages/main/employees/employees-edit-page/employees-edit-page.html) | Remplacer par `@if (customer(); as c) { … } @else { … }`, ou par `resource.isLoading()` et `.error()` |
| 4 | `keywords=${keywords}` n'est pas encodé et envoie la chaîne `"null"` quand `keywords` vaut `null` | [customer-service.ts](../src/app/infrastructure/services/customers/customer-service.ts) (à vérifier aussi dans employee-service) | Utiliser `HttpParams` ou l'option `{ params: {...} }` de `HttpClient` |
| 5 | `clearSession()` remet le token à zéro, mais pas `Role` ni `AuthUserId` | [auth-service.ts](../src/app/infrastructure/services/auth/auth-service.ts) | Remettre les 3 signaux à zéro, ou regrouper la session dans un seul `signal<Session \| null>` |
| 6 | `tsconfig.json` ne contient ni `"strict": true` explicite ni `strictTemplates` / `strictStandalone` dans `angularCompilerOptions` | [tsconfig.json](../tsconfig.json) | Activer `strictTemplates: true`. Ce mode aurait probablement signalé l'appel à `isLoading()` privé depuis le template (point 3) |

## 3. Code et design patterns

### Réactivité et données

- **Copie d'un input dans un signal local dans `ngOnInit`.** Les panels d'édition font `this.customerModel.set({...this.customer()...})`. Il y a 33 composants avec `ngOnInit`. `linkedSignal(() => toFormData(this.customer()))` est l'outil prévu pour ça : le modèle suit alors l'input s'il change.
- **Chargement HTTP impératif.** Chaque page fait `subscribe` + `signal.set` + gestion d'erreur à la main. Pour la lecture, `httpResource` ou `rxResource` (Angular 22) donne `value()`, `isLoading()`, `error()` et `reload()` sans aucun abonnement manuel. On peut garder les Observables pour les mutations (add, update, delete).
- **Pilotage impératif des enfants via `viewChild`.** On trouve `panel.handleDisplayErrorMessage()`, `handleFormReset()` et `table.notifyEditModeEnabled()`. Ce couplage est fort. Il est préférable de passer `errorMessage = input<string | null>()` au panel : la page possède l'état et le panel ne fait que l'afficher.
- **`ConfirmDialog` manipule le DOM dans un `effect()`.** Le guide recommande `afterRenderEffect` pour les opérations sur le DOM ([confirm-dialog.ts](../src/app/presentation/components/shared/confirm-dialog/confirm-dialog.ts)).

### Duplication

- **Pages liste du Stock.** Il y en a 7, chacune entre 130 et 235 lignes, et elles répètent la même logique : `keywords`, `pageNumber`, `filtered`, `paged`, `totalPages`, next/previous et le recalage après suppression. Cette logique peut passer dans une fonction réutilisable, par exemple `createClientPagination(source, pageSize, filterFn)`, qui renvoie des signaux.
- **Services Stock.** Les 8 services implémentent la même interface CRUD `IStockRepository<T…>`. Une classe de base générique `StockCrudService<TRes, TAdd, TUpd>(baseUrl)` supprimerait environ 80 % de ce code.
- **Mappers.** Ce sont des classes `@Service()` sans état. Des fonctions pures exportées (`toStockBrand(dto)`) seraient plus simples, testables sans `TestBed` et éliminables par le tree-shaking.

### Abstractions

- **Les interfaces `I…Repository` ne servent pas à l'injection.** Il n'y a aucun `InjectionToken` ni `useClass` : les composants injectent directement la classe concrète. L'abstraction est donc décorative. Deux options :
  - la rendre réelle, avec un token abstrait et `{ provide: CustomerRepository, useClass: CustomerService }`, ce qui facilite les mocks ;
  - ou la supprimer pour alléger le code.
- **`hasAnyRoles<T>(roles)`.** Le générique n'apporte rien et le cast `as T` masque une éventuelle erreur. Il vaut mieux typer avec `UserRoles`, ainsi que `route.data['roles']` dans `RoleGuard`.

### Hygiène

- **`console.log` laissés dans le code.** Il y en a dans 5 fichiers (customers/employees list pages, employee add panel, profile page, log interceptor), et 71 appels `console.*` au total. Je conseille de centraliser cette gestion, par exemple dans un `ErrorHandler`, un service de notification ou un intercepteur d'erreurs.
- **Injection inutile de `DatePipe`.** `constructor(public datepipe: DatePipe)` n'est utilisé nulle part dans les 4 panels concernés (customer/employee add/edit), et `DatePipe` est fourni pour rien dans [app.config.ts](../src/app/app.config.ts).
- **Gestion d'erreur incohérente selon les modules.** Customers et Employees utilisent un message en dur et `error(err) { console.log }`, alors que Stock passe par `api-error-utility`. Il faudrait aligner les modules plus anciens sur le modèle Stock.
- **Petites anomalies de code :**
  - URLs écrites `` `/${"api/Customer/GetAsync"}` `` (interpolation inutile) ;
  - virgules entre les `apply(...)` dans les schémas de formulaire (opérateur virgule) ;
  - `var` dans `DateUtilityService` ;
  - code commenté (`baseUrl`, route `**` dans `main.routes.ts`).
- **`pageSize = 3` codé en dur** dans [customers-list-page.ts](../src/app/presentation/pages/main/customers/customers-list-page/customers-list-page.ts). C'est probablement un reste de test.
- **`logInterceptor` jamais branché.** Il faut soit le brancher en dev seulement, soit le supprimer.
- **Noms des outputs.** Le style guide Angular déconseille le préfixe `on` (`onEditCustomerEvent`). C'est une convention assumée du projet : à ne changer que globalement, si c'est voulu.

## 4. Organisation des fichiers

- **Casse incohérente.** Les noms suivants s'écartent du kebab-case utilisé ailleurs :
  - guards en PascalCase (`AuthGuard.ts`, `RoleGuards.ts`, avec un `s` en trop) ;
  - dossiers `domain/Customers`, `domain/Stock`, `domain/Shared` ;
  - DTO et FormData en camelCase (`customerAddDto.ts`).

  Je recommande le kebab-case partout : `auth-guard.ts`, `domain/customers/`, `customer-add-dto.ts`.
- **Organisation par couche plutôt que par fonctionnalité.** Une fonctionnalité comme Customers est aujourd'hui dispersée dans environ 7 arborescences (`appCore/dtos`, `appCore/abstraction`, `domain`, `infrastructure/services`, `presentation/mappers`, `presentation/forms`, `presentation/components` et `pages`). Le style guide Angular recommande un regroupement par fonctionnalité, par exemple `features/customers/{data, ui, pages, forms}` avec un dossier `core/` et un dossier `shared/`. C'est un gros chantier : à envisager seulement si la navigation dans le code devient pénible.
- **Placement de certains fichiers :**
  - `appCore/pipes/` contient un pipe de présentation, qui irait mieux dans `presentation/pipes` ;
  - les services de permissions sont rangés dans `infrastructure/services` alors qu'ils ne font aucun appel HTTP. Ils seraient mieux dans `core/auth` ou dans la fonctionnalité concernée ;
  - `stock-display-settings.ts` et `stock-reference-data-loader.ts` sont des services rangés dans `pages/`.
- **Alias mal exploités.** Les alias existent mais les imports mélangent `@/app/presentation/...`, `@presentation/...` et `@mappers/...`. Il faudrait choisir une seule forme, éventuellement imposée par ESLint.
- **Configuration :**
  - [tsconfig.app.json](../tsconfig.app.json) inclut `libs/ui/**`, un chemin qui n'existe pas ;
  - Tailwind est installé mais pas utilisé : soit on l'adopte, soit on retire `@tailwindcss/postcss`, `tailwindcss` et `.postcssrc.json`.
- **Pas de linter.** Il n'y a pas d'ESLint (`@angular-eslint`). Il automatiserait une bonne partie des remarques ci-dessus (console, imports, casse, règles de templates).

## 5. Routing

- **`withComponentInputBinding()` absent.** L'activer simplifie les pages d'édition (voir le point 2 de la section 2).
- **Pages coquilles chargées immédiatement.** `CustomersPage`, `EmployeesPage` et `StockPage` sont chargées en `component:` dans [main.routes.ts](../src/app/presentation/pages/main/main.routes.ts). Elles pourraient passer en `loadComponent`.
- **Page d'erreur générique.** La route `**` redirige vers `/error`, ce qui fait que « page inconnue » et « accès refusé » affichent la même page. Une page 404 distincte serait plus claire.

## 6. Tests

- **Specs générés sans vrai contenu.** Il y a 125 fichiers spec, mais environ 40 d'entre eux contiennent au plus un `it()`, typiquement « should be created ». C'est le cas par exemple des specs des intercepteurs.
- **Logique critique non testée.** Il faudrait en priorité tester le refresh sur 401 de l'`authInterceptor` (avec `HttpTestingController`), les guards (avec `RouterTestingHarness`), les mappers et les fonctions de pagination.

## 7. Plan d'action suggéré

- [ ] **1. Quick wins.** Corriger les bugs 1, 2, 4 et 5 de la section 2. Activer `strictTemplates`. Supprimer les `console.log`, l'injection inutile de `DatePipe` et le code mort.
- [ ] **2. Moderniser Customers et Employees sur le modèle Stock :**
  - chargement par `httpResource` ;
  - `linkedSignal` dans les panels ;
  - `@if` à la place de `@defer` ;
  - erreurs via `api-error-utility` ;
  - erreur passée en input plutôt que par un appel `viewChild`.
- [ ] **3. Réduire la duplication.** Créer un service CRUD Stock générique et un utilitaire de pagination client, et transformer les mappers en fonctions pures.
- [ ] **4. Outillage.** Ajouter ESLint et normaliser la casse des fichiers et des dossiers.
- [ ] **5. Optionnel.** Réorganiser le projet par fonctionnalité.
