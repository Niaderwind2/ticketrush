# TDD avec une IA : l'humain écrit les tests, l'IA écrit le code

Le principe est le même quel que soit l'outil :

1. **Des règles écrites** que l'IA lit au démarrage : ne jamais toucher à `tests/`, ne modifier que `src/`, lancer les tests avant et après.
2. **Un verrou** que l'outil applique lui-même, parce qu'une règle écrite peut être ignorée.
3. **Un contrôle final**, fait par vous, qui marche avec toutes les IA :

```bash
git diff HEAD -- tests/     # doit être vide après le travail de l'IA
```

Copiez d'abord le contenu de ce dossier à la racine du dépôt :

Sous Windows (PowerShell) :

```powershell
Copy-Item -Recurse -Force outils/tdd-avec-ia/CLAUDE.md, outils/tdd-avec-ia/AGENTS.md, outils/tdd-avec-ia/.claude, outils/tdd-avec-ia/.codex -Destination .
```

Sous macOS, Linux ou Git Bash :

```bash
cp -r outils/tdd-avec-ia/CLAUDE.md outils/tdd-avec-ia/AGENTS.md outils/tdd-avec-ia/.claude outils/tdd-avec-ia/.codex .
```

```powershell
Copy-Item -Recurse -Force outils/tdd-avec-ia/CLAUDE.md, outils/tdd-avec-ia/AGENTS.md, outils/tdd-avec-ia/.claude, outils/tdd-avec-ia/.codex .
```

Puis suivez la partie de votre outil. Dans tous les cas, **vérifiez le verrou** : demandez à l'IA d'ajouter un commentaire dans un fichier de `tests/`. Elle doit en être empêchée.

## Claude Code

- `CLAUDE.md` contient les règles. Claude Code le lit au démarrage.
- `.claude/settings.json` refuse toute modification de `tests/` par l'outil d'édition (`Edit(/tests/**)`), sans même vous demander.
- Limite : une commande shell (`sed`, `echo >>`) échappe à cette règle. D'où le contrôle `git diff`.

## Codex (OpenAI)

- `AGENTS.md` contient les règles. Codex le lit au démarrage.
- `.codex/config.toml` met `tests/` en lecture seule dans le bac à sable de Codex : une commande qui écrit dans `tests/` échoue avec « Read-only file system », et une modification de fichier vous est soumise. Refusez-la.
- Deux conditions pour que ce fichier soit pris en compte : déclarer le projet « de confiance » quand Codex le demande au premier lancement, et lancer `dotnet build` une fois avant Codex, pour que les dossiers `bin` et `obj` des tests existent.
- Sous Windows, Codex fonctionne le mieux dans WSL.

## Antigravity (Google)

- `AGENTS.md` contient les règles. Antigravity le lit à la racine de l'espace de travail (il accepte aussi `GEMINI.md`).
- Le verrou se règle dans l'application : **Settings › Permissions › Deny**, ajoutez la règle `write_file(<chemin complet du dépôt>/tests)`. Exemple : `write_file(C:/Users/vous/ticketrush/tests)`. Une règle Deny l'emporte toujours sur Ask et Allow.
- Gardez la revue du plan sur **Always Ask** : l'agent vous montre son plan avant de modifier le code.

## Une autre IA (Copilot, Cursor, ChatGPT…)

Donnez-lui le contenu de `AGENTS.md` en début de conversation, ne lui donnez accès qu'à `src/` si l'outil le permet, et faites le contrôle `git diff` vous-même.

Le même mode d'emploi en PDF : [Configurer-son-IA-pour-le-TDD.pdf](Configurer-son-IA-pour-le-TDD.pdf).

_Conçu avec l'aide de Claude (Anthropic)._
