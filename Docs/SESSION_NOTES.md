# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Phase 2 basic-attack polish + ground shadows + player hit screen shake — **playable**. Stone special + charge/fire rules — **design locked** (not built yet).

**Built**
- `bite_hit_spark` on Rat (8×8, Sorting Layer `Characters` / Order `10`).
- `AttackLunge` (tiny nudge; home captured per-hit; RB `MovePosition` when visual is root).
- Local hit-stop — `HitStopLock` + `HitStopOnAttack` (attacker+victim only, no `timeScale`). Default `0.05s`.
- Combat facing — `TryGetCombatFaceDirection`; animators face target while standing still.
- Blob shadows — Sorting Layer `Shadows` (under `Characters`). Player/Stone use `basic_shadow`; Rat uses authored `rat_shadow_x` / `rat_shadow_y` via `DirectionalShadow` + **Vertical Facing Offset**. Rotation-based shadow script tried and **rejected**.
- Player hit screen shake — `CameraShake` on Main Camera + `ScreenShakeOnDamaged` on Player; `CameraFollow` adds shake offset after clamp. Defaults feel good.

**Design locked (see GDD §4.2 / §5.2) — not built**
- **Charge/fire:** per-minion basic-hit charge (default **10**), type ready glow, **`F`** fires all ready (or Tab type only); needs a combat target; gates ≠ special.
- **Stone special:** leap → land just short → single-target slam (`basic × 1.5`) → knockback **1 tile** along leap dir. Separate **`leapRange`** default **5** (not tied to aggro). Sprite hop; feet + shadow stay grounded.
- **Build slices:** (A) leap + hit + knockback, `F` ungated if target in leap range → (B) charge + glow + gated `F` → (C) polish: dust, squash/stretch, **apex shadow shrink**.

**Deferred**
- PPC feel pass; same-Y sort flicker; hold-to-reveal-all bars.
- Player dodge; minion/player death/defeat flow; actor-collision knockback wiring (until Stone special A).
- Telegraph only when specials/AoE show up.
- Other §5.2 juice (tilt / scale punch) — don’t stack with lunge.
- SFX.
- Stone special polish (dust / squash / apex shadow shrink); charge + ready glow.

## Next step
1. Phase 2 step 4 **slice A** — Stone leap + land hit + knockback (`F` while targeting in leap range). Proposed split when coding starts: `StoneSpecial` / `StoneSpecialFeel` / `CombatKnockback` + Special `F` input.
