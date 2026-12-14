# 📜 Changelog du frontend

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📍 **Changelog** | ⚖️ [Décisions](todo-decisions.md) | 🧪 [Tests](test-ui-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 15 · 🟢 26 · ⚪ 2</sub> | <sub>9 tâches détaillées</sub> | <sub>4 faits</sub> | <sub>0 en attente</sub> | <sub>0 / 0 cas vérifiés</sub> | <sub>2 revue(s)</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Ce qui a été fait, du plus récent au plus ancien.

## 2026-12-14

### 🎨 Design et UX

- [x] **Badge de statut retiré de « My Profile »** — un compte désactivé ne peut pas se connecter, le badge affichait donc toujours « Active » (`employee-profile-summary`, spec mise à jour). `ng test` OK, rendu navigateur non vérifié.
- [x] **Badge Active / Inactive dans la liste Employees** — remplace la case grisée (ligne et détails), en-tête `IsActive` → `Status`, colonne élargie à 5.5rem en lg ; style partagé `styles/features/_account-status.scss` réutilisable pour Customers ; 2 tests ajoutés dans `employee-table-row.spec.ts`. `ng build` et `ng test` (Employees) OK ; rendu à 375/800/1280px et navigation clavier non vérifiés.
- [x] **Badge Active / Inactive dans la liste Customers** — même changement que pour Employees (`customer-table-row`, en-tête `Status`, colonne 5.5rem en md et lg, style `_account-status.scss`) ; 2 tests ajoutés ; dans les détails, le badge garde son texte blanc (`label span:not(.status)` dans `_data-table.scss`). `ng build` et `ng test` complets OK (234 tests) ; rendu à 375/800/1280px et navigation clavier non vérifiés.

### 🛠️ Outillage

- [x] **Backlog du frontend organisé** — revue UI ([review-ui-2026-12-14.md](review-ui-2026-12-14.md), skill `anti-ui-slop`) ajoutée à côté de la revue Angular, `todo.md` réécrit par priorité et par thème, skill `todo` et script `progress.sh` repris du backend (`.claude/skills/todo/`).
