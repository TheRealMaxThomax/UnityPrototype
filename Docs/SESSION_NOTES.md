# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Story: `GAME_LORE.md`. Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-11)

- **Lore bible:** `GAME_LORE.md` (GDD §8). Branch `cursor/lore-working-premise-2f81` = backup only.
- **Map art focus:** **Area 1 outside the main castle entrance** — not interior hub. Scene art mostly done; remaining: **castle** block + **wraith/ghost player** sprite.
- **Elevation v2 — shipped.** Same-height combat/aggro; Target Lock cross-height chase (no damage until matched). Scene arrival elev + **pathfinding** — next gameplay want, not started.
- **Stone slam combat pass — shipped (playtested).** Leap tracks moving targets; `slamHitRange` whiff; lethal = knockback then damage (`KnockbackVictimLock`, `Enemy` defers RB until shove ends). GDD §4.2.
- **Tilemap / env:** custom-over-time; `GroundShadows` / `ForegroundShadows`; diagonal cliffs — `MAP_DESIGN.md` §3.

---

## Next session (checklist)

1. **Pathfinding:** NavMeshPlus (or stair steering) for cross-height Target Lock / minion routing.
2. **Art:** castle entrance; wraith player sprite; pack swaps in Area 1 scene.
3. Later: Phase 3 scene exits (arrival elev); elev teleporters/mushrooms; cliff kit tilemaps.

---

## Deferred (unchanged unless noted)

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
- Unity API deprecation warnings cleanup (`FindObjectsByType`, etc.)
