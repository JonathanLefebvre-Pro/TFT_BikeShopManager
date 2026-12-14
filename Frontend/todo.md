# 🚲 BikeShopManager - Frontend - ToDo

<!-- nav:start -->
| 📍 **To-do** | 📎 [Détails](docs/todo-details.md) | 📜 [Changelog](docs/todo-changelog.md) | ⚖️ [Décisions](docs/todo-decisions.md) | 🧪 [Tests](docs/test-ui-checklist.md) | 🔍 [Reviews](docs/review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 3 · 🟠 16 · 🟢 29 · ⚪ 2</sub> | <sub>10 tâches détaillées</sub> | <sub>8 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

## 📑 Sommaire

- [🐞 Bug](#bug)
- [♿ Accessibilité](#a11y)
- [🎨 Design et UX](#design)
- [🧪 Tests](#tests)
- [📐 Bonnes pratiques](#practices)
- [🧩 Code](#code)
- [🏗️ Architecture](#architecture)
- [🛠️ Outillage](#tooling)

<a id="bug"></a>

## 🐞 Bug · <small><small><small>🔴 3 · 🟢 1</small></small></small>

- **Réparer les pages d'édition Customers / Employees** · `#1.1` 🔴 · [détail #1.1](docs/todo-details.md#d-edit-pages) · 2026-12-11\
  URL littérale <samp>edit/:id</samp> en cas d'erreur, <samp>params.subscribe</samp> imbriqué, <samp>@defer</samp> utilisé comme loader

- **Encoder la recherche Customers / Employees avec <samp>HttpParams</samp>** · `#1.2` 🔴 · 2026-12-11\
  <samp>keywords</samp> non encodé, envoie <samp>"null"</samp>

- **Réparer la liste Customers** · `#1.3` 🔴 · 2026-12-11\
  <samp>pageSize = 3</samp>, pagination jamais désactivée aux bornes et affichée dès 1 page, recherche qui ne part pas avec Entrée (→ <samp>app-search-input</samp>, idem Employees)

- **Ignorer un refresh en cours après le logout** · `#1.4` 🟢 · 2026-12-14\
  Un <samp>refreshToken()</samp> qui répond après <samp>clearSession()</samp> remet le token, le rôle et l'id : l'utilisateur est reconnecté

<a id="a11y"></a>

## ♿ Accessibilité · <small><small><small>🟠 5</small></small></small>

- **Refaire le motif « tableau + ligne dépliable »** · `#2.1` 🟠 · [détail #2.1](docs/todo-details.md#d-table) · 2026-12-14\
  HTML invalide, détails inaccessibles au clavier

- **Ajouter des <samp>aria-label</samp> aux boutons icône, à la pagination et aux champs de recherche** · `#2.2` 🟠 · 2026-12-14\
  Seuls un <samp>title</samp> ou un placeholder les nomment

- **Rendre visible la raison d'un bouton désactivé** · `#2.3` 🟠 · 2026-12-14\
  <samp>title</samp> d'un bouton <samp>disabled</samp> invisible au tactile (→ <samp>aria-disabled</samp> ou texte d'aide)

- **Signaler le stock bas autrement que par la couleur** · `#2.4` 🟠 · 2026-12-14\
  Icône ou texte <samp>Low</samp> (WCAG 1.4.1)

- **Améliorer l'écran de connexion** · `#2.5` 🟠 · 2026-12-14\
  Vrais <samp>&lt;label&gt;</samp>, afficher le mot de passe, <samp>role="alert"</samp> sur l'erreur, texte propre au produit au lieu du gabarit générique

<a id="design"></a>

## 🎨 Design et UX · <small><small><small>🟠 7 · 🟢 12 · ⚪ 1</small></small></small>

- **Créer <samp>app-list-state</samp>** · `#3.1` 🟠 · [détail #3.1](docs/todo-details.md#d-list-state) · 2026-12-14\
  États chargement, vide, aucun résultat, erreur + *Retry* ; une liste en cours de chargement affiche aujourd'hui un faux état vide

- **Ajouter un service de notifications** · `#3.2` 🟠 · 2026-12-14\
  Toast + <samp>aria-live</samp> ; aucune création, modification, activation ou suppression n'est confirmée aujourd'hui

- **Afficher un état *pending* sur les boutons submit** · `#3.3` 🟠 · 2026-12-14\
  <samp>Saving…</samp>, empêche les doubles envois

- **Bouton *Retry* quand les données de référence d'un formulaire échouent** · `#3.4` 🟠 · 2026-12-14\
  Article, Bike model, Bike unit affichent <samp>Loading...</samp> / un texte sans action

- **Harmoniser les textes** · `#3.5` 🟠 · [détail #3.5](docs/todo-details.md#d-texts) · 2026-12-14\
  <samp> !</samp> en fin de message, titres et libellés incohérents

- **Remplacer l'onglet Logout par un menu utilisateur** · `#3.6` 🟠 · 2026-12-14\
  À droite de la barre : nom et rôle, liens *My profile* et *Log out* ; sortir *My Profile* des onglets d'Employees

- **Revoir les onglets de la barre principale** · `#3.7` 🟠 · 2026-12-14\
  Masquer Shop tant qu'il est vide, revoir l'ordre et le style des onglets

- **Distinguer la page 404 de « accès refusé »** · `#3.8` 🟢 · 2026-12-11\
  La route <samp>\*\*</samp> mène à la même page

- **Afficher un seul nom quand prénom et nom sont identiques sur le profil** · `#3.9` 🟢 · 2026-12-14\
  « Admin Admin » / « AA » ; contourné via le seed, à corriger dans <samp>employee-profile-summary.ts</samp> (initiales sur 2 lettres d'un seul nom)

- **Rendre les tableaux plus lisibles** · `#3.10` 🟢 · 2026-12-14\
  Nombres à droite en <samp>tabular-nums</samp>, pagination <samp>Previous</samp> / <samp>Next</samp> + <samp>Page 2 of 5</samp>

- **Regrouper le formulaire Customer en <samp>fieldset</samp>** · `#3.11` 🟢 · 2026-12-14\
  *Identity*, *Contact*, *Address*, *Preferences*, comme le formulaire Article

- **Laisser le submit actif** · `#3.12` 🟢 · 2026-12-14\
  Au clic, marquer les champs comme touchés et placer le focus sur le premier en erreur

- **Confirmer *Cancel* quand le formulaire a été modifié** · `#3.13` 🟢 · 2026-12-14\
  Réutiliser <samp>confirm-dialog</samp>

- **Confirmer la désactivation ou proposer *Undo*** · `#3.14` 🟢 · 2026-12-14\
  Aujourd'hui immédiate, bouton rouge comme *Delete*

- **Unifier les icônes enable / disable** · `#3.15` 🟢 · 2026-12-14\
  <samp>matToggleOn/Off</samp> (Stock) contre <samp>matNoAccounts</samp> (Customers)

- **Regrouper les référentiels Stock sous *Settings*** · `#3.16` 🟢 · 2026-12-14\
  Brands, Categories, Locations, VAT rates ; 7 onglets au même niveau aujourd'hui

- **Écran d'accueil « Today »** · `#3.17` 🟢 · [détail #3.17](docs/todo-details.md#d-today) · 2026-12-14\
  <samp>/main</samp> ouvre la liste Customers

- **Ajouter <samp>autocomplete</samp> et <samp>inputmode="decimal"</samp>** · `#3.18` 🟢 · 2026-12-14\
  Sur les champs adaptés

- **Ajouter un lien retour sur les pages d'ajout et d'édition** · `#3.19` 🟢 · 2026-12-14\
  <samp>← Articles</samp>

- **Filtrer à la frappe dans les listes Stock** · `#3.20` ⚪ · 2026-12-14\
  Filtrage côté client, croix dans le champ au lieu de *Search* / *Clear*

<a id="tests"></a>

## 🧪 Tests · <small><small><small>🟠 1 · 🟢 1</small></small></small>

- **Tester la logique critique** · `#4.1` 🟠 · 2026-12-11\
  Refresh sur 401 de l'<samp>authInterceptor</samp>, guards, mappers, pagination

- **Compléter les specs vides** · `#4.2` 🟢 · 2026-12-11\
  Environ 40 specs ne testent que « should be created »

<a id="practices"></a>

## 📐 Bonnes pratiques · <small><small><small>🟠 2 · 🟢 2</small></small></small>

- **Activer <samp>strictTemplates</samp> dans <samp>tsconfig.json</samp>** · `#5.1` 🟠 · 2026-12-11\
  Et <samp>strict</samp> explicite ; aurait détecté le <samp>isLoading()</samp> privé des pages d'édition

- **Supprimer les <samp>console.log</samp> et centraliser la gestion d'erreur** · `#5.2` 🟠 · 2026-12-11\
  <samp>ErrorHandler</samp>, service de notifications ou intercepteur

- **Retirer l'injection inutile de <samp>DatePipe</samp>** · `#5.3` 🟢 · 2026-12-11\
  4 panels et <samp>app.config.ts</samp>

- **Brancher ou supprimer <samp>logInterceptor</samp>** · `#5.4` 🟢 · 2026-12-11\
  En dev seulement s'il est gardé

<a id="code"></a>

## 🧩 Code · <small><small><small>🟠 1 · 🟢 5</small></small></small>

- **Aligner Customers et Employees sur le modèle Stock** · `#6.1` 🟠 · [détail #6.1](docs/todo-details.md#d-modernize) · 2026-12-11

- **Activer <samp>withComponentInputBinding()</samp>** · `#6.2` 🟢 · 2026-12-11\
  <samp>id</samp> des pages d'édition en <samp>input</samp>

- **Réduire la duplication du Stock** · `#6.3` 🟢 · [détail #6.3](docs/todo-details.md#d-stock-dup) · 2026-12-11

- **Typer <samp>hasAnyRoles</samp> et <samp>route.data['roles']</samp> avec <samp>UserRoles</samp>** · `#6.4` 🟢 · 2026-12-11\
  Le générique et le cast <samp>as T</samp> masquent les erreurs

- **Petites anomalies de code** · `#6.5` 🟢 · [détail #6.5](docs/todo-details.md#d-small-fixes) · 2026-12-11

- **Utiliser <samp>afterRenderEffect</samp> dans <samp>ConfirmDialog</samp>** · `#6.6` 🟢 · 2026-12-11\
  Au lieu de <samp>effect()</samp> pour accéder au DOM

<a id="architecture"></a>

## 🏗️ Architecture · <small><small><small>🟢 4 · ⚪ 1</small></small></small>

- **Ranger les fichiers** · `#7.1` 🟢 · [détail #7.1](docs/todo-details.md#d-files) · 2026-12-11\
  Casse kebab-case partout, services et pipe déplacés hors de <samp>pages/</samp>, <samp>appCore/</samp> et <samp>infrastructure/services</samp>

- **Unifier les alias des imports** · `#7.2` 🟢 · 2026-12-11\
  Mélange de <samp>@/app/presentation/...</samp>, <samp>@presentation/...</samp>, <samp>@mappers/...</samp>

- **Brancher ou supprimer les interfaces <samp>I…Repository</samp>** · `#7.3` 🟢 · 2026-12-11\
  Branchement par <samp>InjectionToken</samp>

- **Charger les pages coquilles en <samp>loadComponent</samp>** · `#7.4` 🟢 · 2026-12-11\
  <samp>CustomersPage</samp>, <samp>EmployeesPage</samp>, <samp>StockPage</samp>

- **Réorganiser le projet par fonctionnalité** · `#7.5` ⚪ · 2026-12-11\
  <samp>features/customers/{data, ui, pages, forms}</samp>, seulement si la navigation dans le code devient pénible

<a id="tooling"></a>

## 🛠️ Outillage · <small><small><small>🟢 4</small></small></small>

- **Ajouter ESLint** · `#8.1` 🟢 · 2026-12-11\
  <samp>@angular-eslint</samp> ; automatiserait une partie des points ci-dessus

- **Retirer <samp>libs/ui/\*\*</samp> de <samp>tsconfig.app.json</samp>** · `#8.2` 🟢 · 2026-12-11\
  Chemin inexistant

- **Adopter ou retirer Tailwind** · `#8.3` 🟢 · 2026-12-11\
  Installé mais jamais importé

- **Alléger le CSS des lignes Articles et Modèles de vélo** · `#8.4` 🟢 · [détail #8.4](docs/todo-details.md#d-style-budget) · 2026-12-14\
  6,6 et 7,1 kB : le build de production échoue au-delà de 8 kB par composant
