# Naming Canon

Reuse names below across sessions instead of inventing synonyms. Add a line when introducing a public name (script, inspector field, prefab reference, event, tag constant) that future sessions must reuse. Tables grouped by system.

## Core
| Name | Job |
|---|---|
| `Player` (Physics2D layer) | Assigned to the `Player` GameObject. Collision with the `Minions` layer is disabled in Physics 2D → Layer Collision Matrix, so minions can't physically shove the player around. |
| `Minions` (Physics2D layer) | Assigned to minion GameObjects (e.g. `Stone`). Collision with the `Player` layer is disabled — same reason as above. Still collides normally with environment/enemy layers. |
| `Enemies` (Physics2D layer) | Assigned to enemy GameObjects/prefabs (e.g. `BasicEnemy`). No Layer Collision Matrix changes — collides normally with everything. Used by `MinionCommandManager`'s Enemy Layer Mask slot to detect "clicked an enemy" via `Physics2D.OverlapPoint` against the enemy's Trigger collider. |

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
| `MinionController` | Orchestrator script (`Assets/Scripts/Minions/`). Owns `MinionState` enum (`Idle/Following/MovingToCommand/Attacking/Returning`), movement tunables, `attackDamage`/`attackRange`/`attackCooldown`, and `followTarget` (the player). Public methods `SendToPosition(Vector2)`, `Recall()`, and `Attack(Health)` are called by `MinionCommandManager`. `Attacking` moves into `attackRange` of the target then deals `attackDamage` on a repeating `attackCooldown` timer until the target dies, then falls back to `Following`. |
| `MinionCommandInputReader` | Input layer script (`Assets/Scripts/Minions/`). Reads `Click`/`RightClick`/`Point`. Raises `SendCommandRequested` (with screen position) every frame `Click` is held — lets minions track the cursor live, committing wherever it's released — and `RecallRequested` once per `RightClick` press. |
| `MinionCommandManager` | Orchestrator script (`Assets/Scripts/Minions/`). Listens to `MinionCommandInputReader` events, converts screen → world position via `targetCamera`, checks that point against the `Enemies` layer (Enemy Layer Mask slot) to route to `Attack`/`SendToPosition` on every `MinionController` in the scene, and calls `Recall` on `RightClick`. Left-click currently targets *all* minions (Tab type-narrowing not built yet). |

## Combat (shared)
| Name | Job |
|---|---|
| `Health` | Shared gameplay-truth script (`Assets/Scripts/Combat/`). Plain numeric `CurrentHealth`/`MaxHealth`, `TakeDamage(amount)`, `Heal(amount)`, `Died`/`HealthChanged` events. Used by player, minions, enemies, and bosses alike — see `GameDesignDocument.md` Section 5.1. No display/UI logic lives here. |

## Enemies / Bosses
| Name | Job |
|---|---|
| `Enemy` | Orchestrator script (`Assets/Scripts/Enemies/`). Single file (passive exception — no input layer, no feel plumbing yet). `[RequireComponent(typeof(Health))]`, destroys its GameObject when `Health.Died` fires. No movement, no attacking back (Phase 2). |
| `BasicEnemy` | Prefab (`Assets/Prefabs/Enemies/`, or wherever placed). Placeholder Square sprite, feet `CircleCollider2D` (physical), tile-footprint `BoxCollider2D` (Trigger, click/attack detection), `Health`, `Enemy`, on the `Enemies` layer. |

## Data (ScriptableObjects)
| Name | Job |
|---|---|
