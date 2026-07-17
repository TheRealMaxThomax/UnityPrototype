# Naming Canon

Reuse names below across sessions instead of inventing synonyms. Add a line when introducing a public name (script, inspector field, prefab reference, event, tag constant) that future sessions must reuse. Tables grouped by system.

## Core
| Name | Job |
|---|---|
| `Player` (Physics2D layer) | Assigned to the `Player` GameObject. Collision with the `Minions` layer is disabled in Physics 2D → Layer Collision Matrix, so minions can't physically shove the player around. |
| `Minions` (Physics2D layer) | Assigned to minion GameObjects (e.g. `Stone`). Collision with the `Player` layer is disabled — same reason as above. Still collides normally with environment/enemy layers. |

## Player
| Name | Job |
|---|---|
| `InputSystem_Actions` | Input Actions asset (`Assets/Settings/InputSystem_Actions.inputactions`). `Player` action map holds all gameplay input. |
| `PlayerInputReader` | Input layer script (`Assets/Scripts/Player/`). Reads the `Move` action, exposes `MoveInput`. Named "Reader" (not "PlayerInput") to avoid colliding with Unity's built-in `UnityEngine.InputSystem.PlayerInput` component. |
| `PlayerMovement` | Orchestrator script (`Assets/Scripts/Player/`). Owns `moveSpeed` tunable, applies `PlayerInputReader.MoveInput` to the `Rigidbody2D` each `FixedUpdate`. |
| `Move` | Input action (Vector2) — WASD (+ arrow keys), player movement. |
| `Point` | Input action (Vector2) — mouse cursor position, used for aiming minion commands. |
| `Click` | Input action (Button) — left mouse button, send/attack minions. |
| `RightClick` | Input action (Button) — right mouse button, recall minions. |
| `MinionSelect` | Input action (Button) — Tab key. Has both `Tap` and `Hold` interactions on one binding: Tap cycles selected minion type, Hold opens the radial selection wheel. |

## Minions
| Name | Job |
|---|---|
| `MinionController` | Orchestrator script (`Assets/Scripts/Minions/`). Owns `MinionState` enum (`Idle/Following/MovingToCommand/Attacking/Returning`), `moveSpeed`/`followStopDistance` tunables, and `followTarget` (the player). Currently only `Following` is implemented. |

## Combat (shared)
| Name | Job |
|---|---|

## Enemies / Bosses
| Name | Job |
|---|---|

## Data (ScriptableObjects)
| Name | Job |
|---|---|
