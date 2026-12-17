# Découpage des notes en slides

Proposition de découpage de [slides.md](slides.md) en 20 slides, plus des annexes pour les questions.

Le guide prévoit environ : 2 min pour soi, 4 min pour le sujet, 4 min pour la stack et l'architecture, puis 10 min pour la démo et le code. Les parties 3 et 4 des notes sont trop riches pour 4 minutes : l'essentiel va sur les slides, le détail va dans les **annexes** (après « Merci »), à sortir pendant les questions.

## Partie 1 : Qui suis-je (2 min)

| # | Slide | Contenu à l'écran | Visuel |
|---|---|---|---|
| 1 | **Titre** ✅ | Bike Shop Manager, sous-titre, « Jonathan Lefebvre - Projet de fin de formation », formation (.NET Cloud Computing · Technofutur TIC) | Fond bleu nuit (barre de navigation du frontend), icône de vélo sur un carré orange avec le titre et le sous-titre à sa droite, courte barre de séparation, formation dans une pastille bleu clair |
| 2 | **Mon parcours** ✅ | 2015-2022 : développeur XR et jeux (Unity C#, Unreal C++) → 2022-2026 : mécanicien et vendeur cycle (IFAPME, Decathlon, Graines de Vélo) → 2024-2026 : retour au code par le web (fiches vélo en PDF, suspensions, portfolios, CV en ligne) → 2026 : formation .NET Cloud Computing | Carte de profil avec photo (generation/assets/photo-profil.jpg) et frise verticale en 4 étapes, l'étape actuelle mise en avant |

- **À l'oral** : les motivations (notes, lignes 19 à 21).

## Partie 2 : Le sujet (4 min)

| # | Slide | Contenu à l'écran | Visuel |
|---|---|---|---|
| 3 | **Le problème** ✅ | Titre « Un métier sans outil adapté », 3 mots-clés avec 2 ou 3 mots chacun : Inadaptés (retail généraliste), Étrangers (aucun acteur belge), Coûteux (petits budgets) | 3 cartes avec icône dans un cercle orange, bandeau « Constaté sur le terrain » |
| 4 | **Cible** ✅ | Titre « Cible ». Magasins de vélos : indépendants, de petite à moyenne taille, en Belgique ; ensuite, les chaînes de magasins. Les concurrents passent à l'oral (Cycle Software, Shifter, Lokki ; Lightspeed et Odoo) | Une carte sur toute la largeur : icône de magasin et « Magasins de vélos », 3 critères avec une coche, bandeau « Ensuite : chaînes de magasins » |
| 5 | **La solution** ✅ | Titre « Un outil pensé pour le cycle ». Objectif : « Adapté à chaque magasin de vélos ». 3 atouts qui répondent aux 3 problèmes de la slide 3 : Métier (conçu sur le terrain), Belge (pensé pour la Belgique), Modulaire (payé à la carte). Le multiplateforme passe à l'oral | Bandeau bleu foncé pour l'objectif, 3 colonnes ouvertes avec icône |
| 6 | **Les fonctionnalités** ✅ | Titre « Les fondations d'abord ». Aperçu des fonctionnalités : Réalisé / En cours / Prévu / Vision. Le flux devis → commande → livraison → facture passe à l'oral | Feuille de route en 4 colonnes sur toute la hauteur, avec une pastille de statut (vert, bleu, bleu nuit, gris) |

- **À l'oral** : l'origine de l'idée (lignes 27 à 29) et la tarification modulaire.
- **Repère de temps** : environ **6 minutes** à la fin de la slide 6.

## Partie 3 : Stack et architecture (4 min, parties 3 et 4 des notes)

| # | Slide | Contenu à l'écran | Visuel |
|---|---|---|---|
| 7 | **Vue d'ensemble** ✅ | Titre « Un Compose pour les lier tous » (clin d'œil à l'Anneau unique). Les 5 conteneurs, le seul point d'entrée (:8080), le HTTPS entre le client et l'API, et « Pas encore d'API externe » | Schéma Compose avec les logos : navigateur → Client (Angular, Nginx) ⇄ API .NET ⇄ SQL Server, plus Vault OpenBao et DB Init ; « Pas encore d'API externe » en pastille grise dans l'en-tête du cadre |
| 8 | **Clean Architecture** ✅ | Titre « Le métier ne dépend de rien ». Domain ← AppCore ← Infrastructure ← WebApi / Presentation, « Dépendances vers le centre », puis 3 arguments : Flexibilité (Infra remplaçable), Testabilité (tests par couche), Même logique (back et front) | Un seul schéma en cercles concentriques pour le back et le front (seul l'anneau extérieur diffère), anneaux numérotés de 1 (Domain, au centre) à 4 (extérieur) avec une légende à gauche, arguments en colonne avec icône |
| 9 | **Le cycle d'une requête** ✅ | Titre « Un chemin unique ». Requête → Controller → validateur DTO → mapper → Dispatcher → Handler → validateur d'entité → Repository → Result, puis succès (DTO), erreur attendue (ProblemDetails) ou imprévu (GlobalExceptionHandler) | Parcours en serpentin sur 3 lignes, la ligne du milieu dans les cadres `Logging(Transactional(Dispatcher))` (Logging sur fond gris clair, comme le cadre Compose du slide 7), erreur attendue en rouge |
| 10 | **Mes choix backend** ✅ | Titre « Le contrôle avant tout ». Dapper (plutôt qu'EF Core), dispatcher maison (MediatR), mappers manuels (AutoMapper), FluentValidation (DataAnnotations), chacun avec 2–3 mots-clés ; les explications sont dans les notes | Tableau dans le style de l'app (cadre arrondi, en-tête gris, lignes alternées), colonnes « Choix », « Plutôt que » (alternative écartée dans une pastille grise) et « Pourquoi » |
| 11 | **Sécurité** ✅ | Titre « Sécurisé à chaque couche ». JWT (access token en mémoire, refresh token en cookie HttpOnly, Secure, SameSite ; rotation, Security Stamp), Argon2id selon l'OWASP, OpenBao, rôles | Flux des tokens entre Angular et l'API (4 échanges), bandeau des options du cookie, 3 cartes à droite ; 2–3 mots-clés par encadré et par carte, les détails sont dans les notes |
| 12 | **Frontend et données** ✅ | Titre « Front réactif, base relationnelle ». À gauche, Angular 22 : signals, Signal Forms, guards, composants partagés (champs, recherche, dialogue), lazy loading, SCSS mobile first. À droite, les 3 schémas SQL Server (Persons, Shop, Stock : Shop au milieu, car il référence les deux autres ; leur statut passe à l'oral), chacun résumé par son nombre de tables et 2–3 mots-clés (liste complète dans le dépôt), plus un bandeau « 3 schémas métier » (22 tables, 32 clés étrangères ; SQL Server étant imposé, pas de comparaison avec NoSQL) | 2 panneaux ; schéma simplifié redessiné depuis `schema.dbml`, avec une flèche de Shop vers chacun des deux autres schémas |

- **Repère de temps** : environ **10 minutes** à la fin de la slide 12.

## Partie 4 : Démo et code (10 min, partie 5 des notes)

Les démos se font en direct dans l'application, et le code est montré dans l'IDE : les slides servent de repères, sans extrait de code. Sur les slides 13 à 18, le titre dit le nom de la slide, et l'en-tête n'affiche que la partie.

| # | Slide | Contenu à l'écran | Visuel |
|---|---|---|---|
| 13 | **Mise en place** | Titre « Mise en place ». Les projets ouverts dans VS Code et les conteneurs lancés, l'unseal du Vault (`unseal_vault.sh`), les serveurs en mode dev dans les conteneurs, puis le navigateur (`localhost:8080`) | 4 cartes numérotées reliées par des flèches, centrées verticalement, sans bandeau |
| 14 | **Démo 1 : Employés et clients** | Titre « Démo 1 : Employés et clients ». Les deux gestions se ressemblent : les employés sont montrés en entier, les clients rapidement. Fiche employé, création et modification, remplacement du mot de passe, données déjà utilisées par un autre employé, puis connexion d'un mécanicien | Format démo : 4 cartes (Affichage, Action, Résultat, Erreur) et bandeau « Démo : connexion à l'application en tant qu'administrateur et mécanicien » (« Passage à l'application » sur la slide 16) |
| 15 | **Démo 2 : Stock** | Titre « Démo 2 : Stock ». Affichage seulement (les rôles et les formulaires sont ceux de la démo 1) : les liens entre les éléments du stock. Articles et modèles de vélos partagent marques, catégories et taux de TVA ; une unité de vélo référence son modèle et son emplacement | Schéma dans le style de la slide 7 : cadre « Partagés par les articles et les modèles » (Marque, Catégorie, Taux de TVA), puis Article, Modèle de vélo, Unité de vélo et Emplacement, avec des flèches vers l'élément référencé. Bandeau « Démo : connexion à l'application en tant qu'administrateur » |
| 16 | **Démo 3 : API** | Titre « Démo 3 : API », avec une pastille grise « Optionnel » à sa droite : à montrer s'il reste du temps après les 2 démos. Scalar et ses groupes, connexion depuis Scalar, GET avec le Bearer token, 401 sans token | Format démo |
| 17 | **Code : Backend** | Titre « Code : Backend ». Docker, Clean Architecture, `Program.cs`, cycle d'une requête du stock, stock générique ou par entité (clients, employés), Vault et `IOptions<T>`, seed de l'admin | 7 étapes numérotées en 2 colonnes (sujet et fichiers en Consolas), bandeau « Voir slides 7, 8 et 9 » |
| 18 | **Code : Frontend** | Titre « Code : Frontend ». Hiérarchie, guards, interceptors, services (repositories et permissions), formulaires et validateurs, pages et composants, SCSS | Même format que la 17, bandeau « Voir slides 8 et 12 » |

- **Repère de temps** : mise en place 0,5 min, démo de l'application 4 min, Scalar 1 min, code 4,5 min.

## Conclusion

| # | Slide | Contenu |
|---|---|---|
| 19 | **Bilan et suite** | Difficultés rencontrées (JWT, au-delà du cours ; DevContainers avec Compose ; OpenBao et `IOptions<T>` ; fonctionnalités avancées d'Angular), puis pistes, dans l'ordre : tests unitaires à réécrire soi-même, permissions granulaires, repositories simplifiés par des procédures stockées, tests d'architecture, consolider la base (reprendre le code des débuts ; `canMatch` seulement si la question est posée), puis « … » : la liste continue. Le projet n'est pas fini : c'est voulu de le montrer |
| 20 | **Merci, questions ?** | Toujours en dernier |

## Annexes (pour les questions)

| # | Sujet | Lignes des notes |
|---|---|---|
| A1 | Paramètres d'Argon2id et recommandation de l'OWASP | 93 à 97 |
| A2 | OpenBao, VaultSharp, Configuration Provider et `IOptions<T>` | 98 à 101, 109, 134-135 |
| A3 | Docker, surcharge du Compose et DevContainers | 102 à 105, 185 |
| A4 | Tests : xUnit, coverlet, fakes, Vitest, et l'usage de Claude Code | 189-190, 197 |
| A5 | Serilog, Scalar et MicroElements, HostedService | 126 à 133 |
| A6 | Soft delete, timestamps et pagination | 140 à 143 |
| A7 | Nuances : `IDbSession`, mappers dans Presentation, `canMatch` | — |

## Conseils de mise en forme

- **Des titres qui disent le message**, pas seulement le thème : par exemple « Le métier ne dépend d'aucune technologie » plutôt que « Architecture ».
- **Une idée par slide**, 5 mots-clés au maximum. Les phrases des notes vont dans les **notes d'orateur**.
- **Une identité constante, reprise du frontend** : la palette Cobalt et la police Sora, l'en-tête de partie en gris au-dessus du titre (la partie en neutral-600, le nom de la slide en neutral-500), l'orange et le bleu étant réservés au contenu (l'orange uniquement pour les icônes, comme l'accent du frontend, sans autre sens ; les erreurs en rouge), des cartes blanches à bordure neutre, des tableaux à en-tête gris et lignes alternées, des pastilles de statut, le numéro de slide en pied de page.
- **Pas d'extrait de code** dans les slides : le code est montré dans l'IDE.

## Avancement

- ✅ Slides 1 à 12 générées dans [BikeShopManager-Presentation.pptx](export/BikeShopManager-Presentation.pptx), via [build-slides.js](generation/build-slides.js) (`npm run build` depuis `generation/`).
- ✅ Slides 13 à 18 (démo et code) générées selon la partie 5 des notes.
- 🟡 Conclusion :
  - **Bilan et suite** (19) : 2 panneaux, « Difficultés » (JWT, DevContainers avec Compose, OpenBao et `IOptions<T>` ; fonctionnalités avancées d'Angular) et « Et ensuite »
  - **Merci** (20) : même composition que le titre, « Merci ! », « Des questions ? », nom et site
