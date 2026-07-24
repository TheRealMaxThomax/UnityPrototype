# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Basic attack polish — tiny lunge working; **local hit-stop** added (attacker + victim only, no `timeScale`).

**Built**
- `AttackLunge` — fixed home-at-Awake bug; lunges from hit position via `Rigidbody2D.MovePosition` when visual is root.
- `HitStopLock` — per-actor freeze flag; zeros velocity + pauses Animator.
- `HitStopOnAttack` — freezes attacker + victim pair only. Default duration `0.05`. Sparks/other actors keep running.
- Wired in `MinionController`, `EnemyCombat`, `PlayerMovement` (skip move while frozen). `AttackLunge` holds peak while frozen.
- Combat facing — `TryGetCombatFaceDirection` on minion/enemy orchestrators; animators face attack target while standing still.
- Prefabs not edited — Max adds hit-stop components in Editor.

**Deferred**
- PPC feel pass; same-Y sort flicker; hold-to-reveal-all bars.
- Player dodge; minion/player death/defeat flow; actor-collision knockback wiring.
- Telegraph only when specials/AoE show up.
- Other §5.2 juice (tilt / scale punch) — don’t stack with lunge.
- SFX.

## Next step
1. Play Mode — confirm Stone/Rat face each other while hitting (no Editor wiring for facing).
2. Finish hit-stop Editor wiring if not done: `HitStopLock` on Player/Stone/Rat; `HitStopOnAttack` on Stone/Rat.
3. Phase 2 step 4 — **Stone special** rock FX + knockback.
