# Project : Backend - Infrastructure - Test

> [!NOTE]
> Ce projet est **vide pour l'instant** : il ne contient qu'un test d'exemple (`Services/UnitTest1.cs`) et ne référence pas encore le projet `BikeShopManager.Infrastructure`.

Il est prévu pour tester les repositories Dapper. Ces tests demanderont une vraie base SQL Server, puisque les autres projets de test remplacent les repositories par des *fakes* et n'exécutent jamais de SQL.

En attendant, les requêtes SQL des repositories se vérifient à la main dans Scalar, avec la [checklist des tests Scalar](../docs/tests/scalar-checklist.md).
