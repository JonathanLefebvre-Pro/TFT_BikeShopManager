# 📐 BikeShopManager : Diagrammes de la base de données

Diagrammes du schéma de la base, générés à partir des scripts d'init `Database/init/init_*.sql`.

> [!NOTE]
> La description des tables, des conventions et des règles métier se trouve dans la [documentation de la base de données](../readme.md).

## 📑 Sommaire

- [📂 Fichiers](#-fichiers)
- [🔄 Régénérer après une modification du SQL](#-régénérer-après-une-modification-du-sql)
- [📏 Conventions](#-conventions)

## 📂 Fichiers

| Fichier | Ouvrir avec |
|---|---|
| `schema.drawio` | [diagrams.net](https://app.diagrams.net) (*File → Open from → Device*) ou l'extension VS Code **Draw.io Integration** (`hediet.vscode-drawio`). 4 onglets : vue d'ensemble, puis un onglet par schéma (Persons, Stock, Shop). |
| `schema.dbml` | [dbdiagram.io](https://dbdiagram.io/d) : coller le contenu dans l'éditeur. |
| `GenerateDiagrams.cs` | Le générateur des deux fichiers ci-dessus (voir la section suivante). |

## 🔄 Régénérer après une modification du SQL

```bash
dotnet run Database/Diagrams/GenerateDiagrams.cs
```

Pour une nouvelle table, l'ajouter dans `Config.Layout` (sa position dans draw.io). Le script s'arrête avec un message si une table n'y est pas.

## 📏 Conventions

- **PK** clé primaire · **FK** clé étrangère · **UQ** unique.
- **FK?** en rouge, avec un trait rouge en pointillés : la colonne fait référence à une autre table mais **aucune contrainte FOREIGN KEY** n'existe dans le SQL. Ces colonnes sont listées dans `Config.ImplicitRefs`.
