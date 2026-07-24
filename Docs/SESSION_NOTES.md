# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Phase 2 Stone special **slice A** + knockup — **playable**. Visual-child hop convention locked for Stone + Rat.

**Built / wired**
- `StoneSpecial` — leap, land just short, `×1.5` damage, slam hit-stop + spark; `F` via `MinionSpecial` (no charge gate yet).
- `CombatKnockback` on **attacker** (Stone) — `distance` / `duration` / `knockupHeight`; shoves victim + writes victim hop parabola; freezes victim `HitStopLock` during shove.
- Shared `SpriteHopState` + `SpriteHopFeel` (replaced `StoneSpecialFeel`) — Visual hops, Shadow stays grounded.
- Visual child convention — body SpriteRenderer + Animator on `Visual`; Shadow sibling; root keeps Rigidbody + `MinionAnimator`/`EnemyAnimator`.
- `MinionAnimator` / `EnemyAnimator` / `HitStopLock` / `DirectionalShadow` find Animator on Visual.
- `DirectionalShadow` rejects Shadow Renderer refs pointing at body Visual (was painting Rat as a second shadow).

**Deferred**
- Slice B: charge + ready glow + charge-gated `F`.
- Slice C polish: dust, squash/stretch, apex shadow shrink.
- PPC feel; hold-all-bars; dodge; death flow; SFX; Tab type filter on specials.

## Next step
1. Slice B — special charge + ready glow + charge-gated `F`.
