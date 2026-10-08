# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-06)

- **Elevation v1 — shipped/playable.** Player elev 0/1, dual cliff colliders, stair zones; scripts in `Assets/Scripts/Elevation/`. v2 (minions/enemies + same-elev combat) locked but not built — GDD §11 / `MAP_DESIGN.md` §3.
- **Env tiles — custom over time (locked 2026-10-06).** Draw in Aseprite as needed; replace already-placed hub pack tiles; keep ElvGames/Kenney only so the current map layout isn’t lost. No new pack painting once a custom tile exists. GDD §11 / `MAP_DESIGN.md` §8.
- **Hub recolour — done (pack still in scene as stand-in).** In-place overwrite of `FD_Mountains`, Reborn `FDR_Castle_Tiles` + `FDR_Castle_Props`; backups in `MAP_DESIGN.md` §8.
- **Y-sort props — working.** Single-tile + multi-tile oversized sprites; feet physics shape on `YSortProps` (`MAP_DESIGN.md` §4).
- **Custom stone ground — done (2026-10-06).** Quiet-majority variants + Random Brush. Recipe: `MAP_DESIGN.md` §8 Ground floors.
- **Custom props:** bake a small feet-contact shadow into the sprite (not a second `PropShadows` stamp). Pack hub props keep existing blobs.
- **Castle wall sides — resolved by design:** never Y-sorted; block the approach (`MAP_DESIGN.md` §5). Pivot/duplicate-sprite-rect recipe rejected — do not re-propose.
- **Hub layout / castle SE corner / empty `CliffFaces` cleanup — done** (Max, 2026-08-05).

---

## Next session (checklist)

1. **Diagonal cliffs:** face art on `Foreground` (no full-tile `Walls`); thin rotated/polygon `CliffHigh`+`CliffLow` along the lip; block the “stand beside the face” strip (`MAP_DESIGN.md` §3 Diagonal cliffs)
2. Then keep replacing other pack cells; missing pieces (taller door, totems, oversized boulders with baked contact shadow)
3. Later: **Elevation v2** / **Phase 3** Area 1 — when you want gameplay instead of art
4. Much later: elev writers (scene exits, teleporters, mushrooms); cliff kit tilemaps

---

## Deferred (unchanged)

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
