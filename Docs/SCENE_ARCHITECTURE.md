# Scene Architecture — Shared Prefabs vs. Scene Content

Source of truth for **what is shared across scenes (prefab)** and **what is scene-local (placed/painted content)**.
Goal: never hand-copy hierarchy between scenes again. Shared stuff lives in a prefab once; every scene uses that prefab.
The rule that keeps this doc current: `.clinerules/unity-scene-architecture.md`.

---

## The core rule

**Scenes are never kept in sync by copying.** Ask of any object: *"would I want edit-once-updates-every-scene?"*
- Yes → it belongs in a **prefab**.
- No (unique to this map) → it stays **scene-local**.

---

## Current state (audited 2026-12-06 — from the scene/prefab files)

| Scene | Named GameObjects | Painted tile entries | Notes |
|---|---|---|---|
| `SampleScene.unity` (Stone land / Area 1) | 31 | **4533** | Most current. Has its **own plain Grid** (not `Grid.prefab`). |
| `CastleHub.unity` | 22 | **0** | Empty map. Own plain Grid. **Missing** `ElevationColliders`, `ElevationZones`, `CliffLow/High_*`, `Zone_Stairs_*`, `ReachCursor`. |
| `GridTemplateScratchThrowaway.unity` | 18 | 0 | Uses a `Grid.prefab` instance. Has elevation objects, **missing** `ReachCursor`. |

**Prefab instances already in scenes:** `Player`, `Stone`, `AmbientGust`, `AmbientMotes_Stone_Far` (all three scenes); `Rat` (SampleScene + template); long grass (SampleScene); `Grid.prefab` (template only).

**Plain (non-prefab) objects duplicated by hand in every scene — this is where drift happens:**
`Main Camera`, `Global Light 2D`, `EventSystem`, the HUD stack (`HUD`, `Hearts`, `HeartContainer`, `YouDied`, `DefeatScreen`, `FadeOverlay`), `CommandCentre`, `ReachCursor` (SampleScene only), and the `Grid` itself in SampleScene + CastleHub.

**`Grid.prefab`** (`Assets/Prefabs/General/Grid.prefab`) = `Grid` + 11 **empty** tilemaps (`Ground`, `GroundOverlay`, `GroundShadows`, `Walls`, `Foreground`, `ForegroundOverlay`, `ForegroundShadows`, `High_Foreground`, `High_ForegroundOverlay`, `YSortProps`, `EnvironmentProps`). Already the right shape for a shared skeleton.

> Limits of this audit: names and tile counts only. Component **values** (camera settings, tilemap sorting orders, etc.) were not compared. Check `Grid.prefab` against `MAP_DESIGN.md` §1b before relying on it (Extraction step 1). `PropShadows` (mentioned in `MAP_DESIGN.md`) is not in any scene's name list.

---

## Target architecture

### Shared prefabs

| Prefab | Path | Contents | Status |
|---|---|---|---|
| `SceneCore` | `Assets/Prefabs/General/SceneCore.prefab` | One root holding: **Player** (nested `Player` prefab), **Main Camera**, **Global Light 2D**, **EventSystem**, the **HUD stack**, **CommandCentre**, **ReachCursor** | **To create** |
| `Grid` | `Assets/Prefabs/General/Grid.prefab` | Grid + empty tilemaps (skeleton) | Exists |
| `Player`, `Stone`, `Rat`, long grass, `AmbientGust`, `AmbientMotes_*` | `Assets/Prefabs/...` | Already prefabs | Exists |
| `Brazier` | `Assets/Prefabs/Environment/Brazier.prefab` | Lit stand + unlit animated `Flame` + warm Point Light 2D + `BrazierFlickerFeel`. Prefab because it is placed many times (any scene); edit it once in the prefab, never per instance. | **To create** (Max) |

**Why one `SceneCore` instead of separate Camera / UI / Player prefabs:** a prefab asset can't store a reference to an object that lives in a *different* prefab or in the scene. `CameraFollow → Target`, `PlayerHeartsHud → Health`, `DefeatHandler → DefeatScreenFeel`, etc. link these objects together. Inside **one** root prefab those links survive; split across several prefabs they'd have to be re-wired in every scene. (I haven't checked every link — Extraction step 3 is the test.)

### Scene-local (never prefab)

- **Painted tiles** in the Grid's tilemaps.
- **Elevation geometry** — `ElevationColliders` (cliff boxes), `ElevationZones` (stairs). Different per map. The scripts are shared; the placed boxes/zones are not.
- **Minions / enemies / props placed in the map** (`Stone` spawn, `Rat`, long grass, `EnvironmentProps` contents).
- **Per-scene spawn position** of the Player (an override on the `SceneCore` instance).
- **Scene doors (2026-12-11):** `ScenePortal` (doorway) + `SceneSpawnPoint` (arrival marker) objects are scene-local — different position/target per scene. Scripts are shared (`Assets/Scripts/Core/`). `CastleHub` ↔ `StoneArea1` are linked this way; both scenes must be in Build Profiles > Scene List. Player is fresh each scene (no carry-over yet).
- **Music (2026-12-12):** one `AmbientMusic` GameObject per scene, holding that scene's track. Scene-local on purpose (different track per area); the script is shared. Not in `SceneCore`. Loading a scene replaces the old track.
- **`EssenceAltar`** (`CastleHub` only) — single-use hub prop (floating glass + animated essence + halo + light + `anti shadow` floor glow, bobbed by `EssenceBobFeel`; the old `AltarBase` pedestal is being removed). The raised stone dais + white-grey grass it floats over is **painted tiles** (also scene-local). Scene-local on purpose; promote to a prefab only if a second scene ever needs it.

---

## Extraction checklist (Unity Editor — do once)

Do these in the Unity Editor so Unity rewrites every GUID/fileID itself. **Commit to git first** so there's a one-click undo.

**1. Check the Grid skeleton.** Open `Grid.prefab`; compare each tilemap's Sorting Layer / Order / Mode / collider against `MAP_DESIGN.md` §1b. Fix any mismatch **in the prefab** and save.

**2. Build `SceneCore` in `SampleScene`** (the most current scene).
1. Hierarchy → right-click → Create Empty, name it `SceneCore`, Position `0,0,0`.
2. Drag these into it as children: Player, Main Camera, Global Light 2D, EventSystem, the top-level HUD object(s), `CommandCentre`, `ReachCursor`.
3. Drag `SceneCore` into `Assets/Prefabs/General/`. (If Unity asks "Original Prefab or Variant", pick **Original Prefab**.) `SceneCore` in the Hierarchy turns blue = it's now a prefab instance.

**3. Test it.** Press Play in `SampleScene`. Walk, dodge, take damage, command a minion. The Console should show **no new warnings** (the scripts warn about missing links — see `COMPONENT_CHECKLIST.md`). If a link broke (e.g. camera doesn't follow), re-assign it inside the prefab (open `SceneCore`, assign, save), not per scene.

**4. Rebuild `CastleHub`** (cheap — it has 0 painted tiles).
1. Delete its plain copies: Player, Main Camera, Global Light 2D, EventSystem, HUD objects, `CommandCentre`, and the plain `Grid`.
2. Drag in `SceneCore` and `Grid.prefab`.
3. Move the `SceneCore` → Player to the hub spawn point.
4. Add empty `ElevationColliders` / `ElevationZones` containers (copy from `SampleScene`, delete the children).
5. Press Play.

**5. Rebuild the template scene.** Open `GridTemplateScratchThrowaway`, delete everything, drop in `SceneCore` + `Grid.prefab`, save. Consider renaming it `SceneTemplate`. New scene = duplicate it, then paint.

**6. `SampleScene`:** keep its plain Grid for now — it holds **4533 painted tiles**, so swapping it for `Grid.prefab` means moving that tile data. Only do that deliberately (optional, later). The `SceneCore` swap in step 2 is already done there.

---

## New scene recipe (after the checklist is done)

1. Duplicate the template scene (or File → New Scene, then drop in `SceneCore` + `Grid.prefab`).
2. Move the Player to the spawn point.
3. Paint tiles; add elevation boxes/zones; place enemies/props.

---

## When to update this doc

- New shared prefab, or something stops being shared → edit **Shared prefabs** / **Scene-local**.
- Scene added/removed, or a scene's drift status changes → edit **Current state**.
- Starter-kit contents change → edit **New scene recipe**.
- Do it in the same change as the architecture move.

