# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
- Set up the Input Actions asset (`Assets/Settings/InputSystem_Actions.inputactions`) for the Phase 1 vertical slice: `Move`, `Point`, `Click`, `RightClick`, `MinionSelect` (Tab, Tap+Hold interactions).
- Built WASD player movement: `PlayerInputReader` (input layer, reads `Move`) + `PlayerMovement` (orchestrator, applies velocity). Placeholder `Player` GameObject in `SampleScene`. **Confirmed working in Play Mode.**
- Built the Stone minion's follow behavior: `MinionController` (state enum `Idle/Following/MovingToCommand/Attacking/Returning`, only `Following` implemented so far). Placeholder `Stone` GameObject follows the player. Hit a physics snag (minion physically pushing the player) — fixed by adding `Player`/`Minions` Physics2D layers with collision between them disabled in the Layer Collision Matrix. **Confirmed working in Play Mode.**

## Next step
- Continue the Phase 1 vertical slice (`GameDesignDocument.md` Section 9, item 1): build the command system — left-click to send/attack (default targets all active minions) and right-click to recall (minions physically run back, no instant snap). Likely a new `MinionCommandManager` script reading `Click`/`RightClick`/`Point`, plus new `MinionState` handling (`MovingToCommand`, `Returning`) in `MinionController`. Then a simple enemy type and one small hand-built area.
