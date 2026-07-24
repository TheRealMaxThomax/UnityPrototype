# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-24)
Rat **bite hit spark** wired — 8×8 one-shot overlay on Rat’s `HitSparkOnAttack`.

**Built**
- Prefab `bite_hit_spark` (`Assets/Prefabs/Combat/Hitspark/`) — single clip, Loop off; Sorting Layer `Characters`, Order `10` (same as `BasicHitSpark`; Default/0 hides behind victims).
- Art + anim under `Assets/Art/Sprites|Animations/Combat/HitSparks/`.
- Rat → **Hit Spark Prefab** = `bite_hit_spark`. Single-clip: leave directional state names empty (or uncheck **Use Directional States**).
- Basics stay ≤8×8 canvas.

**Deferred**
- PPC feel pass (Stone walk shimmer + HP bar 1px crawl) — GDD §11 candidates. Not blocking Phase 2 combat.
- Same-Y sort flicker; hold-to-reveal-all bars.
- Player dodge; minion/player death/defeat flow; actor-collision knockback wiring.
- Telegraph only when specials/AoE show up.

## Next step
1. Phase 2 step 4 — **Stone special** rock FX + knockback.
