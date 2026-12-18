# Préparation slides de présentation du projet

## Sommaire : 

- Présentation : 20 min
- Questions/Réponses : 10 min

## Présentation

1. Présentation personnelle
    - Prénom : Jonathan
    - Nom : Lefebvre
    - Âge : 39 ans
    - Parcours :
        - Développeur multimédia depuis 2015 (Unity - C# / Unreal - C++)
        - Pause carrière et formation dans le domaine du cycle
        - Retour au monde du développement par choix personnel : 
            - J'avais depuis 1 an et demi commencé à m'intéresser au développement web et j'ai déjà réalisé quelques projets perso ainsi qu'un petit projet pour mon ancien employeur, un petit système de gestion de pancartes d'affichage avec les spécificités techniques des vélos. (Des projets en React avec des backends Supabase et Firebase)
            - J'ai toujours aimé faire du développement logiciel, je devais juste retrouver ma voie dans ce domaine.
            - J'aime créer des outils utiles et je m'intéresse beaucoup à l'architecture logicielle.
            - Mais pour revenir au développement j'avais besoin d'une formation afin de me remettre à jour.

2. Présentation du sujet
    - Sujet : 
        - Logiciel de gestion commerciale pour les magasins de vélos

    - Origine de l'idée : 
        - Ayant travaillé comme mécanicien/vendeur dans le domaine du cycle, j'ai pu travailler avec plusieurs logiciels de gestion commerciale dont certains pas du tout adaptés à ce domaine. 
        - Les vrais logiciels adaptés ne sont pas nombreux. 

    - Pour qui : 
        - Pour les magasins de vélos indépendants, de petite à moyenne taille, en Belgique. Avec une évolution prévue pour les grandes chaînes de magasins, ayant besoin de certains services personnalisés.

    - Problème que cela résout : 
        - Les logiciels retail généralistes ne sont pas adaptés au métier du cycle
            - Suite d'outils dédiés aux besoins spécifiques de ce domaine.
        - Les acteurs spécialisés sont rares et étrangers, donc ne connaissent pas spécialement les spécificités belges.
            - Concurrents : Cycle Software (NL), Shifter (FR), Lokki (FR)
                - Cycle Software et Shifter sont déjà présents en Belgique, mais aucun acteur spécialisé n'est belge.
                - Shifter est basé sur la certification de caisse française NF525.
                - Lokki est surtout un logiciel de location (modules caisse et atelier en option).
            - Solutions généralistes adaptées au vélo : Lightspeed (CA, très présent en Belgique), Odoo.
            - Ex : Réglementations, marchés, assurances, sécurité différentes en fonction des pays
        - Les petits magasins n'ont pas le budget pour des solutions sur mesure.
            - Tarification modulaire : les nouveaux magasins démarrent à petit prix, les plus grands ajoutent les modules dont ils ont besoin.

    - Atouts :
        - Outils développés par des gens ayant une expérience professionnelle du domaine et connaissant les contraintes métier, financières, organisationnelles et techniques.
        - Solution portable et disponible sur les plateformes mobiles (téléphone, tablettes) ainsi que sur PC (Windows, Mac, Linux) ou d'autres systèmes disposant d'une connexion internet et d'un navigateur.
        - Modularité des outils

    - Objectif : 
        - Développer un logiciel métier, modulaire, adapté aux besoins de chaque magasin.

    - Fonctionnalités actuelles :
        - Authentification
        - Gestion de la clientèle
        - Gestion des employés et des rôles

    - Fonctionnalités en cours :
        - Gestion du stock

    - Fonctionnalités prévues :
        - Gestion des devis
        - Gestion des commandes
        - Gestion des bons de livraison
        - Gestion des factures, acomptes et paiements
        - Gestion de la vente comptoir

    - Fonctionnalités en plus pour le futur :
        - Gestion d'inventaire (Comptage physique)
        - Gestion du leasing de vélos
        - Gestion d'affiches commerciales et/ou de display avec détails techniques
        - Gestion des assurances
        - Gestion des locations
        - Gestion d'entrepôts
        - Gestion pour les chaînes de magasins

3. Présentation des technologies et des choix
    - Les différents sous-projets (Front/Back/DB/Vault) tournent dans des containers Docker.

    - Backend + DB + ORM
        - Microsoft .NET 10, C#, ASP.NET Core Web API
        - Microsoft SQL Server + Dapper (micro-ORM) + Container d'init
            - Utilisation de scripts SQL avec Dapper pour de meilleures performances, plus de contrôle et avoir un outil intermédiaire entre EF Core et ADO.NET pur.
            - Les données étant très relationnelles, l'utilisation de SQL plutôt que NoSQL est un choix naturel.
            - Un container d'initialisation permet de configurer la DB et de faire attendre les autres containers tant qu'elle n'est pas prête.
        - JSON Web Token (Sécurité)
            - Le refresh token dans un cookie 
                - httpOnly -> XSS
                - SameSite=Strict -> CSRF
                - Secure
                - Path=/api/Auth/
            - L'access token dans un service Angular (en mémoire, jamais dans le localStorage)
            - Utilisation d'un Security Stamp permettant d'invalider les tokens
            - Rotation et révocation des refresh tokens en DB
        - Argon2id (hashing) - Konscious.Security.Cryptography.Argon2
            - Il a gagné la Password Hashing Competition en 2015
            - L'OWASP le recommande en premier choix (Utilisation de la config minimale recommandée, m=19Mio (19456 Kio), t=2, p=1)
            - Il est résistant aux attaques par GPU et ASIC (Application-Specific Integrated Circuit)
            - Argon2id = Combine les atouts d'Argon2i et Argon2d
        - Vault OpenBao
            - Fork open source de HashiCorp Vault, qui lui est passé sous licence plus restrictive et non open source.
            - Permet de sécuriser les informations confidentielles dans un système externe dédié et protégé.
            - Intégration via VaultSharp
        - Docker 
            - Environnement de production dans des containers
            - Environnement de développement proche de l'environnement de prod
            - Fichiers Compose, Dockerfile et DevContainer
        - Clean Architecture
        - Patterns 
            - CQS (Command Query Separation) via dispatcher custom (MediatR étant passé sous licence commerciale) pour comprendre le fonctionnement
            - Options pattern (IOptions<T>) : Lie une section de configuration à une classe typée injectable, quelle que soit la source. Ex : Utilisé par le Vault via le VaultConfigurationProvider
            - Decorator : Logging ( Transactional ( Dispatcher ) )
                - Le Transactional ouvre la connexion et gère commit et rollback via le DbSession.
                - Le Logging journalise les exceptions capturées dans le Result, une fois la transaction terminée.
            - Gestion des erreurs : Les erreurs attendues passent par un Result typé, les erreurs imprévues par une exception attrapée par le GlobalExceptionHandler qui renvoie un ProblemDetails
        - Mappers
            - Conversion DTO <-> entités
            - Conversion manuelle pour plus de contrôle
            - AutoMapper étant également passé sous licence commerciale
            - Permet de mieux identifier une erreur de mapping à la compilation
        - Validateurs
            - Utilisation de FluentValidation plutôt que les DataAnnotations
            - Permet d'avoir plus de contrôle sur les validations et de séparer les objets des validations
            - Validateur pour les DTO et pour les entités (async)
        - Injection de services
            - Par réflexion manuelle : Ex, stock avec son système générique des contrôleurs aux repositories
            - Avec Scrutor
        - Logs : Serilog pour la gestion des logs
            - La configuration actuelle n'envoie que vers la console
            - Une autre configuration est possible afin d'envoyer les logs vers des fichiers ou un serveur de logs
        - Documentation d'API : OpenAPI avec Scalar
            - Modification des documents Scalar afin d'afficher des x-tagGroups.
            - Ajout de documentation via 'MicroElements.AspNetCore.OpenApi.FluentValidation'
        - HostedService
            - Seeding de l'utilisateur admin lors du startup
        - Configuration Provider
            - Fournir les données du Vault OpenBao sous forme de IOptions injectés aux différents services
        - Authorization
            - Gestion actuelle par rôles
            - Amélioration à prévoir pour utiliser des rôles et des permissions (Système plus granulaire)
        - Configuration des CORS
        - Soft delete (activer/désactiver) pour certains objets comme les clients et les employés.
        - Timestamp d'audit
            - Colonnes CreatedAt et UpdatedAt sur les tables
        - Utilisation de requêtes paginées pour la récupération des clients et des employés

    - Frontend
        - Angular 22
            - Plus structuré que d'autres stacks frontend comme React
            - Plus proche de .NET, via le côté orienté objet et l'injection de dépendances
            - Les outils pré-intégrés comme les guards, les interceptors ou le routing
            - Gestion d'état avec les signaux
        - Architecture des dossiers
            - Architecture inspirée de la Clean Architecture
        - Interceptors
            - Interception et injection des tokens (JWT) dans les requêtes envoyées par les repositories (Services)
            - Sur une erreur 401, il rafraîchit le token puis rejoue la requête
        - Guards
            - AuthGuard : Restreint l'accès si l'utilisateur n'est pas connecté
            - LoginGuard : Redirige un utilisateur déjà connecté hors de la page de login
            - RoleGuards : Filtre par rôle
        - Utilisation des services pour la communication avec l'API (Repositories) et la gestion des permissions
        - Lazy loading des routes pour un chargement à la demande et donc une application plus légère et plus rapide au chargement initial.
        - Signal Forms (production ready)
            - API plus récente que les Reactive Forms et basée sur les signaux et une validation déclarative
        - Schémas de validation
            - Ils garantissent des données correctes avant l'envoi à l'API.
            - En plus de la validation DTO et entités de l'API.
        - Composants
            - Utilisation d'une subdivision par pages et composants
            - Utilisation de composants typés pour les inputs des formulaires.
        - Design SCSS natif, mobile first, avec media queries, mixins, variables.
        - Gestion des erreurs de l'API afin d'afficher des messages d'erreur personnalisés en fonction du code d'erreur et de l'endroit où il doit être affiché.
        - Utilisation de Nginx en production via les images Docker.

    - Pas d'utilisation d'API externes.


4. Présentation de l'architecture

    - Schéma global des containers : L'ensemble est orchestré par un fichier compose principal.
        - Client (Nginx/Serveur de dev)
        - API (.NET + Dapper) + Cert HTTPS
        - DB (SQL Server)
        - DB Init (Scripts)
        - Vault (OpenBao)
        - Le fichier compose principal est surchargé par un fichier compose pour le frontend et un autre pour le Backend afin de permettre le développement dans les containers via les DevContainers.

    - Organisation du backend 
        - Clean Architecture : Domain <- AppCore <- Infrastructure <- WebApi 
        - Un projet de test par couche. (xUnit, coverlet et fakes)
            - Certains projets de test n'en ont pas encore beaucoup car j'ai fait rédiger une partie des tests avec Claude Code afin de valider ce que j'avais déjà écrit, mais je vais prendre le temps de rédiger les suivants manuellement afin de combler cette partie dans mes compétences techniques.

    - Organisation du frontend
        - Domain : Les entités
        - AppCore : Abstractions des repositories, DTO, enum et pipes
        - Infrastructure : Guards, interceptors, services et utilitaires
        - Presentation : pages, composants, mappers, formulaires (modèles et schémas de validation), directives et styles.
        - Tests : Vitest (composants, pages, mappers, services, intercepteurs et utilitaires).

    - Cycle d'une requête : Controller -> validateur DTO -> mapper -> Dispatcher (Logging et Transaction) -> Handlers -> validateur d'entité -> Repositories (Dapper) -> Result pattern -> Réponse ou ProblemDetails

    - Schéma de la DB : Ajouter une image avec le schéma drawio.

    - Pourquoi avoir une telle architecture :
        - Le domaine est indépendant du reste et ne dépend d'aucune technologie.
        - L'AppCore est principalement composé d'interfaces qui sont implémentées dans l'Infrastructure.
        - Un changement de base de données ou de librairie se fait donc facilement, et principalement dans l'infrastructure.
        - Testabilité :
            - Grâce aux interfaces, les repositories sont remplacés par des fakes dans les tests
            - Des tests d'architecture permettraient de vérifier automatiquement les règles de dépendance entre couches, au-delà des références de projets en .NET, mais également côté Angular. (Piste d'amélioration)
        - Chaque couche a une seule responsabilité
        - Le front et le back ont la même logique, ce qui est plus facile pour s'y retrouver

5. Démonstration et explications
    - Ouverture des projets (Démarrage des containers)
        - Backend
        - Frontend
    - Unseal du vault (via script)
    - Lancement du backend en devcontainer
    - Lancement du frontend en devcontainer

    1. Frontend :
        - Connexion en tant qu'administrateur
        - Présentation de la gestion des clients
            - Affichage des données d'un client existant
            - Création d'un nouveau client
            - Update d'un client existant
            - Création d'un nouveau client avec des données déja utilisées par un autre client
            - Update d'un client avec des données déja utilisées par un autre client
        - Présentation de la gestion des employés
            - Présentation du panneau avec les données de profil
            - Démonstration du remplacement de password
            - Démonstration de connexion avec un autre utilisateur (employé) avec un role différent (méchanic ou seller)
        - Présentation de la gestion du stock
            - Présentation des différents panels (avec les rôles administrateur et seller)
    
    2. Backend :
        - Présentation de l'API via Scalar
        - Connexion via Scalar
        - Démonstration de récupération de données simples (get) avec le Bearer token

    3. Présentation du code
        - Présentation de l'architecture Docker (compose, compose.devcontainer, dockerfile)
        - Présentation du code backend
            - Présentation de la hiérarchie des sous projets et dossiers (Clean Archi : Domain -> AppCore -> Infra -> WebAPI)
            - Présentation du fichier de démarrage (program.cs) et des différents services
            - Présentation du cycle d'une requête, du controlleur (stock) jusqu'au repository
            - Présentation de la différence entre l'implémentations des commandes/queries des employés/clients et du stock
            - Présentation de l'intégration du Vault via les IOptions<T> et le VaultConfigurationProvider + ConnectionExtensions
            - Présentation du seed de l'utilisateur admin via le système d'HostedService
        - Présentation du code frontend
            - Présentation de la hiérarchie des dossiers (Clean Archi : Domain -> AppCore -> Infra -> Présentation)
            - Présentation des Guards (Sur les routes)
            - Présentation des Interceptors (Auth principalement)
            - Présentation des services (Repositories et Permissions)
            - Présentation des formulaires et des validateurs
            - Présentation des pages et composants
            - Présentation du style (SCSS)



## Notes

### Pour la présentation

- Présentation puis démo
- S'assoir lors de la démo (si possible)
- Ne pas montrer les debugs dans le navigateur
- Aller plus vite dans la partie 'Qui suis-je ?'
- Répondre à la question, pourquoi le développement ?
- Rentrer moins dans les détails
- Ne pas tout lire
- Pour la démo, lancer les serveurs de dev à l'avance et déja ouvir le site, le vault et scalar

### Ajout et modifications des slides
- Clarté des schémas

- Slide 1 et 20 : Code QR pour le lien vers mon site web
- Slide 2 : Titre et sens de l'historique ?
- Slide 5 : Terme 'Métier' ?
- Slide 16 : Supprimer slide demo 3 (API/Scalar)
- Slide 10 : Corriger 'Sans License' en 'Gratuit'
- Slide 19 : Et ensuite 
    - Utiliser des procédures stockées
    - Analyse fonctionnelle
    - Ajouter la sécurité de la DB
    - Paypol
    - Kubernetes
    - Microservices

- Vérifier si possible d'utiliser deux onglets pour montrer la démo en admin et en méca en même temps

### Questions
Questions : 
 
- Pourquoi tout en un conteneur ?
- Pourquoi la Clean Architecture ?