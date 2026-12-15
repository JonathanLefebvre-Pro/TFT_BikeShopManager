# ⚖️ Décisions

<!-- nav:start -->
| 📋 [To-do](../todo.md) | 📎 [Détails](todo-details.md) | 📜 [Changelog](todo-changelog.md) | 📍 **Décisions** | 🧪 [Tests](test-scalar-checklist.md) | 🔍 [Reviews](review-index.md) |
|:---:|:---:|:---:|:---:|:---:|:---:|
| <sub>🔴 4 · 🟠 8 · 🟢 10 · ⚪ 4</sub> | <sub>8 tâches détaillées</sub> | <sub>51 faits</sub> | <sub>5 en attente</sub> | <sub>3 / 57 cas vérifiés</sub> | <sub>1 revue(s) · 13 points ouverts</sub> |

<sub>Compteurs calculés le 2026-12-14 · Utiliser la skill todo pour mettre à jour</sub>
<!-- nav:end -->

Les choix qui restent à faire, et ceux déjà faits avec leur raison. Une fois une décision prise : la déplacer dans [Prises](#prises) avec sa date, et mettre à jour la tâche liée dans le [todo](../todo.md).

<a id="en-attente"></a>

## 1. ⏸️ En attente

| Sujet | Question | Proposition | Bloque |
|---|---|---|---|
| `1.1` **Routes supplémentaires** | Lesquelles seront utiles aux écrans du front ? | Images par article / modèle, exemplaires par modèle | Ajouter les routes demandées par les écrans du front 🟠 |
| `1.2` **Erreurs des validateurs d'entité** | Garder `422`, ou `400` comme les erreurs de format ? | — *(une ligne dans `ToStatusCode`)* | — |
| `1.3` **Suppression d'un article / modèle encore utilisé** | `409` simple (actuel), ou message qui propose de le désactiver (`DisableAsync`) ? | — | — |
| `1.4` **Déconnexion** | Révoquer les refresh tokens de tous les appareils, ou seulement de l'appareil courant ? | — | Compléter la déconnexion 🟠 |
| `1.5` **E-mail au client** (bon de livraison prêt) | Envoyer un vrai e-mail, ou le simuler ? | Faux service qui écrit le message dans les logs | Schéma Shop |

Les décisions propres au schéma `Shop` (factures, paiements, FK de `AuditLogs`…) sont dans la [revue du schéma Shop](review-shop-schema.md).

<a id="prises"></a>

## 2. ✅ Prises

Le détail de chaque mise en œuvre est dans le [changelog](todo-changelog.md).

| Sujet | Décision | Raison |
|---|---|---|
| `2.1` **Mot de passe** | Obligatoire, 5 à 100 caractères, sans règle de complexité ; règle commune à `EmployeeAddDto`, `LoginRequestDto`, `AuthUserUpdatePasswordDto` | Faciliter le développement ; la base est vidée régulièrement (pas de reprise des anciens mots de passe) |
| `2.2` **Email** | Facultatif pour un client (`null`), obligatoire pour un employé | L'employé se connecte avec son email |
| `2.3` **Prix d'achat** | `PurchasePriceExclVat = 0` autorisé (aligné sur le SQL) | — |
| `2.4` **Prix de vente** | `SalePriceInclVat = 0` refusé par les validateurs | Éviter de vendre gratuitement par erreur (un article offert = une remise sur la vente) |
| `2.5` **Taux de TVA** | `Rate = 0` autorisé | Exonération à 0 % |
| `2.6` **Doublons de `ImageName`** | Autorisés (pas de contrainte d'unicité) | — |
| `2.7` **Recherche par nom** | `GetByNameAsync/{name}` renvoie une liste (correspondance exacte) | Plusieurs éléments peuvent porter le même nom |
| `2.8` **Liste vide** | `200 []` au lieu de `404` (`GetAsync` et `GetByNameAsync`) | Harmoniser les deux routes |
| `2.9` **Suppression d'un élément encore utilisé** | Vérifier les références avant de supprimer → `409` avec le détail par table | Éviter le `500` de la violation de clé étrangère |
| `2.10` **Rôles du stock** *(2026-12-08)* | Connexion obligatoire sur toutes les routes du stock. **Lecture** (`GetAsync`, `GetByIdAsync`, `GetByNameAsync`) : `Admin, Manager, Seller, Mechanic` · **ajout et modification** (`AddAsync`, `UpdateAsync`) : `Admin, Manager, Seller` · **activation et désactivation** (`EnableAsync`, `DisableAsync`, *2026-12-10*) : `Admin, Manager, Seller`, comme l'ajout et la modification · **suppression** (`DeleteAsync`) : `Admin` seul | — |
| `2.11` **Devis et commandes d'un vendeur** | Un `Seller` ne modifie que ses propres devis et commandes | Règle d'autorisation du futur schéma `Shop`, à mettre en œuvre avec ses routes |
| `2.12` **Images du stock** | Priorité basse | N'apportent rien à la démonstration |
