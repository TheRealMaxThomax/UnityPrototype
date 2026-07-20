# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 1.5 — **complete**. Combat presentation + collision feel locked for Phase 2 (GDD §5.2 / §12).

**Locked for Phase 2**
- Walk-into = solid block/slide; knockback only from authored hits.
- No per-direction attack anims — Idle/Walk + flash + small hit-spark on single-target hits; wide VS-style slash arcs = multi-hit attack shapes for sword enemies later; specials = overlay FX.
- Enemy mini HP bar on damage, fades ~2–3s; hold-to-reveal-all bars = follow-up.
- Optional basic-hit attacker juice: pick **one** of tiny lunge / tilt / scale punch if flash+spark feels lifeless (don’t stack).

**Deferred**
- Pixel Perfect shimmer (Section 11).
- Same-Y sort flicker until a swarm shows it.

**Not committed to git yet.**

## Next step
1. Phase 2 — Combat depth: enemy AI + telegraphs, player dodge, minion death, mini-boss, collision feel, and §5.2 presentation (flash + hit FX first).
