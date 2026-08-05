# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-08-05)

- **Elevation v1 — shipped/playable.** Player elev 0/1, dual cliff colliders, stair zones; scripts in `Assets/Scripts/Elevation/`. v2 (minions/enemies + same-elev combat) locked but not built — GDD §11 / `MAP_DESIGN.md` §3.
- **Hub recolour — done.** In-place overwrite of `FD_Mountains`, Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props`; backups + how-to in `MAP_DESIGN.md` §8.
- **Y-sort props — working.** Single-tile + multi-tile oversized sprites; feet physics shape on `YSortProps` (`MAP_DESIGN.md` §4).
- **PropShadows — working (2026-08-05).** Tilemap under `Grid`, Sorting Layer `Shadows`, no collider; paint `basic_shadow` (etc.) on prop feet cells only — not buildings. Setup in `MAP_DESIGN.md` §2 / §4.
- **Castle wall sides — resolved by design:** never Y-sorted; block the approach (`MAP_DESIGN.md` §5). Pivot/duplicate-sprite-rect recipe rejected — do not re-propose.
- **Hub layout / castle SE corner / empty `CliffFaces` cleanup — done** (Max, 2026-08-05).

---

## Next session (checklist)

1. Paint `PropShadows` blobs under all boulders / Y-sorted props already on the hub map (`MAP_DESIGN.md` §4)
2. Later: **Elevation v2** — `ActorElevation` on minions/enemies, `MinionsHigh`/`EnemiesHigh`, same-elev combat filter
3. Much later: elev writers (scene exits, teleporters, mushrooms); cliff kit tilemaps

---

## Deferred (unchanged)

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
