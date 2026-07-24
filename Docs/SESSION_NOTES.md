# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-25)

Phase 2 Stone special **slice A + A2 stun** — code ready; Rat needs `StunState` wired in Editor. Damage flash fixed for Visual-child.

**Built / wired (code)**

- `DamageFlash` — finds body on Visual (skips Shadow).
- `StunState` — victim timer; refresh on re-apply.
- `StoneSpecial` — `stunDuration` default 0.5 after slam.
- `EnemyCombat` — skips chase/bite while stunned.

**Editor still needed**

- Add `StunState` to **Rat** prefab (see checklist).

**Deferred**

- Slice B: charge + ready glow + charge-gated `F` + stun stars VFX.
- Slice C polish: dust, squash/stretch, apex shadow shrink.
- PPC feel; hold-all-bars; dodge; death flow; SFX; Tab type filter on specials.

## Next step

1. Max: add `StunState` on Rat → Play Mode verify stun.
2. Then Slice B — charge + ready glow + charge-gated `F` (+ stun stars).
