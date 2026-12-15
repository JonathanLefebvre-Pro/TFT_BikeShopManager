# 📜 Changelog du frontend

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📍 **Changelog** | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-ui-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 3 · 🟠 16 · 🟢 29 · ⚪ 2</sub> | <sub>10 tâches détaillées</sub> | <sub>9 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Ce qui a été fait, du plus récent au plus ancien.

## 2026-12-14

### 🐞 Bug

- [x] **Session entièrement réinitialisée au logout** — `clearSession()` remet aussi `Role` et `AuthUserId` à `null` (`auth-service.ts`). Build, tests et navigateur non vérifiés.
- [x] **Message d'email déjà utilisé affiché à la modification d'un client ou d'un employé** — le panneau d'édition affichait toujours « Something went wrong ! » ; `errorMessage` devient un signal et `handleDisplayErrorMessage(message)` reçoit le message calculé par la page (`getAlreadyExistsMessage(...) ?? getSaveErrorMessage(...)`), comme pour les panneaux Stock (`customer-edit-panel`, `customers-edit-page`, `employee-edit-panel`, `employees-edit-page`). `tsc` OK, `ng test` des pages et panneaux d'édition OK (23 tests) ; navigateur non vérifié.

### 🎨 Design et UX

- [x] **Id retiré des listes et des détails Customers et Employees** — comme pour le Stock : colonne « # » supprimée des en-têtes (`customers-table.ts`, `employees-table.ts`), le prénom devient la cellule `<th scope="row">`, champ « # » retiré de la section Account des détails ; colonnes renumérotées dans `_customers-columns.scss`, `_employees-columns.scss` et les `data-col` des détails. L'id reste utilisé en interne (actions, navigation). `ng build` et `ng test` complets OK (239 tests) ; rendu à 375/800/1280px et navigation clavier non vérifiés.
- [x] **Panneau de détails des listes présenté en tableau** — les champs sont groupés en sections côte à côte (Account / Contact / Address / Contract pour Customers et Employees ; General / Prices / Stock pour Articles et Bike models ; une section pour Bike units et Categories), chacune en lignes « libellé | valeur » (`<section>` + `<dl>`), qui passent à la ligne sur écran étroit. Nouveau mixin `dt.details-sections` dans `_data-table.scss` ; `details-columns` masque aussi une section dont tous les champs sont déjà visibles dans la ligne ; ancien style `label span` supprimé. Le CSS des lignes Articles et Bike models augmente (voir la tâche d'outillage sur le budget CSS). `ng build` et `ng test` complets OK (234 tests) ; rendu à 375/800/1280px et navigation clavier non vérifiés.
- [x] **Badge de statut retiré de « My Profile »** — un compte désactivé ne peut pas se connecter, le badge affichait donc toujours « Active » (`employee-profile-summary`, spec mise à jour). `ng test` OK, rendu navigateur non vérifié.
- [x] **Badge Active / Inactive dans la liste Employees** — remplace la case grisée (ligne et détails), en-tête `IsActive` → `Status`, colonne élargie à 5.5rem en lg ; style partagé `styles/features/_account-status.scss` réutilisable pour Customers ; 2 tests ajoutés dans `employee-table-row.spec.ts`. `ng build` et `ng test` (Employees) OK ; rendu à 375/800/1280px et navigation clavier non vérifiés.
- [x] **Badge Active / Inactive dans la liste Customers** — même changement que pour Employees (`customer-table-row`, en-tête `Status`, colonne 5.5rem en md et lg, style `_account-status.scss`) ; 2 tests ajoutés ; dans les détails, le badge garde son texte blanc (`label span:not(.status)` dans `_data-table.scss`). `ng build` et `ng test` complets OK (234 tests) ; rendu à 375/800/1280px et navigation clavier non vérifiés.
- [x] **Badge Active / Inactive dans les listes Stock Articles et Bike models** — même badge que Customers / Employees (`_account-status.scss`) à la place de la case grisée (ligne et détails), en-tête `Active` → `Status`, colonne élargie à 5.5rem en lg / xl ; 2 tests ajoutés par ligne. `ng build` et `ng test` complets OK (238 tests) ; rendu navigateur non vérifié.

### 🛠️ Outillage

- [x] **Backlog du frontend organisé** — revue UI ([review-ui-2026-12-14.md](review-ui-2026-12-14.md), skill `anti-ui-slop`) ajoutée à côté de la revue Angular, `todo.md` réécrit par priorité et par thème, skill `todo` et script `progress.sh` repris du backend (`.claude/skills/todo/`).
