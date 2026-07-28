# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## This session (2026-07-28) — wrapped

**Shipped / playable**

- **Hold-to-reveal HP bars** — hold **Left Shift**; Editor wired + verified.
- Special charge **`4/10`** text deferred.

**Design locked (same day)**

- **Castle-centred radial world** — GDD §11.
- **Forced day/night pressure dropped** — GDD §7.
- **Multi-height elevation** — sorting + **per-elevation collision in v1** (low: wall 1–2 tiles short of cliff lip so you tuck behind the face; high: wall at the real lip). Custom build, not a store pack. GDD §11.

**Art / hub (in progress — Max)**

- Bought **Fantasy Dreamland** (ElvGames; gitignored). Layout first, recolour later. Player CircleCollider radius **0.4** (~¾ tile, Stardew-ish). GroundOverlay for stairs; east rims = Foreground + solid lip.

## Next session (priority order)

1. **Elevation system v1** — zones + actor elevation + sort feel + dual cliff colliders (low vs high) → verify on hub south cliff + stairs
2. Then continue Hub/Castle layout with elevation in place

## Deferred

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
