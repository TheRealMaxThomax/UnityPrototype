# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## This session (2026-07-28) — wrapped

**Shipped / playable**

- **Hold-to-reveal HP bars** — hold **Left Shift** shows `MiniHealthBar` on minions + enemies; release hides unless mid post-damage fade (timer pauses while held). Editor wired + verified.
- `RevealHealthBars` + `HealthBarReveal` + `FadeHealthBar` reveal path
- Special charge **`4/10`** text deferred (ready outline + SFX enough)

## Next session (priority order)

1. **Main castle hub / game start** → Area 1

## Deferred

- Minion special charge text `4/10` (revisit only if playtests need it)
- Telegraphs (with first special enemy / Area 1)
- Tab type-select (with 2nd minion type)
- Real defeat → base (after Hub)
- Mini-boss + recruitment systems in Area 1 / Phase 3
- **Audio Mixer master** + player volume sliders
- You Died / UI command SFX
- Optional **SFXCreator** tool
- Character sprite shimmer while camera scrolls (GDD §11)
