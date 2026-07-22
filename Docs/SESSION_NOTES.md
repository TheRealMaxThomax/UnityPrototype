# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 2 step 2 — **fade HP bars playable** (Rat + Stone via shared `MiniHealthBar` prefab / `FadeHealthBar`).

**Done**
- Phase 2 step 1: flash + directional hit-spark.
- Phase 2 step 2: mini HP bar (green left / red right, ~3s hide, no heal on hide); shared prefab under actors with `Health`.
- Height = sprite bounds top + `heightPadding` (world units).

**Design note (not built yet)**
- Longer-term: attacker/move spawns hit FX. Victim-side `HitSparkOnDamage` is temporary default.

**Deferred**
- Pixel Perfect shimmer; same-Y sort flicker; hold-to-reveal-all bars; migrate hit FX to attacker.

**Not committed to git yet.**

## Palette side track — done
- Dual-register master strip: `Assets/Art/Colour Palette/Master_colour_palette.aseprite` (+ `.png`). Rules: `Docs/COLOUR_PALETTE.md`.
- Player / Stone / Rat recoloured to master palette (muted bodies; player eyes can use loud red; skin fill uses brighter part of cloth row when mid reads too dark).
- Kenney tiles still bright/saturated vs muted characters — fine until env pack remap later.

## Next step (code)
1. Phase 2 step 3 — enemy telegraph → hit (Rat AI / bite overlay first).
