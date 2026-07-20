# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 1.5 — **complete** (Player + Stone + Rat art/anim). Y-sorting on. Ready for Phase 2.

**Y-sorting**
- Custom Axis `(0,1,0)` on `Renderer2D` + Sprite Sort Point `Pivot` on characters.

**Rat (done)**
- Art / Idle+Walk Animator / `EnemyAnimator` / prefab `Assets/Prefabs/Enemies/Rat/Rat`.
- Feet circle + click-target box (Trigger, sized per enemy).
- Rigidbody2D: Gravity Scale `0`, freeze Rotation Z. Still Dynamic (needed for Phase 2 movement).

**Locked for Phase 2 (see GDD Section 12)**
- Walk-into actors = **solid block / slide** only — no physics bowling.
- Knockback only from **authored combat hits** (default basic attacks = no knockback; e.g. Stone special knocks).
- Implementation approach TBD when combat depth starts; feel is locked.

**Deferred**
- Pixel Perfect shimmer (Section 11).
- Same-Y sort flicker until a swarm shows it.

**Not committed to git yet.**

## Next step
1. Phase 2 — Combat depth pass: enemy AI + telegraphs, player dodge, minion death, mini-boss, **and** the collision/knockback feel above.
