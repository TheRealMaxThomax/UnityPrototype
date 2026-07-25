# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-25)

Phase 2 Stone special **A → C1 playable** (dust = C2 next).

**Built / verified**

- Stone special: charge, ready outline, gated `F`, slam knockback/knockup/stun, stun stars.
- Leap feel: windup crouch (default 0.15s) → stretch → land squash (`StoneLeapFeel`). Squash = leap-only.
- `HopShadowFeel`: shadow shrinks with hop height (leap + knockup); peak from `SpriteHopState.PeakHeight` (automatic). Apex Shadow Scale tunable.
- `SortAnchor` + Sorting Group: Y-sort from feet while Visual hops (Stone + Rat).
- Stun pauses Rat basic attack cooldown (`EnemyCombat`).

**Next for Max**

- Landing dust art → Slice **C2** wiring.

**Deferred**

- C2 dust; Slice C leftover polish if any.
- Phase 2: dodge, minion death, telegraphs, mini-boss.
- Hold-all-bars (+ charge bar); Tab type filter; SFX; PPC shimmer.

## Next step

1. Max: dust art for landing puff → wire C2.
