# Map Design — Elevation, Sorting & Collision

Day-to-day **how to paint maps** so height, tuck-behind, and walk-around props look right.  
Design locks live in `GameDesignDocument.md` Section 11. Script names live in `NAMING_CANON.md`. Mount points in `COMPONENT_CHECKLIST.md`.

---

## 1. Sorting Layer stack (bottom → top)

Project Tags and Layers (as of hub scene):

| Layer | Job |
|---|---|
| `Ground` | Floor tiles |
| `Walls` | Solid blockers you never walk “behind” |
| `Shadows` | Blob shadows at elev **0** |
| `Characters` | Actors + Y-sorted props at elev **0** |
| `Foreground` | Always covers elev-0 characters (cliff faces, side walls at ground height) |
| `Shadows_High` | Blob shadows at elev **≥1** |
| `Characters_High` | Actors at elev **≥1** |
| `High_Foreground` | Always covers elev-1 characters (roofs / high facades / high cliff faces) |

**Elevation sorting:** `ElevationSortFeel` switches body `Characters` ↔ `Characters_High` and shadow `Shadows` ↔ `Shadows_High`. Low cliff faces → `Foreground`; high cliff/roof faces → `High_Foreground`.

**Y-sorting among characters/props:** URP 2D Renderer → Transparency Sort Mode = `Custom Axis` `(0, 1, 0)`. Lower on screen (lower Y) = in front. Requires same Sorting Layer + same Order in Layer, Sprite Sort Point = `Pivot`, pivot at feet/bottom.

---

## 1b. Hub scene Grid inventory (`SampleScene` — logged 2026-08-02)

Children of **`Grid`** (tilemaps):

| Tilemap | Sorting Layer | Order | Mode | Tiles? | Notes |
|---|---|---|---|---|---|
| `Ground` | `Ground` | 0 | Chunk | yes | Base floor |
| `GroundOverlay` | `Ground` | 1 | Chunk | yes | Stairs / floor decals on top of Ground |
| `Walls` | `Walls` | 0 | Chunk | yes | CompositeCollider2D solid walls |
| `CliffFaces` | `Characters` | 0 | Individual | **empty** | Legacy — safe to **delete** |
| `Foreground` | `Foreground` | 0 | Chunk | yes | Low always-on-top (cliff faces, upper sides) |
| `ForegroundOverlay` | `Foreground` | 1 | Chunk | **empty** | Reserved overlay above Foreground |
| `High_Foreground` | `High_Foreground` | 0 | Chunk | yes | High always-on-top (above `Characters_High`) |
| `High_ForegroundOverlay` | `High_Foreground` | 1 | Chunk | yes | Detail on top of High_Foreground |

Not under Grid (siblings in scene):

| Object | Role |
|---|---|
| `ElevationColliders` | `CliffLow_South`, `CliffLow_West`, `CliffHigh_South`, `CliffHigh_West` |
| `ElevationZones` | Stair zones (e.g. `Zone_Stairs_Low`, …) |

**`YSortProps`:** Max started this 2026-08-02 (boulder feet-collision pass worked). Confirm it still exists under `Grid`; use for SE castle corners next (`SESSION_NOTES.md`).

### `CliffFaces` — delete?

**Yes.** It’s empty; cliff/side visuals live on `Foreground` / `High_Foreground` now. Elevation collision is the `ElevationColliders` boxes, not this tilemap. Delete the GameObject when you like — no script depends on it.

`ForegroundOverlay` is also empty; keep if you want a spare “on top of Foreground” paint layer, or delete if you prefer less clutter.

---

## 2. Which tilemap for what

| Tilemap / object | Use for |
|---|---|
| `Ground` / `GroundOverlay` | Floors, stairs visuals, decals under characters |
| `Walls` | Full solid collision you never interleave with (Chunk mode + CompositeCollider is fine) |
| `YSortProps` | Rocks, boulders, castle **sides/facades** you walk past — front/behind by Y *(add when needed)* |
| `Foreground` / `ForegroundOverlay` | Always-on-top vs elev **0** (Order 0 / 1) |
| `High_Foreground` / `High_ForegroundOverlay` | Always-on-top vs elev **1** (Order 0 / 1) |
| `ElevationColliders` children | Dual cliff **physics** boxes (`CliffLow_*` / `CliffHigh_*`) |
| `ElevationZones` children | Stair (and later other) elevation triggers |

### `YSortProps` setup (required for walk-behind props)

- Under `Grid` → Rectangular Tilemap named `YSortProps`
- **Tilemap Renderer → Mode = `Individual`** (not Chunk)
- **Sorting Layer = `Characters`**, Order `0`
- `Tilemap Collider 2D` **without** CompositeCollider (unlike `Walls`)

---

## 3. Elevation (multi-height cliffs / stairs)

### Rules (locked)

- Discrete elev ints: **0** = low, **1** = up stairs / on lip. Reuse 0/1 per locale; only add elev 2+ if **three** heights share one view.
- **Collision:** both wall sets always exist — `CliffLow` (1–2 tiles short of visual lip) + `CliffHigh` (real lip). Actor physics layer follows elev (`Player` / `PlayerHigh`).
- **Sorting:** low under `Foreground` faces; high over them (`Characters_High`).
- **Zones:** `ElevationZone` triggers. While overlapping any zones, elev = **highest** among them (fixes stair backtrack). Leave all zones → keep last elev.
- **Spawn:** `ActorElevation` **Initial Elevation** (hub start = `0`). Scene exits / teleporters later = arrival point sets elev (don’t persist a global “always 2”).
- Scripts: `ActorElevation`, `ElevationZone`, `ElevationSortFeel` under `Assets/Scripts/Elevation/`.

### Physics layers (collision matrix)

Uncheck only what’s needed (v1):

- `Player` × `Minions`
- `PlayerHigh` × `Minions`
- `CliffLow` × `PlayerHigh`
- `CliffHigh` × `Player`
- `CliffHigh` × `Minions`
- `CliffHigh` × `Enemies`

Keep checked: `Player` × `CliffLow`, `PlayerHigh` × `CliffHigh`, actors × `Default` walls, etc.

### Dual cliff boxes (per cliff stretch)

1. Parent `ElevationColliders`
2. `CliffLow_*` — Layer `CliffLow`, solid `BoxCollider2D`, 1–2 tiles short of lip
3. `CliffHigh_*` — Layer `CliffHigh`, solid box at real lip  
Clear overlapping `Walls` collision on that lip so you don’t fight a third wall.

### Stairs

1. Parent `ElevationZones`
2. Low tread: trigger + `ElevationZone` elev `0`
3. High tread: trigger + `ElevationZone` elev `1`  
Overlap OK. Dodge updates elev as soon as a zone fires.

### Faster authoring later (not built yet)

- Paint `CliffLow` / `CliffHigh` **tilemaps** instead of hand boxes
- Prefab “cliff kit”: low wall + high wall + optional stair zones, duplicate along a cliff

---

## 4. Tall props (boulders, trees) — Stardew-style

**Looks ≠ collision.** Stardew: small footprint collision + tall art that Y-sorts with the player (`Front` layer). Same idea here.

1. **Not** on `Walls` as full-height collision art
2. Paint on **`YSortProps`**
3. Sprite Editor → **Custom Physics Shape** = short strip along the **bottom** (~¼–⅓ tile) so you bump feet, not air
4. Pivot = **Bottom** (feet)
5. South of prop → in front; north → behind

**Workflow:** finish **recolour / final tilesheet** in Aseprite **before** investing in Custom Physics Shapes and custom pivots — reimport often wipes that work.

---

## 5. Castle walls — south face vs east/west vs SE corner

| Part | Approach |
|---|---|
| South face (collide with bottom, stand under) | Collision on `Walls` or feet shapes; art that must Y-sort with player → `YSortProps` |
| Upper east/west sides you never stand “under” | `Foreground` is fine — always cover when walking up the side |
| **SE/SW corner bottom tiles** (y1–y2 east/west) | **Not** Foreground (hides player when standing underneath). **Not** Walls-only (player pops in front when walking up the side). → **`YSortProps` + pivot nudged south** |

### SE corner pivot trick

Problem: beside the tile (same row) Y-sort ties → player often draws in front of the wall.

1. Erase those tiles from `Foreground` / `Walls`
2. Paint on `YSortProps`
3. Sprite Editor → Pivot **Custom** → bottom center, then nudge **slightly further south** (below the art OK)
4. Tune: still pop in front on the east side → pivot further south; head hides when underneath → pivot back up a little

Collision for those tiles can stay full 16×16 if you want — this is a **sort** fix.

---

## 6. Elevation vs Y-sort (don’t confuse them)

| System | Solves |
|---|---|
| **Elevation** (0/1 + cliff layers) | Two heights on the **same cliff** — tuck under face vs stand on lip; dual collision |
| **Y-sort** (`YSortProps` / Characters) | Same height plane — walk south/north of a rock or building facade |

A boulder on flat ground needs Y-sort, not elevation. A cliff lip needs elevation. Castle SE corner needs Y-sort (+ low pivot), not Foreground.

---

## 7. Hub checklist (current practice)

- [x] Hub recolour in place: `FD_Mountains`, Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props` (§8)
- [x] Sorting stack: … `Foreground` → `Shadows_High` → `Characters_High` → `High_Foreground`
- [x] Hub Grid tilemaps logged (§1b); `High_Foreground` + `High_ForegroundOverlay` in use
- [ ] Delete empty `CliffFaces` (optional cleanup)
- [x] Player: `ActorElevation` + `ElevationSortFeel` (shadow layers wired)
- [x] Cliff dual colliders + stair zones verified (south / west as painted)
- [x] `YSortProps` started — boulder feet physics shape pass worked
- [ ] Castle SE corner tiles: Y-sort + south-nudged pivot (**next** — see §5 / `SESSION_NOTES`)
- [ ] Upper side walls that never need “underneath” → `Foreground` / `High_Foreground` as appropriate
- [ ] Elevation v2: minions/enemies + same-elev combat (GDD §11)

---

## 8. Tile art workflow (Aseprite → Unity)

**Don’t** put env tiles under `Art/Sprites/` — that folder is for characters / FX (`Player`, `Minions`, combat sparks, etc.).

**Do** mirror the Tiny Dungeon layout for your own hub set:

```
Assets/Art/Tiles/Hub/          ← your recoloured pack for this area
  HubTiles.png                 ← export from Aseprite (or .aseprite + export)
  HubTiles.aseprite            ← optional source, keep next to PNG
  Tile Assets/                 ← Unity .asset tiles (auto-created when you fill a palette)
  HubPalette.prefab            ← Tile Palette (created in Tile Palette window)
```

Bought packs stay in their own folders (e.g. `Art/Tiny Dungeon/`, Fantasy Dreamland if imported). Recolours you own → `Art/Tiles/<AreaName>/`.

### Steps

1. Recolour in Aseprite → **File → Export** PNG (keep grid 16×16; one sheet is fine).
2. Drop PNG into `Assets/Art/Tiles/Hub/` (create folders in Unity or Explorer).
3. Import: **Sprite Mode = Multiple** (if sheet), **PPU = 16**, **Filter = Point**, **Compression = None** → Sprite Editor → Slice by grid 16×16 → Apply.
4. **Window → 2D → Tile Palette** → Create New Palette → save as `HubPalette` **inside** `Art/Tiles/Hub/`.
5. Drag sliced sprites into the palette (Unity makes Tile assets — park them in `Tile Assets/` if it asks / you reorganize).
6. Paint the scene with that palette. Do **Custom Physics Shape / custom pivots** only after this sheet is final.

Palette = the paintbrush UI. PNG = the pixels. They live in the **same area folder**, not under `Sprites`.

### Fastest path when the map is already painted (ElvGames / any pack)

**Do not** Select-All sprites into a new palette — that loses the pack’s object layout (e.g. 2×2 boulder shown whole).

1. Recolour the sheet in Aseprite (**same canvas size** as the pack PNG).
2. Overwrite the pack texture in place, e.g.  
   `Assets/ElvGames/Fantasy Dreamland/Tilesets/Mountains/FD_Mountains.png`  
   Keep the `.meta`. Leave the `.prefab` palette alone.
3. Unity refreshes → organised palette + **all already-painted tiles** update.

Backup under `Art/Tiles/RecolouredTiles/<Area>/_backup_original/` before overwrite.  
Done 2026-08-02: `FD_Mountains`; Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props` (not old non-Reborn `FD_Castle`).

---

## 9. Related docs

- `GameDesignDocument.md` §11 — elevation design lock + v2 intent (per-actor, same-elev combat)
- `NAMING_CANON.md` — `ActorElevation`, `CliffLow` / `CliffHigh`, `Characters_High`, etc.
- `COMPONENT_CHECKLIST.md` — where to mount elevation scripts
- `SESSION_NOTES.md` — current session next step
