# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Story: `GAME_LORE.md`. Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-15)

- **Lore bible:** `GAME_LORE.md` (GDD §8). Branch `cursor/lore-working-premise-2f81` = backup only.
- **Player palette:** wraith muted `#594680` + hero `#884dff` (`COLOUR_PALETTE.md`). Sage cloth retired. Wraith Idle/Walk in.
- **Camera:** Crop None + notches (default **416×256**; In 320×192; Out 640×352). Grid Snapping **None**. GDD §12.
- **Map art focus:** **Area 1 outside the main castle entrance** — not interior hub. Remaining: **outer castle walls**, then hub interior.
- **Stone exterior atmosphere (art direction 2026-10-20):** draw static clutter first (rubble under walls, path weeds, dead saplings). **Long grass:** prefab + `LongGrassFeel` (wobble on overlap). Banners done. **Motes (2026-10-22):** **done** — `AmbientMotes` base + `AmbientMotes_Stone_Far/_Near/_Core` variants (`Prefabs/Environment/Motes/`; faded → peak, sparse → busy; big motes `motes_3`/`_4`). **Gust:** `AmbientGustFeel` written. **v1 retry (Witchbrook):** 1–2 **long faint** streaks, staggered, middle-bright / ends-fade baked in the sprite — not a burst of short dashes. If that still looks cheap → **Stardew fallback:** long-grass wave lean + tumbling dry-grass bits (optional: bits kick out of `LongGrassFeel` tufts). Banners / little grass tiles stay on their own loop. Always-on: sparse **white Essence motes**. Sometimes: a **gust** of grit/dry-grass across the screen (Stardew-leaves analog — not real leaves). Later/optional: ground fog at wall/cliff hollows, a crow on a cliff, foot dust (GDD already lists dodge foot dust as later). Skip always-on walk-trails + always-on wind grit stacked on motes.
- **Elevation v2 — shipped.** Same-height combat/aggro; Target Lock cross-height chase (no damage until matched). Scene arrival elev + **pathfinding** — next gameplay want, not started.
- **Stone slam combat pass — shipped (playtested).** Leap tracks moving targets; `slamHitRange` whiff; lethal = knockback then damage (`KnockbackVictimLock`, `Enemy` defers RB until shove ends). GDD §4.2.
- **Tilemap / env:** custom-over-time; `GroundShadows` / `ForegroundShadows`; diagonal cliffs — `MAP_DESIGN.md` §3.

---

## Next session (checklist)

1. **Pathfinding:** NavMeshPlus (or stair steering) for cross-height Target Lock / minion routing.
2. **Art:** outer castle walls (cool grey row 5); then hub interior; pack swaps.
3. Set Main Camera Reference Resolution to **416 × 256** if it isn’t already.
4. Later: Phase 3 scene exits (arrival elev); elev teleporters/mushrooms; cliff kit tilemaps.

---

## Deferred (unchanged unless noted)

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders + **zoom notches UI**; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
- Unity API deprecation warnings cleanup (`FindObjectsByType`, etc.)
