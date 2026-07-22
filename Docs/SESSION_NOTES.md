# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 2 step 3 — **enemy chase → hit** (Rat via shared `EnemyCombat` + attacker-side `HitSparkOnAttack`). No telegraph on basic melee (telegraph saved for later specials/AoE).

**Done (code)**
- `EnemyCombat` — Idle → Chase → Attacking (hit on `attackSpeed` cadence, same idea as minions).
- `HitSparkOnAttack` — attacker picks which spark prefab to spawn on the victim.
- `MinionController` — `attackSpeed` (hits/sec); calls `HitSparkOnAttack` after hits.
- `AttackTelegraph` script kept for later specials; **not** wired into basic `EnemyCombat`.
- Removed victim-side `HitSparkOnDamage`.

**Editor (Max)**
- Rat: `EnemyCombat` + `HitSparkOnAttack` (no `AttackTelegraph` on basics).
- Stone: `HitSparkOnAttack` → `BasicHitSpark`.
- Player: `Health` + `DamageFlash` so Rat can hurt you.

**Deferred**
- Pixel Perfect shimmer; same-Y sort flicker; hold-to-reveal-all bars.
- Rat bite spark art (use `BasicHitSpark` until drawn).
- Full minion/player death/defeat flow; player dodge; Stone special.
- Telegraph on specials/AoE only.

## Next step
1. Play Mode confirm Rat chase → bite (no yellow circle).
2. Phase 2 step 4 — Stone special rock FX + knockback (or bite art).
