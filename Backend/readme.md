# Projet : Backend

## Structure
1. BikeShopManager.WebApi (Projet de démarrage)
    - [Details du projet](./BikeShopManager.WebApi/readme.md)
2. BikeShopManager.Infrastruture
    - [Details du projet](./BikeShopManager.Infrastructure/readme.md)
    - [Database description](./BikeShopManager.Infrastructure/Database/readme.md)
3. BikeShopManager.Infrastructure.Test
    - [Details du projet](./BikeShopManager.Infrastructure.Test/readme.md)
4. BikeShopManager.AppCore
    - [Details du projet](./BikeShopManager.AppCore/readme.md)
5. BikeShopManager.Domain
    - [Details du projet](./BikeShopManager.Domain/readme.md)

## Fonctionnalitées et status

### En cours de développement
1. Gestion des clients
2. Gestion des utilisateurs (employés), des roles et permissions

### A développer
1. Gestion du stock
2. Gestion des commandes
3. __**Fonctionnalitée a définir**__

## Work with DevContainer

1. In VS Code, run **Reopen in Container** (or **Rebuild and Reopen in Container**).
2. Unseal the Vault
3. Then start the app with :

```bash
dotnet watch run --project BikeShopManager.WebApi --no-launch-profile
```
4. API : https://localhost:7105/scalar

## Contrat de l'API : listes et erreurs

### Listes

Une liste sans résultat n'est pas une erreur : `GetAsync` (table vide) et `GetByNameAsync/{name}` (aucun nom correspondant) renvoient **`200 []`**. `GetByNameAsync` renvoie toujours une liste, même avec un seul résultat (les noms ne sont pas uniques pour toutes les entités). Seul un **id** inconnu renvoie `404`.

### Formats d'erreur

L'API renvoie deux formats d'erreur :

1. **`400` — validation des DTO** (format, champ obligatoire, longueur…) : un `ValidationProblem` standard, avec les erreurs regroupées par champ :

    ```json
    {
      "title": "One or more validation errors occurred.",
      "status": 400,
      "errors": { "Name": ["'Name' must not be empty."] }
    }
    ```

2. **Toutes les autres erreurs** : un objet `{ code, message }` :

    ```json
    { "code": "StockBrandError.AlreadyExists", "message": "Brand already exists !" }
    ```

    Le `code` est de la forme `<Catalogue>Error.<Type>` ; le front doit se baser sur le **type** (après le dernier `.`), pas sur le message.

### Code → statut HTTP

| Type d'erreur (`code`) | Statut | Cas |
|---|:---:|---|
| `NotFound` | `404` | id inconnu |
| `AlreadyExists` | `409` | doublon sur un champ unique |
| `ValidationError` | `422` | validateur d'entité : id référencé inconnu, mauvais domaine de catégorie, cycle… (détails dans `message`) |
| `InvalidPassword` | `400` | mauvais mot de passe actuel lors du changement |
| `AuthError.*` | `401` | identifiants ou jeton invalides |
| `Error.Exception` | `500` | erreur inattendue (ex : erreur SQL) |
| `NotInserted`, `NotUpdated`, `NotDeleted`, `NotEnabled`, `NotDisabled` | `500` | opération sans effet |

Pour une erreur inattendue (`Error.Exception`), le message est toujours générique (« An unexpected error occurred… ») : le détail de l'exception (message SQL, pile d'appels) est **uniquement écrit dans les logs** du serveur. Les exceptions non gérées par un handler sont rattrapées par `GlobalExceptionHandler`, qui renvoie la même `500`. Une requête annulée par le client n'est pas journalisée comme une erreur.

## Test project naming conventions

```
[MethodName]_[Scenario]_[ExpectedBehavior]
```

## Save appSettings.Development.json
```
"JwtSettings": {
    "Secret": "2141ce53a8880b92984a4d2496f3c2bcff5354757e30b3a4566cda137558d25a",
    "Issuer": "JwtApp",
    "Audience": "JwtAppUsers",
    "ExpirationInMinutes": 15,
    "RefreshTokenDays": 7
  },
"ConnectionStrings": {
    "DefaultConnection": "Data Source=JONATHAN\\DATAVIZ;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "TechnofuturConnection" : "Data Source=GOS-VDI406\\TFTIC;Initial Catalog=TFT_BikeShopManager_WebApi;Integrated Security=True;Trust Server Certificate=True",
    "DockerConnection" : "Server=bikeshopmanager-db;Database=BikeShopManagerWebApp;User Id=sa;Password=Test1234=;Trust Server Certificate=True"
  },
```