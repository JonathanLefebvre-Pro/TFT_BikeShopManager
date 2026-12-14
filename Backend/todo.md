# 🚲 BikeShopManager - Backend - ToDo

<!-- nav:start -->
| 📍 **To-do** | 📎 [Détails](docs/todo-details.md) | 📜 [Changelog](docs/todo-changelog.md) | ⚖️ [Décisions](docs/todo-decisions.md) | 🧪 [Tests](docs/test-scalar-checklist.md) | 🔍 [Reviews](docs/review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 9 · 🟢 10 · ⚪ 4</sub> | <sub>9 tâches détaillées</sub> | <sub>50 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

## 📑 Sommaire

- [🐞 Bug](#bug)
- [🔒 Sécurité](#security)
- [✅ Validation et règles métier](#validation)
- [🧪 Tests](#tests)
- [🌐 API](#api)
- [🧩 Code](#code)
- [🗄️ Base de données](#database)
- [⚡ Performance](#performance)
- [💡 Fonctionnalités](#features)

<a id="bug"></a>

## 🐞 Bug

*Aucune tâche.*

<a id="security"></a>

## 🔒 Sécurité · <small><small><small>🟠 1</small></small></small>

- **Compléter la déconnexion** · `#2.1` 🟠 · [détail #2.1](docs/todo-details.md#d-logout) · 2026-12-08\
  ⏸️ [Décision en attente](docs/todo-decisions.md#en-attente) · <samp>LogoutUserCommandHandler</samp> ne révoque que le refresh token envoyé (deux <samp>#warning</samp>)

<a id="validation"></a>

## ✅ Validation et règles métier · <small><small><small>🟠 2 · 🟢 3 · ⚪ 1</small></small></small>

- **Supprimer les espaces en début et fin de texte dans les mappers** · `#3.1` 🟠 · 2026-12-07\
  Name, Email… *avant que le front ne crée des données*

- **Vérifier l'email unique client / employé avant le SQL** · `#3.2` 🟠 · [détail #3.2](docs/todo-details.md#d-email) · 2026-12-08\
  <samp>UX\_Users\_Email</samp> violé → <samp>500</samp> avec le message SQL au lieu de <samp>409</samp>

- **Ajouter une longueur minimale aux noms** · `#3.3` 🟢 · 2026-12-08\
  <samp>Article.Name</samp> a <samp>MinimumLength(2)</samp>, pas <samp>BikeModel.Name</samp>, <samp>BikeModel.Model</samp> ni <samp>Category.Name</samp>

- **Créer un validateur commun client / employé** · `#3.4` 🟢 · 2026-12-08\
  Regrouper les règles de <samp>Users</samp> (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate) avec <samp>Include(...)</samp>

- **Protéger les exemplaires vendus ou réservés dans l'API** · `#3.5` 🟢 · [détail #3.5](docs/todo-details.md#d-bikeunit-sold) · 2026-12-10\
  Supprimer / désactiver un <samp>BikeUnit</samp> <samp>Sold</samp>, ou supprimer un <samp>Reserved</samp>, n'est empêché que par le front

- **<samp>AuthUserUpdatePasswordDto</samp> : refuser un nouveau mot de passe identique à l'ancien** · `#3.6` ⚪ · 2026-12-07

<a id="tests"></a>

## 🧪 Tests · <small><small><small>🔴 4 · 🟠 3 · 🟢 1</small></small></small>

- **Scalar : suppression dans le stock** · `#4.1` 🔴 · 2026-12-08\
  Les 6 requêtes <samp>GetReferencesAsync</samp> n'ont jamais tourné sur SQL Server · [checklist](docs/test-scalar-checklist.md#delete)

- **Scalar : catégories** · `#4.2` 🔴 · 2026-12-08\
  Propre parent, doublons, domaine, cycles, éléments rattachés · [checklist](docs/test-scalar-checklist.md#categories)

- **Scalar : authentification** · `#4.3` 🔴 · 2026-12-08\
  [Checklist](docs/test-scalar-checklist.md#auth)

- **Scalar : rôles du stock** · `#4.4` 🔴 · 2026-12-10\
  <samp>[Authorize]</samp> remis, vérifier <samp>401</samp> sans jeton et <samp>403</samp> avec un mauvais rôle · [checklist](docs/test-scalar-checklist.md#stock-roles)

- **Compléter les tests unitaires des validateurs Persons** · `#4.5` 🟠 · [détail #4.5](docs/todo-details.md#d-tests-persons) · 2026-12-08\
  Seules les règles modifiées pendant la revue sont testées

- **Scalar : article / modèle, image, recherche par nom** · `#4.6` 🟠 · 2026-12-08\
  [Checklist](docs/test-scalar-checklist.md#article)

- **Scalar : client / employé** · `#4.7` 🟠 · 2026-12-08\
  3 cas sur 8 déjà vérifiés · [checklist](docs/test-scalar-checklist.md#persons)

- **Scalar : taux de TVA / exemplaire** · `#4.8` 🟢 · 2026-12-08\
  [Checklist](docs/test-scalar-checklist.md#vat)

<a id="api"></a>

## 🌐 API · <small><small><small>🟠 2 · 🟢 1</small></small></small>

- **Ajouter les routes demandées par les écrans du front** · `#5.1` 🟠 · [détail #5.1](docs/todo-details.md#d-routes) · 2026-12-07\
  ⏸️ [À définir ensemble](docs/todo-decisions.md#en-attente) · listes filtrées par parent

- **Filtrer les articles et les modèles actifs / inactifs** · `#5.2` 🟠 · 2026-12-07\
  <samp>GetAsync</samp> renvoie aussi les éléments désactivés

- **Paginer les listes du stock et y ajouter une recherche partielle** · `#5.3` 🟢 · [détail #5.3](docs/todo-details.md#d-pagination) · 2026-12-08\
  Comme pour les clients et les employés (<samp>PageResponse</samp>)

<a id="code"></a>

## 🧩 Code · <small><small><small>🟢 2</small></small></small>

- **Supprimer ou implémenter <samp>RoleAddDto</samp> / <samp>RoleUpdateDto</samp>** · `#6.1` 🟢 · 2026-12-07\
  Vides et inutilisés : les supprimer, ou les implémenter avec une future route de rôle

- **Retirer le <samp>#warning</samp> de <samp>ValidatorExtensions.MustBeValidPassword</samp>** · `#6.2` 🟢 · 2026-12-08\
  La [décision](docs/todo-decisions.md#prises) est prise

<a id="database"></a>

## 🗄️ Base de données · <small><small><small>🟠 1 · 🟢 2 · ⚪ 1</small></small></small>

- **Vérifier l'ordre d'exécution des scripts SQL** · `#7.1` 🟠 · 2026-12-08\
  Shop doit passer après Stock et Persons : <samp>Database/init/init.sql</samp> les enchaîne déjà dans cet ordre, à vérifier en activant Shop · [revue Shop](docs/review-shop-schema.md#sql-order)

- **Reprendre la revue du schéma Shop** · `#7.2` 🟢 · 2026-12-08\
  11 points (+ 2 idées) à traiter avant d'écrire le code du Shop · [revue Shop](docs/review-shop-schema.md)

- **Ajouter les index manquants sur des clés étrangères du stock** · `#7.3` 🟢 · 2026-12-09\
  <samp>Stock.Articles(VatRateId)</samp>, <samp>Stock.BikeModels(VatRateId)</samp>, <samp>Stock.BikeUnits(LocationId)</samp> (sans effet sur une base existante : script idempotent, voir <samp>Database/readme.md</samp>)

- **Aligner le SQL sur <samp>SalePriceInclVat &gt; 0</samp>** · `#7.4` ⚪ · [détail #7.4](docs/todo-details.md#d-sale-price) · 2026-12-08\
  Refusé par les validateurs, autorisé par le SQL (<samp>&gt;= 0</samp>)

<a id="performance"></a>

## ⚡ Performance · <small><small><small>🟢 1 · ⚪ 1</small></small></small>

- **Charger le <samp>User</samp> des listes paginées clients / employés en une requête** · `#8.1` 🟢 · [détail #8.1](docs/todo-details.md#d-n-plus-1) · 2026-12-08\
  Une requête par ligne (N+1), <samp>User = null</samp> possible, un employé sans rôle fait échouer toute la liste

- **Alléger le validateur de catégorie** · `#8.2` ⚪ · [détail #8.2](docs/todo-details.md#d-category-perf) · 2026-12-08\
  Charge des tables entières puis filtre en mémoire

<a id="features"></a>

## 💡 Fonctionnalités · <small><small><small>⚪ 1</small></small></small>

- **Étendre la gestion commerciale** · `#9.1` ⚪ · 2026-12-09\
  Notes de crédit (corriger une facture émise), fournisseurs et commandes fournisseurs, mouvements de stock détaillés, garanties / retours / atelier, livraisons partielles
