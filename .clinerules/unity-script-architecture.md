# Script Architecture

Script responsibility boundaries, the mechanic-split pattern, and folder structure.

- **One script, one job.** Gameplay truth (state, validation, outcomes) stays separate from presentation (SFX/VFX/camera/UI polish). Presentation scripts read state; they never write gameplay outcomes.
  - Bad: one `PlayerController` handling movement, combat, inventory, UI, and save data.
  - Good: `PlayerMovement`, `PlayerCombat`, `PlayerAnimator`, `PlayerSfx` — each one concern.
- **Before implementing a new mechanic** (minion ability, player move, boss attack), propose the file split and wait for confirmation. Default split:
  - **Orchestrator** — state machine, `[SerializeField]` tunables, validation, gameplay outcomes.
  - **Input** — reads input, local movement locks during wind-up/channel.
  - **Feel** — SFX/VFX/camera/animation triggers, reads state only, never writes gameplay truth.
  - **Shared math** (if needed) — static pure class for hit geometry/trajectories, used by orchestrator + input.
  - Exception: a passive with no input layer and no feel plumbing may stay one file — say so explicitly.
  - Put all inspector tunables on the orchestrator so sibling scripts need minimal re-wiring.
- **This applies to edits on existing files too, not just brand-new mechanics.** Before changing any script's behavior — even a small tweak — briefly state what's changing, why, and whether the current file split still holds (or whether the script is picking up a second responsibility and it's time to split something out), then wait for confirmation before editing. Goal: file-splitting stays a continuous habit, not a separate cleanup/refactor session later.
- **Folder structure:** gameplay scripts live under `Assets/Scripts/<System>/` (`Player`, `Minions`, `Enemies`, `Combat`, `Core`, `Data`). Never dump into a flat `Scripts/` root or a generic `Components/` folder. New system → new folder.
