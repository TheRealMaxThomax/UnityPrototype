# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-26)

Phase 2 **death feel** locked for now (pending SFX pass).

**Built / verified**

- Field death (`Minion` / `Enemy`) + `DeathFeel` HoldFlash → squash → fade.
- Shared `death_puff` on kill (Rat + Stone) — reads good; SFX later finishes it.
- Stunned enemies freeze facing (`EnemyAnimator`) — verified.
- Essence coalesce-from-body / drops deferred until Essence system milestone.

**Deferred**

- Death SFX (with full SFX pass).
- Player HP bar / player death / defeat return.
- Dodge; telegraphs; mini-boss; recruitment (Phase 3).

## Next step

Player-side (HP bar / death) **or** Phase 2 dodge — pick when you start again.
