# Naming Canon

Reuse names below across sessions instead of inventing synonyms. Add a line when introducing a public name (script, inspector field, prefab reference, event, tag constant) that future sessions must reuse. Tables grouped by system.

## Core
| Name | Job |
|---|---|
| `Player` (Physics2D layer) | Assigned to the `Player` GameObject. Collision with the `Minions` layer is disabled in Physics 2D → Layer Collision Matrix, so minions can't physically shove the player around. |
| `Minions` (Physics2D layer) | Assigned to minion GameObjects (e.g. `Stone`). Collision with the `Player` layer is disabled — same reason as above. Still collides normally with environment/enemy layers. |
| `Enemies` (Physics2D layer) | Assigned to enemy GameObjects/prefabs (e.g. `Rat`). No Layer Collision Matrix changes — collides normally with everything. Used by `MinionCommandManager`'s Enemy Layer Mask slot to detect "clicked an enemy" via `Physics2D.OverlapPoint` against the enemy's Trigger collider. |
| `CameraFollow` | Presentation-only script (`Assets/Scripts/Core/`). On `Main Camera`. Follows `target` (the Player) and clamps to a per-room `boundsMin`/`boundsMax` rectangle so wide screens (Crop Frame = `None` on Pixel Perfect Camera) never reveal space outside the painted room. Leaving bounds at default (0,0) disables clamping (follow-only) and logs a one-time warning. |

## Player
| Name | Job |
|---|---|
| `InputSystem_Actions` | Input Actions asset (`Assets/Settings/InputSystem_Actions.inputactions`). `Player` action map holds all gameplay input. |
| `PlayerInputReader` | Input layer script (`Assets/Scripts/Player/`). Reads the `Move` action, exposes `MoveInput`. Named "Reader" (not "PlayerInput") to avoid colliding with Unity's built-in `UnityEngine.InputSystem.PlayerInput` component. |
| `PlayerMovement` | Orchestrator script (`Assets/Scripts/Player/`). Owns `moveSpeed` tunable, applies `PlayerInputReader.MoveInput` to the `Rigidbody2D` each `FixedUpdate`. |
| `PlayerAnimator` | Feel-only script (`Assets/Scripts/Player/`). Same Animator contract as `MinionAnimator`: **`IsMoving`**, **`MoveX`**, **`MoveY`**. On `Player` alongside `Animator` + `PlayerMovement`. |
| `Move` | Input action (Vector2) — WASD (+ arrow keys), player movement. |
| `Point` | Input action (Vector2) — mouse cursor position, used for aiming minion commands. |
| `Click` | Input action (Button) — left mouse button, send/attack minions. |
| `RightClick` | Input action (Button) — right mouse button, recall minions. |
| `MinionSelect` | Input action (Button) — Tab key. Has both `Tap` and `Hold` interactions on one binding: Tap cycles selected minion type, Hold opens the radial selection wheel. |
| `ToggleTargetLock` | Input action (Button) — bound to `Left Alt`. Flips `MinionCommandManager.IsTargetLockActive` on each press. |

## Minions
| Name | Job |
|---|---|
| `MinionController` | Orchestrator script (`Assets/Scripts/Minions/`). Owns `MinionState` enum (`Idle/Following/MovingToCommand/Attacking/Returning`), movement tunables, `attackDamage`/`attackRange`/`attackCooldown`, `aggroRange`/`enemyLayerMask`, `idleReturnTimeout`, and `followTarget` (the player). Public methods `SendToPosition(Vector2, bool allowAutoAggro)`, `Recall()`, and `Attack(Health)` are called by `MinionCommandManager`. `Attacking` moves into `attackRange` of the target then deals `attackDamage` on a repeating `attackCooldown` timer until the target dies, then falls back to `Following`. `TryAutoAggro()` (Sweep behavior) auto-engages the nearest enemy within `aggroRange`, but only while `MovingToCommand` or `Idle` **and** `allowAutoAggro` was `true` for that command (Sweep, not Target Lock) — never during passive `Following`, `Attacking`, or `Returning`. A Sweep-sourced `SendToPosition` call is ignored outright while already `Attacking` (only death or `Recall` breaks off a fight); Target Lock's calls always override. Idle without anything happening for `idleReturnTimeout` (default `10s`) resumes `Following` instead of holding position forever. |
| `MinionCommandInputReader` | Input layer script (`Assets/Scripts/Minions/`). Reads `Click`/`RightClick`/`Point`/`ToggleTargetLock`. Raises `SendCommandRequested` (with screen position) every frame `Click` is held — lets minions track the cursor live, committing wherever it's released — `RecallRequested` once per `RightClick` press, and `TargetLockToggleRequested` once per `ToggleTargetLock` press. |
| `MinionCommandManager` | Orchestrator script (`Assets/Scripts/Minions/`). Listens to `MinionCommandInputReader` events, converts screen → world position via `targetCamera`, and routes commands to every `MinionController` in the scene. Two modes via public `IsTargetLockActive` (flipped by `TargetLockToggleRequested`, Overlord-inspired): **Sweep (default, off)** — every click is `SendToPosition`; each minion's own `TryAutoAggro` decides what to engage along the way. **Target Lock (on)** — checks the click point against the `Enemies` layer (Enemy Layer Mask slot) and forces every minion to `Attack` that exact enemy, overriding whatever they were doing. `Recall` on `RightClick`. Left-click currently targets *all* minions (Tab type-narrowing not built yet). |
| `MinionAnimator` | Feel-only script (`Assets/Scripts/Minions/`). Reads `Rigidbody2D.linearVelocity`, sets Animator **`IsMoving`**, **`MoveX`**, **`MoveY`**. Remembers last cardinal facing when stopped so Idle uses the first frame of that walk direction. No `flipX`. |
| `IsMoving` | Animator parameter (Bool). `true` = Walk blend tree, `false` = Idle blend tree. Set by that character's feel animator (`MinionAnimator` / `PlayerAnimator` / `EnemyAnimator`). |
| `MoveX` / `MoveY` | Animator parameters (Float). Cardinal facing for 2D Simple Directional blend trees: right `(1,0)`, left `(-1,0)`, up `(0,1)`, down `(0,-1)`. Set by that character's feel animator. |

## Combat (shared)
| Name | Job |
|---|---|
| `Health` | Shared gameplay-truth script (`Assets/Scripts/Combat/`). Plain numeric `CurrentHealth`/`MaxHealth`, `TakeDamage(amount)` / `TakeDamage(amount, hitSourceWorldPosition)`, `Heal(amount)`, `Died` / `HealthChanged` / `Damaged` events. `Damaged` is `(amount, optional hit source)` — fires only when damage lands (feel scripts subscribe here — not `HealthChanged`, which also fires on heal). Used by player, minions, enemies, and bosses alike — see `GameDesignDocument.md` Section 5.1. No display/UI logic lives here. |
| `DamageFlash` | Feel-only script (`Assets/Scripts/Combat/`). On any damageable with a `SpriteRenderer`. Listens to `Health.Damaged`, briefly tints the sprite (`flashColor`, default white) then restores. Overlapping hits restart the timer. |
| `HitSparkOnDamage` | Feel-only script (`Assets/Scripts/Combat/`). On any damageable. Listens to `Health.Damaged`, instantiates shared hit-spark prefab at the victim’s **sprite-slice center**, plays `basic_hit_spark_right` or `basic_hit_spark_left` from hit-source X (enemy further right of attacker → right), then destroys after `destroyAfterSeconds`. |
| `HitSpark` / `BasicHitSpark` | Shared FX prefab (e.g. `Assets/Prefabs/Combat/`). Short one-shot slash overlay with Animator (left + right states). Sorting Layer `Characters`, Order above the victim. |
| `FadeHealthBar` | Feel-only script (`Assets/Scripts/Combat/`). Lives on the shared **`MiniHealthBar`** prefab (child under an actor). Finds `Health` on the parent; shows a small world-space bar above the body sprite after damage (green left / red right); hides after ~3s without healing. Toggles child renderers off while hidden (root stays active so it keeps listening). Use on enemies and minions. |
| `MiniHealthBar` | Shared prefab (`Assets/Prefabs/Combat/`). Drop as a child under any actor that has `Health`. Contains `FadeHealthBar` + red Background + green Fill. |

## Enemies / Bosses
| Name | Job |
|---|---|
| `Enemy` | Orchestrator script (`Assets/Scripts/Enemies/`). `[RequireComponent(typeof(Health))]`, destroys its GameObject when `Health.Died` fires. No movement, no attacking back yet (Phase 2). |
| `EnemyAnimator` | Feel-only script (`Assets/Scripts/Enemies/`). Same Animator contract as `MinionAnimator` / `PlayerAnimator`: **`IsMoving`**, **`MoveX`**, **`MoveY`**. On each enemy alongside `Animator` + `Enemy`. Walk plays once something moves the `Rigidbody2D` (Phase 2 AI). |
| `Rat` | Prefab (`Assets/Prefabs/Enemies/Rat/`). First regular enemy. Feet `CircleCollider2D` (physical), tile-footprint `BoxCollider2D` (**Trigger**, click/Target Lock detection — size per enemy), `Health`, `Enemy`, `EnemyAnimator`, `MiniHealthBar` child, on the `Enemies` layer. Replaces the old `BasicEnemy` placeholder. |

## Data (ScriptableObjects)
| Name | Job |
|---|---|
