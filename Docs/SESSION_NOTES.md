# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
- Set up the Input Actions asset (`Assets/Settings/InputSystem_Actions.inputactions`) for the Phase 1 vertical slice: `Move`, `Point`, `Click`, `RightClick`, `MinionSelect` (Tab, Tap+Hold interactions).
- Built the first playable piece of the Phase 1 vertical slice: `PlayerInputReader` (input layer, reads `Move`) + `PlayerMovement` (orchestrator, applies velocity) scripts. Manually created a placeholder `Player` GameObject in `SampleScene` (white square sprite, `Rigidbody2D` with 0 gravity + frozen Z rotation, `BoxCollider2D`, both scripts wired up). **WASD movement confirmed working in Play Mode.**

## Next step
- Continue the Phase 1 vertical slice (`GameDesignDocument.md` Section 9, item 1): build the Stone minion (simplest kit — basic follow/idle behavior, no combat yet), then left-click send + right-click recall commands, then a simple enemy and one small hand-built area.
