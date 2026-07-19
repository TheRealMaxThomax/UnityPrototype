# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 1.5 — **Stone + Player 4-dir walk done.** BasicEnemy still TODO.

**Player (done)**
- Aseprite + spritesheet under `Assets/Art/Sprites/Player/` (`basicplayer`).
- Clips + controller under `Assets/Art/Animations/Player/` — Idle/Walk 2D Simple Directional blend trees (`IsMoving`, `MoveX`, `MoveY`); idle = first walk frame per facing.
- `PlayerAnimator` (`Assets/Scripts/Player/`) on Player; collider Offset `(0, 0)` with Pivot Bottom. Play-tested — looks good.

**Stone (done earlier; art tweaks this session)**
- 4-dir walk; planted-feet bob (top-only) after full-sprite bob looked too jittery on a small rock.
- Remaining “shaky while camera moves” is Pixel Perfect + sub-pixel physics — **deferred** (Section 11). Fine for v1 art.

**Camera**
- Reference Resolution **`320 × 192`**.

**Deferred (not Phase 1.5 / not Phase 2)**
- Pixel Perfect shimmer fix — approach undecided; candidates logged in GDD Section 11.

**Not committed to git yet.**

## Next step
1. BasicEnemy first-pass art (Idle minimum; Walk optional until Phase 2) → same import/Animator pipeline.
2. Check off Phase 1.5 when BasicEnemy is in-scene and readable.
3. Phase 2 — Combat depth pass.
