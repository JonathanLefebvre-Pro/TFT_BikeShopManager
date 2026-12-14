# 🚲 BikeShopManager - Frontend - ToDo

<!-- nav:start -->
| 📍 **To-do** | 📎 [Détails](docs/todo-details.md) | 📜 [Changelog](docs/todo-changelog.md) | ⚖️ [Décisions](docs/todo-decisions.md) | 🧪 [Tests](docs/test-ui-checklist.md) | 🔍 [Reviews](docs/review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 15 · 🟢 26 · ⚪ 2</sub> | <sub>9 tâches détaillées</sub> | <sub>1 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

## 📑 Sommaire

- [🐞 Bug](#bug)
- [♿ Accessibilité](#a11y)
- [🎨 Design et UX](#design)
- [🧪 Tests](#tests)
- [✅ Bonnes pratiques](#practices)
- [🧩 Code](#code)
- [🏗️ Architecture](#architecture)
- [🛠️ Outillage](#tooling)

<a id="bug"></a>

## 🐞 Bug · <small><small><small>🔴 4</small></small></small>

- **Réparer les pages d'édition Customers / Employees** · `#1.1` 🔴 · [détail #1.1](docs/todo-details.md#d-edit-pages) · 2026-12-11\
  URL littérale <samp>edit/:id</samp> en cas d'erreur, <samp>params.subscribe</samp> imbriqué, <samp>@defer</samp> utilisé comme loader

- **Encoder la recherche Customers / Employees avec <samp>HttpParams</samp>** · `#1.2` 🔴 · 2026-12-11\
  <samp>keywords</samp> non encodé, envoie <samp>"null"</samp>

- **Réinitialiser toute la session au logout** · `#1.3` 🔴 · 2026-12-11\
  <samp>clearSession()</samp> laisse <samp>Role</samp> et <samp>AuthUserId</samp>

- **Réparer la liste Customers** · `#1.4` 🔴 · 2026-12-11\
  <samp>pageSize = 3</samp>, pagination jamais désactivée aux bornes et affichée dès 1 page, recherche qui ne part pas avec Entrée (→ <samp>app-search-input</samp>, idem Employees)

<a id="a11y"></a>

## ♿ Accessibilité · <small><small><small>🟠 5</small></small></small>

- **Refaire le motif « tableau + ligne dépliable »** · `#2.1` 🟠 · [détail #2.1](docs/todo-details.md#d-table) · 2026-12-14\
  HTML invalide, détails inaccessibles au clavier

- **<samp>aria-label</samp> sur les boutons icône, la pagination et les champs de recherche** · `#2.2` 🟠 · 2026-12-14\
  Seuls un <samp>title</samp> ou un placeholder les nomment

- **Rendre visible la raison d'un bouton désactivé** · `#2.3` 🟠 · 2026-12-14\
  <samp>title</samp> d'un bouton <samp>disabled</samp> invisible au tactile (→ <samp>aria-disabled</samp> ou texte d'aide)

- **Signaler le stock bas autrement que par la couleur** · `#2.4` 🟠 · 2026-12-14\
  Icône ou texte <samp>Low</samp> (WCAG 1.4.1)

- **Écran de connexion** · `#2.5` 🟠 · 2026-12-14\
  Vrais <samp>&lt;label&gt;</samp>, afficher le mot de passe, <samp>role="alert"</samp> sur l'erreur, texte propre au produit au lieu du gabarit générique

<a id="design"></a>

## 🎨 Design et UX · <small><small><small>🟠 6 · 🟢 11 · ⚪ 1</small></small></small>

- **Créer <samp>app-list-state</samp>** (chargement, vide, aucun résultat, erreur + *Retry*) · `#3.1` 🟠 · [détail #3.1](docs/todo-details.md#d-list-state) · 2026-12-14\
  Une liste en cours de chargement affiche aujourd'hui un faux état vide

- **Ajouter un service de notifications** (toast + <samp>aria-live</samp>) · `#3.2` 🟠 · 2026-12-14\
  Aucune création, modification, activation ou suppression n'est confirmée

- **État *pending* sur les boutons submit** (<samp>Saving…</samp>) · `#3.3` 🟠 · 2026-12-14\
  Empêche les doubles envois

- **Bouton *Retry* quand les données de référence d'un formulaire échouent** · `#3.4` 🟠 · 2026-12-14\
  Article, Bike model, Bike unit affichent <samp>Loading...</samp> / un texte sans action

- **Harmoniser les textes** · `#3.5` 🟠 · [détail #3.5](docs/todo-details.md#d-texts) · 2026-12-14\
  <samp> !</samp> en fin de message, titres et libellés incohérents

- **Revoir la barre principale** · `#3.6` 🟠 · 2026-12-14\
  Masquer Shop tant qu'il est vide, remplacer l'onglet Logout par un menu utilisateur (nom, rôle → *My profile*, *Log out*)

- **Distinguer la page 404 de « accès refusé »** · `#3.7` 🟢 · 2026-12-11\
  La route <samp>\*\*</samp> mène à la même page

- **Lisibilité des tableaux** · `#3.8` 🟢 · 2026-12-14\
  Badge <samp>Active</samp> / <samp>Inactive</samp> au lieu d'une case grisée, nombres à droite en <samp>tabular-nums</samp>, pagination <samp>Previous</samp> / <samp>Next</samp> + <samp>Page 2 of 5</samp>

- **Formulaire Customer en <samp>fieldset</samp>** (*Identity*, *Contact*, *Address*, *Preferences*) · `#3.9` 🟢 · 2026-12-14\
  Comme le formulaire Article

- **Laisser le submit actif** · `#3.10` 🟢 · 2026-12-14\
  Au clic, marquer les champs comme touchés et placer le focus sur le premier en erreur

- **Confirmer *Cancel* quand le formulaire a été modifié** · `#3.11` 🟢 · 2026-12-14\
  Réutiliser <samp>confirm-dialog</samp>

- **Confirmation ou *Undo* sur la désactivation** · `#3.12` 🟢 · 2026-12-14\
  Aujourd'hui immédiate, bouton rouge comme *Delete*

- **Une seule convention d'icônes enable / disable** · `#3.13` 🟢 · 2026-12-14\
  <samp>matToggleOn/Off</samp> (Stock) contre <samp>matNoAccounts</samp> (Customers)

- **Regrouper les référentiels Stock sous *Settings*** · `#3.14` 🟢 · 2026-12-14\
  Brands, Categories, Locations, VAT rates ; 7 onglets au même niveau aujourd'hui

- **Écran d'accueil « Today »** · `#3.15` 🟢 · [détail #3.15](docs/todo-details.md#d-today) · 2026-12-14\
  <samp>/main</samp> ouvre la liste Customers

- **<samp>autocomplete</samp> et <samp>inputmode="decimal"</samp>** sur les champs adaptés · `#3.16` 🟢 · 2026-12-14

- **Lien retour sur les pages d'ajout et d'édition** (<samp>← Articles</samp>) · `#3.17` 🟢 · 2026-12-14

- **Filtrer à la frappe dans les listes Stock** · `#3.18` ⚪ · 2026-12-14\
  Filtrage côté client, croix dans le champ au lieu de *Search* / *Clear*

<a id="tests"></a>

## 🧪 Tests · <small><small><small>🟠 1 · 🟢 1</small></small></small>

- **Tester la logique critique** · `#4.1` 🟠 · 2026-12-11\
  Refresh sur 401 de l'<samp>authInterceptor</samp>, guards, mappers, pagination

- **Compléter les specs vides** · `#4.2` 🟢 · 2026-12-11\
  Environ 40 specs ne testent que « should be created »

<a id="practices"></a>

## ✅ Bonnes pratiques · <small><small><small>🟠 2 · 🟢 2</small></small></small>

- **Activer <samp>strictTemplates</samp>** (et <samp>strict</samp> explicite) dans <samp>tsconfig.json</samp> · `#5.1` 🟠 · 2026-12-11\
  Aurait détecté le <samp>isLoading()</samp> privé des pages d'édition

- **Supprimer les <samp>console.log</samp> et centraliser la gestion d'erreur** · `#5.2` 🟠 · 2026-12-11\
  <samp>ErrorHandler</samp>, service de notifications ou intercepteur

- **Retirer l'injection inutile de <samp>DatePipe</samp>** · `#5.3` 🟢 · 2026-12-11\
  4 panels et <samp>app.config.ts</samp>

- **<samp>logInterceptor</samp>** · `#5.4` 🟢 · 2026-12-11\
  Le brancher en dev seulement, ou le supprimer

<a id="code"></a>

## 🧩 Code · <small><small><small>🟠 1 · 🟢 5</small></small></small>

- **Aligner Customers et Employees sur le modèle Stock** · `#6.1` 🟠 · [détail #6.1](docs/todo-details.md#d-modernize) · 2026-12-11

- **Activer <samp>withComponentInputBinding()</samp>** · `#6.2` 🟢 · 2026-12-11\
  <samp>id</samp> des pages d'édition en <samp>input</samp>

- **Réduire la duplication du Stock** · `#6.3` 🟢 · [détail #6.3](docs/todo-details.md#d-stock-dup) · 2026-12-11

- **Typer <samp>hasAnyRoles</samp> et <samp>route.data['roles']</samp> avec <samp>UserRoles</samp>** · `#6.4` 🟢 · 2026-12-11\
  Le générique et le cast <samp>as T</samp> masquent les erreurs

- **Petites anomalies de code** · `#6.5` 🟢 · [détail #6.5](docs/todo-details.md#d-small-fixes) · 2026-12-11

- **<samp>ConfirmDialog</samp> : <samp>afterRenderEffect</samp> au lieu de <samp>effect()</samp>** pour le DOM · `#6.6` 🟢 · 2026-12-11

<a id="architecture"></a>

## 🏗️ Architecture · <small><small><small>🟢 4 · ⚪ 1</small></small></small>

- **Ranger les fichiers** · `#7.1` 🟢 · [détail #7.1](docs/todo-details.md#d-files) · 2026-12-11\
  Casse kebab-case partout, services et pipe déplacés hors de <samp>pages/</samp>, <samp>appCore/</samp> et <samp>infrastructure/services</samp>

- **Une seule forme d'alias pour les imports** · `#7.2` 🟢 · 2026-12-11\
  Mélange de <samp>@/app/presentation/...</samp>, <samp>@presentation/...</samp>, <samp>@mappers/...</samp>

- **Interfaces <samp>I…Repository</samp>** · `#7.3` 🟢 · 2026-12-11\
  Les brancher par <samp>InjectionToken</samp>, ou les supprimer

- **Pages coquilles en <samp>loadComponent</samp>** · `#7.4` 🟢 · 2026-12-11\
  <samp>CustomersPage</samp>, <samp>EmployeesPage</samp>, <samp>StockPage</samp>

- **Réorganiser le projet par fonctionnalité** (<samp>features/customers/{data, ui, pages, forms}</samp>) · `#7.5` ⚪ · 2026-12-11\
  Seulement si la navigation dans le code devient pénible

<a id="tooling"></a>

## 🛠️ Outillage · <small><small><small>🟢 3</small></small></small>

- **Ajouter ESLint** (<samp>@angular-eslint</samp>) · `#8.1` 🟢 · 2026-12-11\
  Automatiserait une partie des points ci-dessus

- **Retirer <samp>libs/ui/\*\*</samp> de <samp>tsconfig.app.json</samp>** · `#8.2` 🟢 · 2026-12-11\
  Chemin inexistant

- **Tailwind : l'adopter ou le retirer** · `#8.3` 🟢 · 2026-12-11\
  Installé mais jamais importé
