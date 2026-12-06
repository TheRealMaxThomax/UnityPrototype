# Companion Docs

Workflow for NAMING_CANON, COMPONENT_CHECKLIST, SESSION_NOTES, and GAME_LORE companion docs.

- **Naming:** before adding/renaming a public script, inspector field, prefab reference, event, or tag constant, check `Docs/NAMING_CANON.md` and reuse existing names. If canon and code disagree, follow the code and fix canon in the same change. Update canon when adding a name future sessions must reuse. Skip for tiny private-only edits that add no new public names.
- **Component checklist:** when introducing a script Max must manually add in the Editor, check `Docs/COMPONENT_CHECKLIST.md` for an existing mount point first. Update it in the same change (GameObject/prefab, one-line "if missing" symptom, any startup warning behavior), and give editor steps in the same reply. Skip for tuning inside an existing script, static/math helpers, or non-prefab-owned runtime-spawned children.
- **Session notes:** read `Docs/SESSION_NOTES.md` at the start of a session for day-to-day continuity (where we left off, immediate next step). Update it at natural stopping points.
- **Scene architecture:** shared-prefab vs. scene-local layout lives in `Docs/SCENE_ARCHITECTURE.md`. Update it whenever a shared prefab, scene, or the new-scene recipe changes (details in `unity-scene-architecture.md`).
- **Story / lore:** full premise lives in `Docs/GAME_LORE.md`. GDD §8 is a short pointer (delivery rules + opening beat). Player-facing names also go in `NAMING_CANON.md`; code stays `Minion`.
- **Open design questions:** gameplay forks live in `Docs/GameDesignDocument.md` Section 11; story-only opens live in `GAME_LORE.md` (still-open section). Not in session notes. When Max asks what's undecided, summarize GDD §11 **and** `GAME_LORE.md` still-open first. Don't silently pick an answer for a genuinely open design fork; add it in the matching file.
