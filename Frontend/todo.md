# TODO

## Revue du code Angular (11/12/2026)

Une analyse du frontend a été faite à partir des recommandations de la skill `angular-developer`. Elle couvre l'organisation des fichiers, le code et les design patterns. Rien n'a encore été modifié.

Le rapport liste :

- quelques bugs concrets à corriger en priorité (navigation vers `edit/:id`, `@defer` utilisé comme état de chargement, paramètres de recherche non encodés, session mal réinitialisée) ;
- des pistes de modernisation (`httpResource`, `linkedSignal`, `strictTemplates`) ;
- la duplication à réduire dans le module Stock ;
- des incohérences de nommage et d'organisation ;
- des manques dans les tests.

Il se termine par un plan d'action en 5 étapes.

➡️ Rapport complet : [docs/angular-review-2026-12-11.md](docs/angular-review-2026-12-11.md)
