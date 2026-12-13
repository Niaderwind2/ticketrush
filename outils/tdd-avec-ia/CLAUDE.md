# Règles de travail sur TicketRush

On travaille en TDD. Les tests sont écrits par un humain avant le code : ils sont la spécification.

- Tu ne modifies jamais un fichier du dossier `tests/`. Si un test te paraît faux, tu t'arrêtes et tu expliques pourquoi.
- Ton travail est de faire passer les tests rouges en modifiant uniquement `src/`.
- Avant de proposer une correction, lance `dotnet test` et cite les tests qui échouent.
- Après ta correction, relance tous les tests et montre le résultat.
- Une règle métier qui doit tenir sur plusieurs serveurs ne peut pas reposer sur la mémoire d'un seul processus.
