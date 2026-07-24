# Naming Canon

Reuse names below across sessions instead of inventing synonyms. Add a line when introducing a public name (script, inspector field, prefab reference, event, tag constant) that future sessions must reuse. Tables grouped by system.

## Core
| Name | Job |
|---|---|
| `Player` (Physics2D layer) | Assigned to the `Player` GameObject. Collision with the `Minions` layer is disabled in Physics 2D → Layer Collision Matrix, so minions can't physically shove the player around. |
| `Minions` (Physics2D layer) | Assigned to minion GameObjects (e.g. `Stone`). Collision with the `Player` layer is disabled — same reason as above. Still collides normally with environment/enemy layers. |
| `Enemies` (Physics2D layer) | Assigned to enemy GameObjects/prefabs (e.g. `Rat`). No Layer Collision Matrix changes — collides normally with everything. Used by `MinionCommandManager`'s Enemy Layer Mask slot to detect "clicked an enemy" via `Physics2D.OverlapPoint` against the enemy's Trigger collider. |
| `CameraFollow` | Presentation-only script (`Assets/Scripts/Core/`). On `Main Camera`. Follows `target` (the Player) and clamps to a per-room `boundsMin`/`boundsMax` rectangle so wide screens (Crop Frame = `None` on Pixel Perfect Camera) never reveal space outside the painted room. Leaving bounds at default (0,0) disables clamping (follow-only) and logs a one-time warning. Adds sibling `CameraShake.Offset` after follow/clamp when present. |
| `CameraShake` | Feel-only script (`Assets/Scripts/Core/`). On `Main Camera` beside `CameraFollow`. Owns `intensity`/`duration` tunables; `Play()` restarts a short decaying random `Offset`. Does not write `transform` — `CameraFollow` applies the offset. |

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
| `MinionSpecial` | Input action (Button) — bound to `F`. Fires ready minion specials (slice A: any `StoneSpecial` with a target in leap range). |

## Minions
| Name | Job |
|---|---|
| `MinionController` | Orchestrator script (`Assets/Scripts/Minions/`). Owns `MinionState` enum (`Idle/Following/MovingToCommand/Attacking/Returning`), movement tunables, `attackDamage`/`attackRange`/`attackSpeed` (hits/sec; interval = `1/attackSpeed`), `aggroRange`/`enemyLayerMask`, `idleReturnTimeout`, and `followTarget` (the player). After each hit, calls sibling `HitSparkOnAttack.Play` if present. Public methods `SendToPosition(Vector2, bool allowAutoAggro)`, `Recall()`, and `Attack(Health)` are called by `MinionCommandManager`. Exposes `AttackDamage`, `TryGetAttackTarget`, and `SetMovementSuppressed` for specials (e.g. Stone leap). `Attacking` moves into `attackRange` of the target then deals `attackDamage` on a repeating `attackSpeed` timer until the target dies, then falls back to `Following`. `TryAutoAggro()` (Sweep behavior) auto-engages the nearest enemy within `aggroRange`, but only while `MovingToCommand` or `Idle` **and** `allowAutoAggro` was `true` for that command (Sweep, not Target Lock) — never during passive `Following`, `Attacking`, or `Returning`. A Sweep-sourced `SendToPosition` call is ignored outright while already `Attacking` (only death or `Recall` breaks off a fight); Target Lock's calls always override. Idle without anything happening for `idleReturnTimeout` (default `10s`) resumes `Following` instead of holding position forever. |
| `MinionCommandInputReader` | Input layer script (`Assets/Scripts/Minions/`). Reads `Click`/`RightClick`/`Point`/`ToggleTargetLock`/`MinionSpecial`. Raises `SendCommandRequested` (with screen position) every frame `Click` is held — lets minions track the cursor live, committing wherever it's released — `RecallRequested` once per `RightClick` press, `TargetLockToggleRequested` once per `ToggleTargetLock` press, and `SpecialRequested` once per `MinionSpecial` (`F`) press. |
| `MinionCommandManager` | Orchestrator script (`Assets/Scripts/Minions/`). Listens to `MinionCommandInputReader` events, converts screen → world position via `targetCamera`, and routes commands to every `MinionController` in the scene. Two modes via public `IsTargetLockActive` (flipped by `TargetLockToggleRequested`, Overlord-inspired): **Sweep (default, off)** — every click is `SendToPosition`; each minion's own `TryAutoAggro` decides what to engage along the way. **Target Lock (on)** — checks the click point against the `Enemies` layer (Enemy Layer Mask slot) and forces every minion to `Attack` that exact enemy, overriding whatever they were doing. `Recall` on `RightClick`. `SpecialRequested` calls `TrySpecial` on every `StoneSpecial` (charge/Tab filter later). Left-click currently targets *all* minions (Tab type-narrowing not built yet). |
| `StoneSpecial` | Orchestrator script (`Assets/Scripts/Minions/`). On **Stone**. Leap slam: validates attack target within `leapRange` (default 5), leaps to land just short (`landStopDistance`), deals `AttackDamage × specialDamageMultiplier` (default 1.5), impact hit-stop + spark, then sibling `CombatKnockback.ApplyTo` along leap dir. Writes `SpriteHopState` during leap. Slice A: no charge gate. |
| `SpriteHopState` | Shared hop-height holder (`Assets/Scripts/Combat/`). On any actor that can hop (Stone, Rat, …). Written by `StoneSpecial` / `CombatKnockback`; read by `SpriteHopFeel`. |
| `SpriteHopFeel` | Feel-only script (`Assets/Scripts/Combat/`). On hopping actors. Lifts assigned **Visual** child from `SpriteHopState` (Shadow stays grounded). Replaces old `StoneSpecialFeel`. |
| `MinionAnimator` | Feel-only script (`Assets/Scripts/Minions/`). Reads `Rigidbody2D.linearVelocity`, sets Animator **`IsMoving`**, **`MoveX`**, **`MoveY`**. Remembers last cardinal facing when stopped so Idle uses the first frame of that walk direction. While `MinionController` is Attacking, faces the attack target via `TryGetCombatFaceDirection` (fixes standing still facing the wrong way). No `flipX`. Animator may live on a **Visual** child (with body SpriteRenderer); auto-finds via `GetComponentInChildren` or an Inspector slot. |
| `IsMoving` | Animator parameter (Bool). `true` = Walk blend tree, `false` = Idle blend tree. Set by that character's feel animator (`MinionAnimator` / `PlayerAnimator` / `EnemyAnimator`). |
| `MoveX` / `MoveY` | Animator parameters (Float). Cardinal facing for 2D Simple Directional blend trees: right `(1,0)`, left `(-1,0)`, up `(0,1)`, down `(0,-1)`. Set by that character's feel animator. |

## Combat (shared)
| Name | Job |
|---|---|
| `Health` | Shared gameplay-truth script (`Assets/Scripts/Combat/`). Plain numeric `CurrentHealth`/`MaxHealth`, `TakeDamage(amount)` / `TakeDamage(amount, hitSourceWorldPosition)`, `Heal(amount)`, `Died` / `HealthChanged` / `Damaged` events. `Damaged` is `(amount, optional hit source)` — fires only when damage lands (feel scripts subscribe here — not `HealthChanged`, which also fires on heal). Used by player, minions, enemies, and bosses alike — see `GameDesignDocument.md` Section 5.1. No display/UI logic lives here. |
| `DamageFlash` | Feel-only script (`Assets/Scripts/Combat/`). On any damageable with a `SpriteRenderer`. Listens to `Health.Damaged`, briefly tints the sprite (`flashColor`, default white) then restores. Overlapping hits restart the timer. |
| `ScreenShakeOnDamaged` | Feel-only script (`Assets/Scripts/Combat/`). On **Player** (player-hit feedback). Listens to `Health.Damaged`, calls `CameraShake.Play()`. Auto-finds `CameraShake` on `Camera.main` if the slot is empty. |
| `HitSparkOnAttack` | Feel-only script (`Assets/Scripts/Combat/`). On the **attacker** (minion/enemy). After a successful hit, orchestrators call `Play(victim, attackerPos)` — instantiates the assigned **Hit Spark Prefab** at the victim’s sprite-slice center. Per-prefab: Stone → `BasicHitSpark`, Rat → `bite_hit_spark`, etc. Optional left/right Animator states (`useDirectionalStates`); turn off (or leave state names empty) for single-clip sparks. |
| `HitSpark` / `BasicHitSpark` | Shared FX prefab (`Assets/Prefabs/Combat/Hitspark/`). Short one-shot slash overlay with Animator (left + right states). Sorting Layer `Characters`, Order `10`. Assign into an attacker’s `HitSparkOnAttack` slot. Basic sparks stay ≤8×8. |
| `bite_hit_spark` | Rat bite FX prefab (`Assets/Prefabs/Combat/Hitspark/`). Single-clip 8×8 chomp overlay (no left/right states). Same sorting as `BasicHitSpark` (`Characters` / Order `10`). Assigned on Rat’s `HitSparkOnAttack`. |
| `AttackLunge` | Feel-only script (`Assets/Scripts/Combat/`). On the **attacker**. After a successful hit, orchestrators call `Play(towardWorldPos)` — tiny nudge toward the victim then ease back. Optional **Visual** Transform (sprite child preferred so Rigidbody/feet stay planted; empty = this Transform). Tunables: `distance`, `outDuration`, `returnDuration`. Pauses mid-lunge while local `HitStopLock` is frozen. One juice option from GDD §5.2 — don’t stack with tilt/scale punch. |
| `HitStopLock` | Shared freeze flag (`Assets/Scripts/Combat/`). On any actor that can be hit-stopped (Player, minions, enemies). `Freeze(duration)` / `IsFrozen` — local only, never `timeScale`. Zeros velocity + pauses Animator while frozen. Overlapping freezes extend the window. |
| `HitStopOnAttack` | Feel-only script (`Assets/Scripts/Combat/`). On the **attacker**. After a hit, calls `Freeze` on this actor’s and the victim’s `HitStopLock` (pair only — rest of the game keeps running). Tunable `duration` (default `0.05`). |
| `CombatKnockback` | Shared gameplay script (`Assets/Scripts/Combat/`). On the **attacker** (e.g. **Stone**), not every enemy. Tunables: `distance`, `duration`, `knockupHeight`. `ApplyTo(victim, direction)` shoves the victim’s `Rigidbody2D`, writes their `SpriteHopState` parabola, and freezes their `HitStopLock` for the shove. |
| `DirectionalShadow` | Feel-only script (`Assets/Scripts/Combat/`). On characters with separate X/Y ground shadows (e.g. Rat). Reads Animator `MoveX`/`MoveY`, swaps **Shadow X** (left/right) vs **Shadow Y** (up/down). **Vertical Facing Offset** nudges local Y only while facing up/down. Auto-finds child `Shadow` / `BlobShadow` if renderer slot empty; auto-finds Animator on self or **Visual** child. |
| `Shadows` (Sorting Layer) | Draws under `Characters` (order: Ground → Walls → Shadows → Characters). Used by blob shadow SpriteRenderers. |
| `basic_shadow` / `rat_shadow_x` / `rat_shadow_y` | Ground shadow sprites (`Assets/Art/Sprites/General/Shadows/`). Round basic for Player/Stone; Rat uses separate X (wide) and Y (tall) ovals swapped by `DirectionalShadow`. |
| `AttackTelegraph` | Feel-only script (`Assets/Scripts/Combat/`). Generic pre-attack warning visual (loud yellow `#e6c317`). **Not used by basic `EnemyCombat`** — reserved for later specials / AoE / boss moves that call `Show` / `Hide`. Requires an assigned child **Telegraph Renderer** (circle/mark sprite ~1 world-unit across). |
| `FadeHealthBar` | Feel-only script (`Assets/Scripts/Combat/`). On **`MiniHealthBar`**: World Space Canvas + UI `Image` fillAmount (green `#408060` left→right over red `#8c322a`). Finds parent `Health`; shows after damage, hides after ~3s. Position = local offset `anchorHeight + heightPadding` above feet (not sprite bounds). |
| `MiniHealthBar` | Shared prefab (`Assets/Prefabs/Combat/Health/`). Child under any actor with `Health`. World Space Canvas + Background/Fill Images + `FadeHealthBar`. |

## Enemies / Bosses
| Name | Job |
|---|---|
| `Enemy` | Orchestrator script (`Assets/Scripts/Enemies/`). `[RequireComponent(typeof(Health))]`, destroys its GameObject when `Health.Died` fires. Death only — movement/attacks live on `EnemyCombat`. |
| `EnemyCombat` | Orchestrator script (`Assets/Scripts/Enemies/`). Shared basic melee loop: Idle → Chase → Attacking (hit on `attackSpeed` cadence, no telegraph). Per-prefab tunables: `moveSpeed`, `aggroRange`, `attackRange`, `attackDamage`, `attackSpeed` (hits/sec), `targetLayerMask` (Player + Minions). Calls `HitSparkOnAttack` on strike. Signature / telegraphed moves = separate scripts later. |
| `EnemyAnimator` | Feel-only script (`Assets/Scripts/Enemies/`). Same Animator contract as `MinionAnimator` / `PlayerAnimator`: **`IsMoving`**, **`MoveX`**, **`MoveY`**. On each enemy alongside `Enemy` (root). Faces chase/attack target via `EnemyCombat.TryGetCombatFaceDirection` while in combat; otherwise walk facing from velocity. Animator may live on a **Visual** child; auto-finds via `GetComponentInChildren` or an Inspector slot. |
| `Rat` | Prefab (`Assets/Prefabs/Enemies/Rat/`). First regular enemy. Feet `CircleCollider2D` (physical), tile-footprint `BoxCollider2D` (**Trigger**, click/Target Lock detection — size per enemy), `Health`, `Enemy`, `EnemyCombat`, `EnemyAnimator`, `HitSparkOnAttack`, `DamageFlash`, `MiniHealthBar` child, on the `Enemies` layer. Replaces the old `BasicEnemy` placeholder. |

## Data (ScriptableObjects)
| Name | Job |
|---|---|
