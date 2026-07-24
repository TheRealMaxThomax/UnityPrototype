# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Phase 2 basic-attack polish + ground shadows — **playable**.

**Built**
- `bite_hit_spark` on Rat (8×8, Sorting Layer `Characters` / Order `10`).
- `AttackLunge` (tiny nudge; home captured per-hit; RB `MovePosition` when visual is root).
- Local hit-stop — `HitStopLock` + `HitStopOnAttack` (attacker+victim only, no `timeScale`). Default `0.05s`.
- Combat facing — `TryGetCombatFaceDirection`; animators face target while standing still.
- Blob shadows — Sorting Layer `Shadows` (under `Characters`). Player/Stone use `basic_shadow`; Rat uses authored `rat_shadow_x` / `rat_shadow_y` via `DirectionalShadow` + **Vertical Facing Offset**. Rotation-based shadow script tried and **rejected**.

**Deferred**
- PPC feel pass; same-Y sort flicker; hold-to-reveal-all bars.
- Player dodge; minion/player death/defeat flow; actor-collision knockback wiring.
- Telegraph only when specials/AoE show up.
- Other §5.2 juice (tilt / scale punch) — don’t stack with lunge.
- SFX.

## Next step
1. Phase 2 step 4 — **Stone special** rock FX + knockback.
