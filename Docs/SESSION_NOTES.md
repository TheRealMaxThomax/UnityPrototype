# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
Phase 1.5 in progress — **Stone minion art + animation done (first pass).**

**Phase 1 wrap-up (earlier this session)**
- Hand-built room painted; Sorting Layers `Ground` → `Walls` → `Characters`.
- `CameraFollow` bounds set and clamp confirmed.
- End-to-end play-test passed (walk, Sweep/Target Lock, recall). Phase 1 checked off in GDD Section 9.

**Art pipeline locked**
- Max draws all characters in **Aseprite** (purchased); learning pass now, remake later.
- Environment: free Kenney Tiny Dungeon for now; plan to buy proper env packs later for map-building speed — not character packs.

**Stone — complete for Phase 1.5 first pass**
- Aseprite source: `Assets/Art/Sprites/Minions/Stone.aseprite`
- Spritesheet export: `Assets/Art/Sprites/Minions/Stone.png` (32×18 → two 16×18 frames)
- Unity import: Multiple, PPU 16, Point, None, pivot Bottom; `Stone_0` / `Stone_1` slices
- Scene: `Stone_0` on Sprite Renderer; feet `CircleCollider2D` Offset `(0, 0)` (no more `-0.4` placeholder hack)
- Clips: `Assets/Art/Animations/Minions/stone_idle.anim`, `stone_walk.anim`
- Controller: `Assets/Art/Animations/Minions/Stone.controller` (auto-created when first clip was made; `StoneAnimator.controller` deleted if duplicate)
- Components on `Stone`: `Animator` + `MinionAnimator` — **`IsMoving`** bool drives Idle ↔ Walk; play-tested working
- Walk bob is only 1px — barely visible; fine for plumbing proof; may redraw with bigger bob or proper walk later
- **No runtime flipX** — 4-dir walk later: draw up/down/left in Aseprite, mirror left→right in Aseprite, pick direction in Animator (logged in GDD Section 12)

**Code/docs added this session**
- `MinionAnimator` (`Assets/Scripts/Minions/`) — feel-only, reads velocity → `IsMoving`
- `COMPONENT_CHECKLIST.md`: sorting layer, pivot/collider offset, `MinionAnimator` rows
- GDD Section 12: pivot ↔ collider offset, animation direction policy

**Not committed to git yet.**

## Next step
Continue Phase 1.5 (Player + BasicEnemy still TODO):
1. Draw Player in Aseprite (16×24 or 16×32, pivot at feet, 1px headroom for bob) → export/import same pipeline as Stone.
2. Draw BasicEnemy (Idle minimum; Walk optional until Phase 2).
3. Wire Idle/Walk + `MinionAnimator` pattern on Player (`PlayerAnimator` — propose split before coding).
4. Optional: redraw Stone walk with a bigger bob or proper legs when motivated.
5. When all three look right in-scene, check off Phase 1.5 → Phase 2 (Combat depth pass).
