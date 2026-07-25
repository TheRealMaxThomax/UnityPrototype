# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-25)

Phase 2 Stone special **A→C2 playable** — full package done.

**Built / verified this session**

- Damage flash fix (Visual-child body renderer).
- Stone stun + `StunState`; stun pauses Rat basic attack CD.
- Stun stars (`StunStarsFeel` + `basic_stars`).
- Slice B: `MinionSpecialCharge`, ready outline shader, charge-gated `F`.
- Slice C1: leap windup crouch, squash/stretch (`StoneLeapFeel`), `HopShadowFeel` (leap + knockup; `PeakHeight` automatic).
- `SortAnchor` + Sorting Group (Y-sort from feet while hopping).
- Slice C2: `StoneSlamDustFeel` + `stone_special_slam` at Stone feet on land.
- Design logged: shared minion sheet; Ice slow = move+attack speed; status stacking still open (§11).

**Deferred (not next)**

- Player dodge; telegraphed attacks; first mini-boss.
- Hold-all-bars (+ charge bar); Tab type filter; SFX; PPC shimmer.
- Recruitment at base (Phase 3) — not part of Phase 2 death slice.

## Next step

1. **Minion death / loss (Phase 2)** — Stone (minions) can die in combat and leave the field; squad weaker until replaced later at base (recruitment TBD Phase 3). See GDD §4.4. Rough scope: `Died` → remove from fight + simple death read; no base recruiting yet.
