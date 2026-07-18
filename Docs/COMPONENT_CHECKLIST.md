# Component Checklist

Scripts Max must manually add to a GameObject/prefab in the Unity Editor. Check here for an existing mount point before introducing a new one; update in the same change that introduces the script.

| Script | Add to (GameObject/Prefab) | If missing... | Startup warning? |
|---|---|---|---|
| `PlayerInputReader` | `Player` GameObject | No movement input is read; player never moves. | Yes — logs a warning naming the GameObject if the "Move Action Reference" slot is unassigned. |
| `PlayerMovement` | `Player` GameObject (same object as `PlayerInputReader`) | N/A — `[RequireComponent]` on `Rigidbody2D` and `PlayerInputReader` means Unity auto-adds them if missing, and logs its own error if that's not possible. | No custom warning; relies on Unity's `RequireComponent` errors. |
| `MinionController` | Each minion GameObject (e.g. `Stone` minion) | Minion never moves/follows. If **Enemy Layer Mask** is empty, Sweep auto-aggro (engaging enemies encountered while moving to a command) never triggers. **Idle Return Timeout** (default `10s`) controls how long a minion holds an arrived-at command position before giving up and resuming Following. | Yes — logs a warning naming the GameObject if the "Follow Target" slot is unassigned, and a separate one if Enemy Layer Mask is unassigned. |
| `MinionCommandInputReader` | `CommandCentre` GameObject (empty) | Left-click/right-click commands do nothing. If **Target Lock Toggle** is unassigned specifically, the toggle key does nothing but Click/RightClick/Point still work normally (Sweep-only). | Yes — logs a warning naming the GameObject if any of the Click/RightClick/Point slots are unassigned, and a separate warning if Target Lock Toggle is unassigned. |
| `MinionCommandManager` | `CommandCentre` GameObject (same object as `MinionCommandInputReader`) | Clicking/right-clicking has no effect on minions. If the **Enemy Layer Mask** slot is empty, Target Lock mode can never find an enemy to force-attack (falls back to send-to-position) — Sweep (default) mode is unaffected since it doesn't check this mask. | Yes — logs a warning if no camera can be found (Target Camera slot empty and no `MainCamera`-tagged camera in the scene), and a separate warning if Enemy Layer Mask is unassigned. |
| `Health` | Any damageable GameObject (enemies now; player/minions later) | Nothing to damage — attacks have no effect. Scripts that need it (e.g. `Enemy`) will `[RequireComponent]` it. | No custom warning; relies on `[RequireComponent]` errors on whichever script depends on it. |
| `Enemy` | `BasicEnemy` prefab (and any future enemy prefab) | Enemy never disappears when its `Health` hits 0. | No custom warning; relies on `[RequireComponent]` error if `Health` is missing. |
| `CameraFollow` | `Main Camera` | No `Target` assigned: camera never moves. No `Bounds Min`/`Bounds Max` set (both left at default `(0,0)`): camera follows the Player with no clamping — fine for testing, but wide screens can then see past room edges. | Yes — logs a warning naming the GameObject if `Target` is unassigned, and a separate one-time warning if bounds are left at their default. |

## Non-script editor setup reminders

Not components to add, but Editor-side setup steps that are easy to forget on a new prefab.

| Setup | Apply to | If missing... | Startup warning? |
|---|---|---|---|
| Sorting Layer = `Characters` (on the `Sprite Renderer`) | Every character/creature prefab (`Player`, each minion type, `BasicEnemy`, and any future enemy/boss) | Renderer defaults to Sorting Layer `Default`, Order `0` — same as the `Ground`/`Walls` tilemaps. Tied sorting layer + order between a sprite and a tilemap is unstable (no defined winner), so the character can randomly render behind the floor. Sorting Layers (bottom→top): `Ground`, `Walls`, `Characters`. | No — silent visual bug, only caught by eye (character disappears behind the tilemap). |
