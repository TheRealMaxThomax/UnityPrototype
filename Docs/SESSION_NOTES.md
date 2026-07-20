# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 2 step 1 — **flash + hit-spark playable** (wired in Editor).

**Done**
- `Health.Damaged` (+ optional hit-source pos); minions pass attacker position.
- `DamageFlash` + `HitSparkOnDamage` on `Rat` — spark at sprite center; left/right from hit-source X.
- BasicHitSpark prefab + Animator (`basic_hit_spark_right` / `_left`). Flash tint = red (white-on-white invisible on Rat). Destroy After Seconds ~`0.2`.

**Design note (not built yet)**
- Longer-term: attacker/move spawns hit FX (per moveset). Victim-side `HitSparkOnDamage` is temporary default for basic hits.

**Locked for Phase 2**
- Walk-into = solid block/slide; knockback only from authored hits.
- No per-direction attack anims — Idle/Walk + flash + hit-spark; specials = overlay FX.
- Hit-spark at sprite-slice center; Target Lock box = sprite slice.
- Enemy mini HP bar on damage, fades ~2–3s; hold-to-reveal-all = follow-up.
- Optional pick-one attacker juice later.

**Deferred**
- Pixel Perfect shimmer (Section 11).
- Same-Y sort flicker until a swarm shows it.
- Migrate basic hit FX spawn to attacker/move.

**Not committed to git yet.**

## Next step
1. Phase 2 step 2 — fade-on-damage enemy mini HP bars (~2–3s fade).
