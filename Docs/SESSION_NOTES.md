# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Story: `GAME_LORE.md`. Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-09)

- **Lore bible:** phone-session premise is in `GAME_LORE.md` (GDD §8 points there). GitHub branch `cursor/lore-working-premise-2f81` is backup only — not merged.
- **Focus:** hub / starting-area **art** (custom tiles, cliffs, layout). No new gameplay this stretch.
- **Tilemap shadows:** add `GroundShadows` (`Ground` Order 2) + `ForegroundShadows` (`Foreground` Order 2). Hold `High_ForegroundShadows`. **Keep `PropShadows`** until pack props are replaced (still has stamps).
- **Elevation v1 — shipped/playable.** Dual cliff colliders + stairs. Diagonals: **polygon** `CliffHigh`/`CliffLow` along the lip, face art on `Foreground` not full-tile `Walls` (`MAP_DESIGN.md` §3).
- **Elevation v2 — shipped (playable).** Slice 1: dodge + damage-number layers. Slice 2: `ElevationRules`, same-elev combat/aggro; Target Lock chases cross-height, no damage until matched. Scene arrival elev / pathfinding still later.
- **Env tiles — custom over time (locked 2026-10-06).** Aseprite as needed; pack = layout stand-in only. GDD §11 / `MAP_DESIGN.md` §8.
- **Custom stone ground — done.** Quiet-majority + Random Brush; sparse pebble clumps not noise (`MAP_DESIGN.md` §8 Ground floors).
- **Custom props:** bake small feet-contact into the sprite. Pack hub props still on `PropShadows` until swapped.
- **Castle wall sides:** never Y-sorted; block the approach. Same for standing *beside* a cliff face.
- **Y-sort / hub recolour / SE corner / `CliffFaces` delete** — as before.

---

## Next session (checklist)

1. **Diagonal cliffs:** face art on `Foreground` (no full-tile `Walls`); thin rotated/polygon `CliffHigh`+`CliffLow` along the lip; block the “stand beside the face” strip (`MAP_DESIGN.md` §3 Diagonal cliffs)
2. Then keep replacing other pack cells; missing pieces (taller door, totems, oversized boulders with baked contact shadow)
3. **Phase 3** Area 1 / scene exits (set arrival elev) when ready
4. Much later: elev writers (scene exits, teleporters, mushrooms); cliff kit tilemaps

---

## Deferred (unchanged)

- Stone special **kill still knocks** — shove + knockup on killing blow, then death feel (GDD §4.2). Skipped today: `CombatKnockback` bails on `IsDead`; `Enemy` turns off RB on `Died`
- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
