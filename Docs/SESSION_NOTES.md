# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 1 vertical slice confirmed working end-to-end.
- Hand-built room painted on `Ground`/`Walls` (Kenney Tiny Dungeon). Sorting Layers added: `Ground` → `Walls` → `Characters` (bottom→top). Logged in `COMPONENT_CHECKLIST.md` as a non-script reminder for new character prefabs.
- `CameraFollow` bounds set to match the painted room — clamp confirmed working.
- Play-test passed: walk, Sweep/Target Lock fight, recall, room-edge camera clamp.
- Phase 1 checked off in `GameDesignDocument.md` Section 9. Inserted **Phase 1.5** (first-pass character art + walk animation) before Phase 2.
- Art pipeline locked: Max draws Player/minion/enemy sprites (Resprite now, Aseprite later; remake later when skill improves). Environment stays free/purchased packs — not character packs.
- Didn't commit this session's work to git yet.

## Next step
Phase 1.5 — first-pass character art + Idle/Walk animation:
1. Max draws Player, Stone, and BasicEnemy in Resprite (see constraints below / GDD Section 12).
2. Import into Unity (PPU 16, Point, None; pivot at feet).
3. Wire shared Animator (Idle/Walk) + Feel scripts — propose file split before coding once sprites exist.
4. Then Phase 2 (Combat depth pass).
