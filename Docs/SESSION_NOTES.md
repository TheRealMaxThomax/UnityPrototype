# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Phase 2 Stone special **slice A** — **playable** (leap + slam + knockback). Feels good before polish.

**Built**
- `StoneSpecial` + `StoneSpecialFeel` — leap, land just short, `×1.5` damage, knockback along leap dir. Sprite hop via **Visual** child; Shadow stays grounded.
- `CombatKnockback` on **attacker** (Stone) — `ApplyTo` shoves victim RB + freezes their `HitStopLock` for the shove. Impact hit-stop still plays.
- `MinionController` — `AttackDamage` / `TryGetAttackTarget` / `SetMovementSuppressed`.
- `MinionAnimator` / `HitStopLock` find Animator on Visual child.
- Input — `MinionSpecial` (`F`) → all `StoneSpecial.TrySpecial()` (no charge gate yet).

**Editor (done)**
- Stone: `StoneSpecial` + `StoneSpecialFeel` + `CombatKnockback`; body SpriteRenderer + Animator on **Visual**; Shadow sibling; CommandCentre Minion Special wired.

**Deferred**
- Slice B: charge + ready glow + charge-gated `F`.
- Slice C polish: dust, squash/stretch, apex shadow shrink.
- PPC feel; hold-all-bars; dodge; death flow; SFX; Tab type filter on specials.

## Next step
1. Slice B when ready — special charge + ready glow + charge-gated `F`.
