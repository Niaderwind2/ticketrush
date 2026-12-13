# TDD avec Claude Code : l'humain écrit les tests, l'IA écrit le code

> Remplacé par [`outils/tdd-avec-ia`](../tdd-avec-ia/README.md), qui couvre aussi Codex et Antigravity.

Copiez le contenu de ce dossier à la racine du dépôt :

```bash
cp -r outils/tdd-avec-claude-code/.claude outils/tdd-avec-claude-code/CLAUDE.md .
```

```powershell
Copy-Item -Recurse outils/tdd-avec-claude-code/.claude, outils/tdd-avec-claude-code/CLAUDE.md .
```

- `CLAUDE.md` donne les règles de travail à Claude Code, qui le lit au démarrage.
- `.claude/settings.json` interdit à Claude Code de modifier le dossier `tests/` : la règle `Edit(/tests/**)` est refusée sans même vous demander.

Ce verrou a une limite : l'IA peut encore modifier un test par une commande shell. La vraie garantie, c'est le contrôle après coup :

```bash
git diff HEAD -- tests/     # doit être vide après le travail de l'IA
```

Avec une autre IA (Copilot, Cursor, ChatGPT…), le principe est le même : donnez-lui les règles de `CLAUDE.md` en début de conversation, et faites le contrôle `git diff` vous-même.
