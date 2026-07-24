# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Basic attack polish started — **tiny lunge** (`AttackLunge`). Rat bite spark already wired earlier this session.

**Built**
- `AttackLunge` — feel-only; orchestrators call after hit (same moment as spark). Defaults: distance `0.12`, out `0.04s`, return `0.08s`. Optional Visual child; empty = this Transform.
- Wired in `MinionController` + `EnemyCombat` (optional `GetComponent` — no warning if missing).
- Prefabs not edited — Max adds script on Stone / Rat in Editor.

**Deferred**
- PPC feel pass; same-Y sort flicker; hold-to-reveal-all bars.
- Player dodge; minion/player death/defeat flow; actor-collision knockback wiring.
- Telegraph only when specials/AoE show up.
- Other §5.2 juice (tilt / scale punch) — don’t stack with lunge.

## Next step
1. Editor: add `AttackLunge` to **Stone** + **Rat**, Play Mode tune Distance.
2. Phase 2 step 4 — **Stone special** rock FX + knockback (when lunge feels good).
