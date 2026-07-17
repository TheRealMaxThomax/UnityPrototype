# Component Checklist

Scripts Max must manually add to a GameObject/prefab in the Unity Editor. Check here for an existing mount point before introducing a new one; update in the same change that introduces the script.

| Script | Add to (GameObject/Prefab) | If missing... | Startup warning? |
|---|---|---|---|
| `PlayerInputReader` | `Player` GameObject | No movement input is read; player never moves. | Yes — logs a warning naming the GameObject if the "Move Action Reference" slot is unassigned. |
| `PlayerMovement` | `Player` GameObject (same object as `PlayerInputReader`) | N/A — `[RequireComponent]` on `Rigidbody2D` and `PlayerInputReader` means Unity auto-adds them if missing, and logs its own error if that's not possible. | No custom warning; relies on Unity's `RequireComponent` errors. |
| `MinionController` | Each minion GameObject (e.g. `Stone` minion) | Minion never moves/follows. | Yes — logs a warning naming the GameObject if the "Follow Target" slot is unassigned. |
