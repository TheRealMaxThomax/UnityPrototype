# Prototype (Working Title)

A top-down 2D, 16x16 pixel-art metroidvania built solo in Unity. You play a weakened overlord reclaiming a ruined castle by commanding minions (point-and-click) while dodging/parrying enemies directly. Built with the Universal 2D template.

Full design — mechanics, systems, architecture, and open decisions — lives in [`Docs/GameDesignDocument.md`](Docs/GameDesignDocument.md). Start there for anything about *what* the game is and *why*.

## Requirements

- Unity **6000.5.4f1** (Unity 6) — see `ProjectSettings/ProjectVersion.txt` for the exact version this project was created with.
- Open via Unity Hub → Add project → select this folder.

## Docs

| File | Purpose |
|---|---|
| `Docs/GameDesignDocument.md` | Game design, systems, architecture principles, phased build plan, open questions |
| `Docs/SESSION_NOTES.md` | Where development left off, immediate next step |
| `Docs/COMPONENT_CHECKLIST.md` | Scripts that must be manually added to a GameObject/prefab in the Editor |
| `Docs/NAMING_CANON.md` | Reusable names for scripts/fields/events across the project |

## AI collaboration

This project is developed with AI pairing (Cline, previously Cursor). Project-specific rules for how the agent should behave (editor ownership boundaries, coding style, script architecture, shipping discipline) live in `.clinerules/`. The older Cursor versions are kept in `.cursor/rules/` for reference only — edit the `.clinerules/` copies.

## Project structure

```
Assets/
  Scripts/    # Core, Player, Minions, Enemies, Combat, Data (by system)
  Data/       # ScriptableObject asset instances (minions, bosses, upgrades, relics)
  Prefabs/    # Player, Minions, Enemies
  Art/        # Sprites, Animations, Tiles
  Scenes/
Docs/         # Design doc + companion docs (see above)
```
