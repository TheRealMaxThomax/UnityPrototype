# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## This session (2026-07-27) — wrapped

**Shipped / playable**

- Combat SFX pass (good enough) — Audio Mixer + volume sliders deferred
- Damage numbers — `DamageNumberFeel` + `DamageNumberPopup` + **m5x7** (3D TextMeshPro, not Canvas)
- `PixelSnap` (PPU 16) on damage number spawn/rise

**Design locked**

- **Whole-number combat (2026-07-27):** no fractional HP in combat. `Health.RoundCombatAmount` half-up — `1.4`→`1`, `1.5`→`2` (and same for heal). Multipliers may stay fractional in data (e.g. Stone `×1.5`); **landed** damage is always whole. Popup shows that whole amount. GDD §5.1 + changelog.

## Next session (priority order)

1. **Hold-to-reveal HP bars** + minion special charge text e.g. **`4/10`** (m5x7)
2. Then **Main castle hub / game start** → Area 1

## Deferred

- Telegraphs (with first special enemy / Area 1)
- Tab type-select (with 2nd minion type)
- Real defeat → base (after Hub)
- Mini-boss + recruitment systems in Area 1 / Phase 3
- **Audio Mixer master** + player volume sliders
- You Died / UI command SFX
- Optional **SFXCreator** tool
- Character sprite shimmer while camera scrolls (GDD §11)
