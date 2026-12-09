# Diagrammes de la base de données

Générés à partir de `BikeShopManager.Infrastructure/Database/Db_Schema_*.sql`.

| Fichier | Ouvrir avec |
|---|---|
| `schema.drawio` | [diagrams.net](https://app.diagrams.net) (*File → Open from → Device*) ou l'extension VS Code **Draw.io Integration** (`hediet.vscode-drawio`). 4 onglets : vue d'ensemble, puis un onglet par schéma (Persons, Stock, Shop). |
| `schema.dbml` | [dbdiagram.io](https://dbdiagram.io/d) : coller le contenu dans l'éditeur. |

## Régénérer après une modification du SQL

```bash
dotnet run docs/database/GenerateDiagrams.cs
```

Pour une nouvelle table, l'ajouter dans `Config.Layout` (sa position dans draw.io). Le script s'arrête avec un message si une table n'y est pas.

## Conventions

- **PK** clé primaire · **FK** clé étrangère · **UQ** unique.
- **FK?** en rouge, avec un trait rouge en pointillés : la colonne fait référence à une autre table mais **aucune contrainte FOREIGN KEY** n'existe dans le SQL. Ces colonnes sont listées dans `Config.ImplicitRefs`.
