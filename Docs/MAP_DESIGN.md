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

**Y-sorting among characters/props:** URP 2D Renderer → Transparency Sort Mode = `Custom Axis` `(0, 1, 0)`. Lower on screen (lower Y) = in front. For standalone GameObjects (player, actors) with a `SpriteRenderer`: same Sorting Layer + same Order in Layer, Sprite Sort Point = `Pivot`, pivot at feet/bottom. **Elevation:** Y-sort does **not** cross sorting layers — `Characters_High` always draws above `Characters`. Actors switch with `ElevationSortFeel`; static prefabs (long grass, etc.) use **`PropElevationSortFeel`** with **Sorting Elevation** `0` vs `1` where they were painted. For tiles painted on an `Individual`-mode tilemap (e.g. `YSortProps`, §4): the tile's cell position already sorts correctly — **don't** change the tile sprite's pivot to Bottom, it just shifts the art within its grid cell with no sorting benefit.

---

## 1b. Hub scene Grid inventory (`SampleScene` — logged 2026-08-02)

Children of **`Grid`** (tilemaps):

| Tilemap | Sorting Layer | Order | Mode | Tiles? | Notes |
|---|---|---|---|---|---|
| `Ground` | `Ground` | 0 | Chunk | yes | Base floor (Slynyrd dirt) |
| `GroundOverlay` | `Ground` | 1 | Chunk | yes | Stairs / grass / floor decals on top of Ground |
| `GroundShadows` | `Ground` | 2 | Chunk | add | Cliff/ledge blobs on dirt+grass — under the player. **Not** a new Sorting Layer. |
| `Walls` | `Walls` | 0 | Chunk | yes | CompositeCollider2D solid walls |
| ~~`CliffFaces`~~ | — | — | — | — | **Deleted** 2026-08-05 (was empty legacy) |
| `Foreground` | `Foreground` | 0 | Chunk | yes | Elev-0 hides behind / elev-1 in front (faces, diagonal lip dirt) |
| `ForegroundOverlay` | `Foreground` | 1 | Chunk | yes | Cliff face on top of `Foreground` dirt |
| `ForegroundShadows` | `Foreground` | 2 | Chunk | add | Drop shadow on top of Overlay — **same** Sorting Layer, still under `Characters_High` |
| `High_Foreground` | `High_Foreground` | 0 | Chunk | yes | High always-on-top (above `Characters_High`) |
| `High_ForegroundOverlay` | `High_Foreground` | 1 | Chunk | yes | Detail on top of High_Foreground |
| ~~`High_ForegroundShadows`~~ | `High_Foreground` | 2 | — | **not yet** | Only when a high lip must cover elev-1 **and** needs a blob on top |
| `PropShadows` | `Shadows` | 0 | Chunk | pack props | Leftover pack-prop blobs. **Don’t delete** until those `YSortProps` are replaced. Not for cliffs. |

Not under Grid (siblings in scene):

| Object | Role |
|---|---|
| `ElevationColliders` | `CliffLow_South`, `CliffLow_West`, `CliffHigh_South`, `CliffHigh_West` |
| `ElevationZones` | Stair zones (e.g. `Zone_Stairs_Low`, …) |

**`YSortProps`:** in scene under `Grid` — boulder feet-collision pass worked 2026-08-02. For freestanding props only (§4).

### `CliffFaces`

**Deleted 2026-08-05.** Cliff/side visuals live on `Foreground` / `High_Foreground`; elevation collision is `ElevationColliders`.

Cap: **three Orders per Sorting Layer** (`base` / `Overlay` / `Shadows`). Don’t add `High_ForegroundShadows` until that case exists.

---

## 2. Which tilemap for what

| Tilemap / object | Use for |
|---|---|
| `Ground` / `GroundOverlay` / `GroundShadows` | Dirt / grass-stairs-decals / cliff-ledge floor blobs (Order 0 / 1 / 2). All under characters. |
| `Walls` | Full solid collision you never interleave with (Chunk mode + CompositeCollider is fine) |
| `YSortProps` | Rocks, boulders, freestanding props you walk past — front/behind by Y |
| `PropShadows` (retiring) | Pack-prop blobs only until custom props with baked feet-contact replace them (§4) |
| `Foreground` / `ForegroundOverlay` / `ForegroundShadows` | Always-on-top vs elev **0**, under elev **1** (Order 0 / 1 / 2) |
| `High_Foreground` / `High_ForegroundOverlay` | Always-on-top vs elev **1** (Order 0 / 1). No Shadows map yet. |
| `ElevationColliders` children | Dual cliff **physics** boxes (`CliffLow_*` / `CliffHigh_*`) |
| `ElevationZones` children | Stair (and later other) elevation triggers |

### `YSortProps` setup (required for walk-behind props)

- Under `Grid` → Rectangular Tilemap named `YSortProps`
- **Tilemap Renderer → Mode = `Individual`** (not Chunk)
- **Sorting Layer = `Characters`**, Order `0`
- `Tilemap Collider 2D` **without** CompositeCollider (unlike `Walls`)

### `GroundShadows` / `ForegroundShadows` setup (cliff & ledge blobs)

Same recipe, different Sorting Layer / Order. **No collider.**

1. Hierarchy: select **`Grid`**
2. Right-click → **2D Object → Tilemap → Rectangular**
3. Rename the new child
4. **Tilemap Renderer:** Mode = `Chunk`. **No** Tilemap Collider 2D (delete it if Unity added one)

| Name | Sorting Layer | Order | Paint |
|---|---|---|---|
| `GroundShadows` | `Ground` | **2** | Blobs on **walkable dirt/grass** (on top of `GroundOverlay`, under the player) |
| `ForegroundShadows` | `Foreground` | **2** | Blobs on a **diagonal-lip** cell (on top of `ForegroundOverlay`; elev 1 still in front) |

Do **not** add a new Sorting Layer. Do **not** add `High_ForegroundShadows` yet.

### `PropShadows` (pack leftover — don’t delete yet)

Still in the hub with stamps under pack `YSortProps` (painted 2026-10-06). **Keep the GameObject** until those props are replaced with baked-shadow custom art. Then delete the tilemap. Don’t paint new cliffs or new props here. Sorting Layer `Shadows`, Order `0`, Chunk, no collider.

---

## 3. Elevation (multi-height cliffs / stairs)

### Rules (locked)

- Discrete elev ints: **0** = low, **1** = up stairs / on lip. Reuse 0/1 per locale; only add elev 2+ if **three** heights share one view.
- **Collision:** both wall sets always exist — `CliffLow` (1–2 tiles short of visual lip) + `CliffHigh` (real lip). Actor physics layer follows elev (`Player` / `PlayerHigh`).
- **Sorting:** low under `Foreground` faces; high over them (`Characters_High`).
- **Zones:** `ElevationZone` triggers. While overlapping any zones, elev = **highest** among them (fixes stair backtrack). Leave all zones → keep last elev.
- **Spawn:** `ActorElevation` **Initial Elevation** (hub start = `0`). Scene exits / teleporters later = arrival point sets elev (don’t persist a global “always 2”).
- Scripts: `ActorElevation`, `ElevationZone`, `ElevationSortFeel`, `ElevationRules` under `Assets/Scripts/Elevation/`.
- **Combat (v2):** aggro, melee hits, and Stone leap only at **same elevation**. Enemy drops aggro if target changes height. Target Lock: minion keeps locked target across height but **no damage** until heights match (pathfinding later).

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

### Diagonal cliffs (2026-10-08)

Art can follow a Slynyrd-style set (front face + 45° sides/corners) — [Pixelblog 43](https://www.slynyrd.com/blog/2023/3/26/pixelblog-43-top-down-tiles-part-2). **Collision does not.** Do **not** put the diagonal face on `Walls` as a full cell: high elev can’t stand at the lip, and the whole tile becomes a fat wall.

**Visuals:** south **faces** still `Foreground` / `High_Foreground`. Walkable plateau **floor** that is only a floor stays on `Ground`. **Exception — diagonal / side lip** (elev 0 on one side, elev 1 on the other): that dirt+face stack uses the **Foreground sandwich** below, not `Ground`. Face tiles have **no** (or no full-cell) collider.

**Lip collision — thin strip along the diagonal, still dual elev:**

- Prefer **`PolygonCollider2D`** (or `EdgeCollider2D`) on one `CliffHigh` object and one `CliffLow` object — trace the **whole lip** in one shape (diagonals + cardinals together). Rotated thin `BoxCollider2D`s work for a short 45° run; boxes stay awkward for a mixed edge.
- `CliffHigh` = that strip on the **real lip**. Circle feet will **slide along** the diagonal. That’s what you want.
- `CliffLow` = a second strip, same angle, **1–2 tiles toward the low side** so elev 0 can tuck under the face.
- Later (already planned): paint `CliffLow` / `CliffHigh` **tilemaps** with Custom Physics Shape = thin diagonal strip (same idea as boulder feet).

**Do not** enlarge the player’s feet collider to hide sorting. Swarm crowding needs a small circle; it won’t fix Foreground overlap.

**Standing beside a diagonal face** (player hides behind the art): same rule as castle sides (§5) — **block that strip** (extra elev collider, prop, or unwalkable). Cliff faces are never Y-sorted. Stardew does this too: collision (and often bushes/fences) so you never stand in the ugly side-on pose; you walk *in front of* south faces and *on top of* the plateau, not beside the face.

Slynyrd’s drop shadows: conservative, **one light direction**, **≤1 tile** long, same length no matter how tall the wall.

**The Foreground sandwich (this is the bit that matters):**

`Characters` (elev 0) → **all** `Foreground` tilemaps, any Order → `Characters_High` (elev 1)

So dirt + face + shadow can all sit on Sorting Layer `Foreground`. Elev 0 stays **behind** the whole stack (hide to the right). Elev 1 stays **in front** of the whole stack (walk on the left). Order only stacks those stamps **on each other**, not vs the player.

**Same 16×16 diagonal-lip cell (locked 2026-10-10):**

| What | Tilemap | Sorting Layer | Order |
|---|---|---|---|
| Dirt / lip that elev 0 hides behind | `Foreground` | `Foreground` | 0 |
| Cliff face on top of that dirt | `ForegroundOverlay` | `Foreground` | 1 |
| Drop shadow on top of that face | **`ForegroundShadows`** | `Foreground` | **2** |

That third map is **not** a new Sorting Layer. It will **not** cover the elev-1 player.

**Do not** put that same-cell shadow on `PropShadows` or `GroundOverlay` — those sit under Sorting Layer `Foreground`, so the dirt/face tiles hide the shadow.

Cliff / ledge blobs:

| Cell already has… | Stamp the blob on |
|---|---|
| `Ground` + optional grass (`GroundOverlay`) | `GroundShadows` |
| `Foreground` + face (`ForegroundOverlay`) | `ForegroundShadows` |

`PropShadows` is pack-prop leftover only. Bake into the face sprite only shade on the **rocks**.

South-facing floors with no “elev 0 hides behind this dirt”: dirt on `Ground`; floor-blob on `GroundShadows`. High-elev faces that must cover someone already on elev 1: `High_Foreground` / Overlay (that **does** cover `Characters_High`). No `High_ForegroundShadows` until needed.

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

### Single-tile props

1. **Not** on `Walls` as full-height collision art
2. Paint on **`YSortProps`**
3. Sprite Editor → **Custom Physics Shape** = short strip along the **bottom** (~¼–⅓ tile) so you bump feet, not air
4. **Don't touch Pivot** — for single-cell tiles on `YSortProps` (Individual mode), Y-sort works with the default/Center pivot. Changing pivot to Bottom just shifts the art within its grid cell (looked like the boulder "moved") with no sorting benefit. Confirmed 2026-08-05.
5. South of prop → in front; north → behind

### Multi-tile props (2-tall, 2×2, etc.) — confirmed 2026-08-05

Painting the boulder as separate 16×16 tiles **cannot** Y-sort as one object — each cell sorts/collides alone, so the player pops in front of the upper tile(s). There is no “group these tiles” switch on the tilemap.

**Fix: one oversized sprite → one tile (same recipe as single-tile after that).**

1. Sprite Editor on the sheet — **keep** existing 16×16 slices (other maps may use them).
2. **Add a new rect** over the whole boulder (overlapping rects are fine): 2-tall → `16×32`; 2×2 → `32×32`.
3. On that new sprite only:
   - **Custom Physics Shape** = short strip along the **bottom of the whole boulder**
   - **Pivot = Bottom** (or Bottom-Center) — unlike single-cell tiles, this *does* matter so the art grows up from the feet cell and the sort point sits at the base
4. Make a Tile from that one sprite; paint **once** on `YSortProps` on the **south / feet** cell. Sprite draws larger than one cell; collision + Y-sort are one unit.

### Prop shadows

Actors use a child `Shadow` / `BlobShadow` on Sorting Layer `Shadows` (`basic_shadow`, etc.). Tilemap tiles have **no child hierarchy**, so that pattern does not apply to painted props.

**How Stardew does it:** mostly **baked into the art** — a soft dark oval painted into the bottom of the tree/bush/rock sprite itself. Not a second runtime object.

**Two workflows that fit this project:**

| Approach | How | Pros | Cons |
|---|---|---|---|
| **A. Bake into the prop sprite** (Stardew-like) | In Aseprite, paint a soft dark ellipse into the feet of the boulder sprite (same PNG / oversized rect). | One paint; always aligned; zero setup | Shadow lives on `Characters` with the prop (Y-sorts with it), not on `Shadows` under everyone |
| **B. Separate `PropShadows` tilemap** (matches actors) | Setup above + paint a blob under each prop’s feet cell. | Same ground-shadow layer as Player/minions; characters always draw over prop shadows | Two paint passes; keep blob aligned when you move a boulder |

**Locked practice (updated 2026-10-10):**
- **New custom** boulders / trees / totems: **A** — small contact shade baked at the feet in Aseprite. Keep it small so it doesn’t stick far south. Player standing in front draws over it (does not stain the player). Don’t stamp `PropShadows` on those.
- **Pack props still on the hub:** keep **B** / `PropShadows` until you replace those `YSortProps`. Then delete the `PropShadows` tilemap. Don’t delete it early — the hub still has those stamps.
- **Player / Stone / Rat:** child blob on Sorting Layer `Shadows` (they hop / dodge). Unrelated to `GroundShadows` / `ForegroundShadows` tilemaps.
- **Cliffs / ledges:** `GroundShadows` or `ForegroundShadows` (§3) — never `PropShadows`.

Do **not** try to attach a `Shadow` child to a painted tile — tiles aren’t GameObjects. Prefab/GameObject-brush props can use the actor `Shadow` child pattern if you ever place unique props that way.

**Workflow:** finish **recolour / final tilesheet** in Aseprite **before** investing in Custom Physics Shapes and custom pivots — reimport often wipes that work.

---

## 5. Castle / building walls — design around, don't Y-sort

**Rule (locked 2026-08-04): building wall sides are never Y-sorted.** Y-sort is for freestanding props (§4) only.

| Part | Approach |
|---|---|
| South face (stand under) | Tiles on `Walls` — player always draws in front. Collision on `Walls` as normal. |
| Wall sides (east/west) | **Block the approach:** props/collision along the strip beside the wall so the player can never stand level with the side tiles. With that spot unreachable, `Walls` vs `Foreground` on the side tiles doesn't matter — use whichever reads right. |
| Sides the player can't reach anyway | `Foreground` is fine |

**Rejected 2026-08-04: pivot / duplicate-sprite-rect Y-sort for building wall sides — do not propose again.** Walk-behind wall sides are cut from the game; approaches get blocked instead.

---

## 6. Elevation vs Y-sort (don’t confuse them)

| System | Solves |
|---|---|
| **Elevation** (0/1 + cliff layers) | Two heights on the **same cliff** — tuck under face vs stand on lip; dual collision |
| **Y-sort** (`YSortProps` / Characters) | Same height plane — walk south/north of a rock or building facade |

A boulder on flat ground needs Y-sort, not elevation. A cliff lip needs elevation. Building wall sides get neither — design around them (§5).

---

## 7. Hub checklist (current practice)

- [x] Hub recolour in place: `FD_Mountains`, Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props` (§8)
- [x] Sorting stack: … `Foreground` → `Shadows_High` → `Characters_High` → `High_Foreground`
- [x] Hub Grid tilemaps logged (§1b); `High_Foreground` + `High_ForegroundOverlay` in use
- [x] Delete empty `CliffFaces` (optional cleanup)
- [x] Player: `ActorElevation` + `ElevationSortFeel` (shadow layers wired)
- [x] Cliff dual colliders + stair zones verified (south / west as painted)
- [x] `YSortProps` started — boulder feet physics shape pass worked
- [x] Multi-tile props: oversized single sprite + feet physics shape (confirmed 2026-08-05)
- [x] Prop shadows: `PropShadows` on `Shadows` + `basic_shadow` tiles under prop feet (setup 2026-08-05; hub props painted 2026-10-06)
- [x] Castle SE corner: move corner tiles `Foreground` → `Walls` + block the east-side approach (§5)
- [x] Hub layout with recoloured tiles
- [ ] Replace already-placed hub pack tiles with custom Aseprite versions (§8) — packs are temporary layout stand-ins only
- [x] Custom stone **ground** variants: quiet-majority mix + Random Brush (`MAP_DESIGN.md` §8 Ground floors) — done 2026-10-06
- [ ] Upper side walls that never need “underneath” → `Foreground` / `High_Foreground` as appropriate
- [x] Elevation v2: per-actor elev on Stone/Rat + same-elev combat/aggro (`ElevationRules`; Target Lock may chase cross-height, no damage until matched)

---

## 8. Tile art workflow (Aseprite → Unity)

**Locked 2026-10-06:** env art is **custom**, drawn as needed. Packs stay only so the **already-painted hub layout** isn’t lost while you swap. Don’t paint new rooms from ElvGames / Kenney once a custom tile exists for that job. GDD §11 / §12.

**Don’t** put env tiles under `Art/Sprites/` — that folder is for characters / FX (`Player`, `Minions`, combat sparks, etc.).

**Do** grow your own area sheet:

```
Assets/Art/Tiles/Hub/          ← your custom hub set (not a pack recolour long-term)
  HubTiles.png                 ← export from Aseprite
  HubTiles.aseprite            ← source, keep next to PNG
  Tile Assets/                 ← Unity .asset tiles
  HubPalette.prefab            ← Tile Palette
```

Bought packs stay in `Assets/ElvGames/` (etc.) as **temporary stand-ins**. When a cell is replaced, paint the custom Tile over that cell (or overwrite — see below). Later areas: `Art/Tiles/<AreaName>/`.

### New custom tiles (default from here)

1. Draw in Aseprite on your sheet (16×16 grid; oversized props can be one sprite, e.g. 32×32 / 48×16).
2. Export PNG → `Assets/Art/Tiles/Hub/` (or the area folder).
3. Import: **Sprite Mode = Multiple** (if sheet) or **Single** (one oversized prop PNG), **PPU = 16**, **Filter = Point**, **Compression = None**. Slice 16×16 only for grid tiles. Oversized: Pivot = **Bottom**, Custom Physics Shape at feet (§4).
4. **Window → 2D → Tile Palette** → `HubPalette` (create if needed, save inside `Art/Tiles/Hub/`).
5. Drag the sprite into the palette (Unity makes a Tile asset).
6. Paint on the correct tilemap (`Ground`, `GroundOverlay`, `GroundShadows`, `Foreground` / Overlay / Shadows, `YSortProps`, …). Custom props: bake feet-contact in Aseprite — don’t use `PropShadows`.

Palette = the paintbrush UI. PNG = the pixels.

**Palettes:** one (or two) per **location** (`HubPalette`), not per layer. Group ground / walls / props as **rows inside** the tray. One `.aseprite` per **tile family** is fine (`StoneGround.aseprite`, `Castle.aseprite`, `StoneProps.aseprite`) — export each PNG and drag into the same hub palette.

### Ground floors (variants + random paint) — logged 2026-10-06

Judge the floor in **Play Mode** (Stone standing on a big patch), not at 800% in Aseprite.

**Value (lightness):** outdoor mountain dirt ≈ **one step darker than the Stone minion** so he still reads as a character. Full-dark = caves / interiors. Full-light (same as or lighter than the minion) = he melts into the dirt. Prop blob shadows should still show; if they vanish, the floor is too dark.

**Texture:** a whole map of tiny grains/pebbles is visual static (fights characters, worse Pixel Perfect shimmer). Most cells should be **quiet**. Hub stone dirt (2026-10-07): sparse **clumps** (e.g. 2×2 / L of dark pixels, one lighter pixel on the **top-left** of some clumps only), **not** identical stamps every tile. Mix ~5 tiles with one clump, ~2 with two, ~2 with none; optional 1px unlit dots. Shuffle clump **position**, vary shape slightly.

**Sheet:** e.g. 48×48 (3×3 of 16×16). Tiled Mode on a **16×16** canvas tests one tile wrapping with itself. Grow the canvas (anchor top-left) for variants; Tiled Mode on 48×48 repeats the whole 3×3 (good for a mixed patch). **Snap to Grid off** while drawing pixels (it jumps 16px). Copy the quiet tile into neighbour cells and change a little.

**Export:** **File → Export → Export as…** PNG of the whole canvas (not nine files, not Export Sprite Sheet). No padding. Unity: Multiple, PPU 16, Point, no compression → Sprite Editor → Grid 16×16 → nine tiles. Empty cells become blank slices — don’t drag those.

**Mix on the map (Random Brush)** — 2D Tilemap Extras. There is **no** Weighted Random Tile in this Unity extras version.

1. **Window → 2D → Tile Palette** (full window, not only the Scene overlay). Drag the bottom **Brush Inspector** up if it’s collapsed.
2. **Brush** dropdown → **Random Brush** (or **Shift+B** to cycle).
3. Enable **Pick Random Tiles** and **Add To Random Tiles**.
4. **Pick** tool (**I**) — click tiles into the pool. Use **more quiet than busy** (e.g. 6–7 quiet, 2–3 busy; you can pick the same quiet tile more than once).
5. **Paint** (**B**) on **`Ground`**.

Extra gravel later: sparse stamps on **`GroundOverlay`**, not more noise on every floor cell.

**Footpaths:** same idea as other pixel games — a quieter, slightly different dirt/stone strip on **`GroundOverlay`** (so it sits on top of the random floor, not a second `Ground` fight). Start with a **centre** path tile (few variants, Random Brush). Edge/corner pieces later when a centre-only path looks too square. Still muted; not busy pebble noise.

### Keep the current map while swapping (two tricks)

**A. Same-size 16×16 replacement (layout updates in place)**  
If your custom pixel art is the **same canvas and slice layout** as the pack PNG, you can still overwrite  
`Assets/ElvGames/Fantasy Dreamland/Tilesets/Mountains/FD_Mountains.png`  
(keep `.meta`). Painted cells stay; art changes. Use this only as a **bridge**. Goal is still your `HubTiles` sheet + palette, then stop using the pack.

**B. New composition (taller door, one-piece boulder, totem)**  
Cannot overwrite a pack slice. Make a custom Tile, erase the old pack stamps, paint the new tile on the **same feet / door cell** so the room layout stays.

**Do not** Select-All pack sprites into a new palette — that loses the pack’s object layout.

Old recolour backups (2026-08-02): `Art/Tiles/RecolouredTiles/<Area>/_backup_original/` — `FD_Mountains`; Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props` (not old non-Reborn `FD_Castle`).

---

## 9. Related docs

- `GameDesignDocument.md` §11 — elevation lock + v2 intent; **custom env tiles** lock (2026-10-06)
- `NAMING_CANON.md` — `ActorElevation`, `CliffLow` / `CliffHigh`, `Characters_High`, etc.
- `COMPONENT_CHECKLIST.md` — where to mount elevation scripts
- `SESSION_NOTES.md` — current session next step
- `GAME_LORE.md` — story bible (area seats / cores vs slavers)
