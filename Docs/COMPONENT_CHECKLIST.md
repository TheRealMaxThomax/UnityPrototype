# Component Checklist

Scripts Max must manually add to a GameObject/prefab in the Unity Editor. Check here for an existing mount point before introducing a new one; update in the same change that introduces the script.

| Script | Add to (GameObject/Prefab) | If missing... | Startup warning? |
|---|---|---|---|
| `PlayerInputReader` | `Player` GameObject | No movement input is read; player never moves. | Yes — logs a warning naming the GameObject if the "Move Action Reference" slot is unassigned. |
| `PlayerMovement` | `Player` GameObject (same object as `PlayerInputReader`) | N/A — `[RequireComponent]` on `Rigidbody2D` and `PlayerInputReader` means Unity auto-adds them if missing, and logs its own error if that's not possible. | No custom warning; relies on Unity's `RequireComponent` errors. |
| `MinionController` | Each minion GameObject (e.g. `Stone` minion) | Minion never moves/follows. | Yes — logs a warning naming the GameObject if the "Follow Target" slot is unassigned. |
| `MinionCommandInputReader` | `CommandCentre` GameObject (empty) | Left-click/right-click commands do nothing. | Yes — logs a warning naming the GameObject if any of the 3 action reference slots are unassigned. |
| `MinionCommandManager` | `CommandCentre` GameObject (same object as `MinionCommandInputReader`) | Clicking/right-clicking has no effect on minions. If the **Enemy Layer Mask** slot is empty, clicking an enemy sends minions to that position instead of attacking. | Yes — logs a warning if no camera can be found (Target Camera slot empty and no `MainCamera`-tagged camera in the scene), and a separate warning if Enemy Layer Mask is unassigned. |
| `Health` | Any damageable GameObject (enemies now; player/minions later) | Nothing to damage — attacks have no effect. Scripts that need it (e.g. `Enemy`) will `[RequireComponent]` it. | No custom warning; relies on `[RequireComponent]` errors on whichever script depends on it. |
| `Enemy` | `BasicEnemy` prefab (and any future enemy prefab) | Enemy never disappears when its `Health` hits 0. | No custom warning; relies on `[RequireComponent]` error if `Health` is missing. |
