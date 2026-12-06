# Scene Architecture

Keeps `Docs/SCENE_ARCHITECTURE.md` (shared prefabs vs. scene-local content) accurate.

- **Never sync scenes by copying hierarchy.** Anything identical across scenes belongs in a prefab (see the `SceneCore` + `Grid` prefabs); anything unique to one map stays scene-local.
- **Before adding a new scene or a new cross-scene GameObject**, read `Docs/SCENE_ARCHITECTURE.md` and reuse the existing shared prefabs / new-scene recipe.
- **When something shared is added, removed, or changes scope** (new shared prefab, an object becomes scene-local, a scene is added/removed, the starter recipe changes), update `Docs/SCENE_ARCHITECTURE.md` in the same change.
- **A change to something shared goes in the prefab, once** — never fix it per scene. If a scene needs to differ, say why in the doc (scene-local or deliberate override).
- Don't trust names alone when auditing drift: note in the doc what was compared (names / counts vs. component values).
- Restructuring scenes/prefabs follows `unity-editor-ownership.md` (Max's say-so in chat required to edit `.unity` / `.prefab`; otherwise give exact Editor steps).
