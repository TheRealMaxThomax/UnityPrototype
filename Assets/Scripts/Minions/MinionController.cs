using System;
using UnityEngine;

// Orchestrator: owns minion state + movement tunables and the gameplay outcome (velocity + damage).
// No input layer (commands come from MinionCommandManager). Hit feel: HitSparkOnAttack / AttackLunge / HitStopOnAttack.
// Reach (leash): obeys MinionCommandCircle — drops targets outside Reach, ignores them for auto-aggro,
// and sprints back to the player if left outside the circle too long. Leash feel: MinionLeashFeel.
// Death leave-field is Minion (Health.Died → Destroy); this script stops acting while IsDead until destroy.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class MinionController : MonoBehaviour
{
    public enum MinionState
    {
        Idle,
        Following,
        MovingToCommand,
        Attacking,
        Returning
    }

    [SerializeField] private Transform followTarget;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float followStopDistance = 1f;
    [SerializeField] private float commandStopDistance = 0.2f;
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackSpeed = 0.3f;
    [SerializeField] private float aggroRange = 5f;
    [SerializeField] private LayerMask enemyLayerMask;
    [Header("Reach (leash)")]
    [Tooltip("Seconds a minion can sit outside Reach (player moved away) before it sprints back.")]
    [SerializeField] private float leashGraceSeconds = 2f;
    [Tooltip("Move speed multiplier while sprinting back into Reach.")]
    [SerializeField] private float sprintSpeedMultiplier = 1.6f;
    [Tooltip("After crossing back into Reach, keep sprinting until this many world units INSIDE the rim " +
             "(closer to the player) before slowing to normal speed. 0 = stop sprinting right at the rim.")]
    [SerializeField] private float sprintStopInset = 1.5f;
    [Tooltip("Seconds a minion keeps attacking a target that has left Reach (enemy stepped or was pushed past the rim) " +
             "before it drops it. Applies to Target Lock too. If the target comes back inside, nothing is dropped. 0 = drop instantly.")]
    [SerializeField] private float attackReachGraceSeconds = 0.75f;
    [Tooltip("After dropping an out-of-Reach target, don't auto-pick that same target again for this long.")]
    [SerializeField] private float unreachableRetargetDelay = 1f;

    public MinionState CurrentState { get; private set; } = MinionState.Following;
    public float AttackDamage => attackDamage;

    // Feel scripts (MinionLeashFeel) read these.
    public bool IsSprintingBack { get; private set; }
    public float SprintSpeedMultiplier => sprintSpeedMultiplier;
    public event Action UnreachableTargetDropped;

    private Rigidbody2D rb;
    private Health selfHealth;
    private HitStopLock hitStopLock;
    private HitSparkOnAttack hitSparkOnAttack;
    private AttackLunge attackLunge;
    private HitStopOnAttack hitStopOnAttack;
    private MinionSpecialCharge specialCharge;
    private Vector2 commandTarget;
    private Health attackTarget;
    private bool attackTargetFromTargetLock;
    private float nextAttackReadyTime;
    private MinionCommandCircle commandCircle;
    private float outsideReachTimer;
    private float targetOutsideReachTimer;
    private Health unreachableTarget;
    private float unreachableUntil;
    private bool autoAggroEnabled;
    private bool movementSuppressed;
    private float AttackInterval => 1f / Mathf.Max(0.01f, attackSpeed);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        selfHealth = GetComponent<Health>();
        hitStopLock = GetComponent<HitStopLock>();
        hitSparkOnAttack = GetComponent<HitSparkOnAttack>();
        attackLunge = GetComponent<AttackLunge>();
        hitStopOnAttack = GetComponent<HitStopOnAttack>();
        specialCharge = GetComponent<MinionSpecialCharge>();
        commandCircle = FindFirstObjectByType<MinionCommandCircle>();

        if (commandCircle == null)
        {
            Debug.LogWarning($"MinionController on '{name}' found no MinionCommandCircle in the scene — add it to " +
                "the Player. Without it Reach (leash) isn't enforced and minions act at any distance.", this);
        }

        if (enemyLayerMask.value == 0)
        {
            Debug.LogWarning($"MinionController on '{name}' has no Enemy Layer Mask assigned — Sweep " +
                "auto-aggro (engaging enemies encountered while moving to a command) won't do anything.", this);
        }

        if (hitSparkOnAttack == null)
        {
            Debug.LogWarning(
                $"MinionController on '{name}' has no HitSparkOnAttack — add that feel script and " +
                "assign a Hit Spark Prefab (e.g. BasicHitSpark) so hits show FX on the target.",
                this);
        }
    }

    // Called by MinionCommandManager on a left-click send command. allowAutoAggro reflects
    // which command mode issued this (true = Sweep, false = Target Lock) — see TryAutoAggro.
    // Sweep-sourced commands never interrupt a minion that's already Attacking (only death or
    // Recall pulls it off a target it's committed to); Target Lock always obeys the latest
    // click, cancelling an in-progress attack to redirect if needed.
    public void SendToPosition(Vector2 worldPosition, bool allowAutoAggro)
    {
        if (selfHealth != null && selfHealth.IsDead) return;
        if (allowAutoAggro && CurrentState == MinionState.Attacking) return;

        commandTarget = worldPosition;
        CurrentState = MinionState.MovingToCommand;
        autoAggroEnabled = allowAutoAggro;
    }

    // Called by MinionCommandManager on a right-click recall.
    public void Recall()
    {
        if (selfHealth != null && selfHealth.IsDead) return;
        attackTarget = null;
        attackTargetFromTargetLock = false;
        CurrentState = MinionState.Returning;
    }

    // Called by MinionCommandManager when a click lands on an enemy. Guarded so repeated
    // calls (fired every frame while the click is held, same as SendToPosition) don't keep
    // resetting combat state every frame. Does not refresh attack cooldown — spam click/recall
    // cannot force instant hits.
    // fromTargetLock: keep chasing across height but only deal damage at same elevation (v2).
    public void Attack(Health target, bool fromTargetLock = false)
    {
        if (selfHealth != null && selfHealth.IsDead) return;
        if (CurrentState == MinionState.Attacking && attackTarget == target
            && attackTargetFromTargetLock == fromTargetLock)
        {
            return;
        }

        attackTarget = target;
        attackTargetFromTargetLock = fromTargetLock;
        targetOutsideReachTimer = 0f;
        CurrentState = MinionState.Attacking;
    }

    // Feel scripts (MinionAnimator) read this so Idle facing tracks the attack target while standing still.
    public bool TryGetCombatFaceDirection(out Vector2 direction)
    {
        if (CurrentState == MinionState.Attacking && attackTarget != null && !attackTarget.IsDead)
        {
            direction = (Vector2)attackTarget.transform.position - rb.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                return true;
            }
        }

        direction = default;
        return false;
    }

    // Specials (e.g. StoneSpecial) read the current attack target without owning combat state.
    public bool TryGetAttackTarget(out Health target)
    {
        if (CurrentState == MinionState.Attacking && attackTarget != null && !attackTarget.IsDead)
        {
            target = attackTarget;
            return true;
        }

        target = null;
        return false;
    }

    // Specials set this while they drive the Rigidbody (leap, etc.) so FixedUpdate doesn't steer.
    public void SetMovementSuppressed(bool suppressed)
    {
        movementSuppressed = suppressed;
        if (suppressed)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        if (selfHealth != null && selfHealth.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (hitStopLock != null && hitStopLock.IsFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (movementSuppressed)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        UpdateLeash();

        switch (CurrentState)
        {
            case MinionState.Following:
                MoveToward(FollowTargetPosition(), followStopDistance);
                break;

            case MinionState.Returning:
                if (MoveToward(FollowTargetPosition(), followStopDistance))
                {
                    CurrentState = MinionState.Following;
                }
                break;

            case MinionState.MovingToCommand:
                if (TryAutoAggro()) break;
                if (MoveToward(commandTarget, commandStopDistance))
                {
                    CurrentState = MinionState.Idle;
                }
                break;

            case MinionState.Attacking:
                UpdateAttacking();
                break;

            // Idle: holds position at a commanded spot — still watches for a nearby enemy to
            // Sweep-engage (e.g. arrived next to one), just isn't actively moving anymore.
            // No idle timer: the Reach leash is the return mechanism (UpdateLeash) — the minion
            // holds this spot as long as it stays inside the circle.
            case MinionState.Idle:
                if (TryAutoAggro()) break;
                rb.linearVelocity = Vector2.zero;
                break;

            default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    // True if the point is inside Reach. No MinionCommandCircle in the scene = unlimited reach
    // (the Awake warning tells Max to add it). Specials use this to gate their start.
    public bool IsInReach(Vector2 worldPosition)
    {
        return commandCircle == null || commandCircle.IsWithinReach(worldPosition);
    }

    // Reach leash for the minion itself (rule 5). Outside the circle for leashGraceSeconds
    // (player may walk back) -> abandon whatever it was doing and sprint back toward the player.
    // Sprint (speed boost) lasts until the minion is sprintStopInset inside the rim (a bit closer to
    // the player than just crossing the line); it then finishes the walk to the player at normal speed
    // via Returning -> Following. A new command (no longer Returning/Following) also ends the sprint.
    private void UpdateLeash()
    {
        if (IsInReach(rb.position))
        {
            outsideReachTimer = 0f;

            if (IsSprintingBack)
            {
                bool stillReturning = CurrentState == MinionState.Following || CurrentState == MinionState.Returning;
                if (!stillReturning || IsInsideSprintStopRadius(rb.position))
                {
                    IsSprintingBack = false;
                }
            }

            return;
        }

        outsideReachTimer += Time.fixedDeltaTime;
        if (outsideReachTimer < leashGraceSeconds) return;

        IsSprintingBack = true;

        if (CurrentState != MinionState.Following && CurrentState != MinionState.Returning)
        {
            attackTarget = null;
            attackTargetFromTargetLock = false;
            CurrentState = MinionState.Returning;
        }
    }

    // True once the point is sprintStopInset inside the rim (never smaller than the follow stop distance,
    // so the sprint can't outlast the walk to the player).
    private bool IsInsideSprintStopRadius(Vector2 worldPosition)
    {
        if (commandCircle == null) return true;

        float stopRadius = Mathf.Max(followStopDistance, commandCircle.Radius - sprintStopInset);
        return (worldPosition - commandCircle.Center).sqrMagnitude <= stopRadius * stopRadius;
    }

    // Drops an enemy that's outside Reach (rule 4). Remembers it briefly so the same enemy
    // isn't re-picked every frame while it hovers near the rim. Elevation drops don't use this.
    private void DropUnreachableTarget()
    {
        unreachableTarget = attackTarget;
        unreachableUntil = Time.time + unreachableRetargetDelay;
        targetOutsideReachTimer = 0f;
        attackTarget = null;
        attackTargetFromTargetLock = false;
        UnreachableTargetDropped?.Invoke();

        Health next = FindNearestEnemyInAggroRange();
        if (next != null)
        {
            Attack(next);
        }
        else
        {
            CurrentState = MinionState.Following;
        }
    }

    // Sweep behavior: while actively carrying out a Sweep-sourced move command (travelling to
    // it, or holding position once arrived), automatically engage the nearest enemy that comes
    // within aggroRange — lets one command sweep into multiple nearby enemies instead of
    // requiring a precise click per target. Gated by autoAggroEnabled so a Target Lock-sourced
    // command (e.g. "run to this spot and stay") never auto-engages anything along the way.
    // Deliberately never called from Following (passive, no command given), Attacking (already
    // committed to a target), or Returning (recall should never get distracted) — see the
    // FixedUpdate switch above.
    private bool TryAutoAggro()
    {
        if (!autoAggroEnabled) return false;

        Health nearest = FindNearestEnemyInAggroRange();
        if (nearest == null) return false;

        Attack(nearest);
        return true;
    }

    // Nearest living enemy within aggroRange, or null. Used by Sweep TryAutoAggro and by
    // post-kill retarget (UpdateAttacking) — that path ignores autoAggroEnabled so a kill
    // always chains if something is still in range.
    private Health FindNearestEnemyInAggroRange()
    {
        if (enemyLayerMask.value == 0) return null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(rb.position, aggroRange, enemyLayerMask);
        if (hits.Length == 0) return null;

        Health nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null || health.IsDead) continue;
            if (!ElevationRules.SameElevation(this, health)) continue;
            // Reach (rules 4 + 8): never auto-pick an enemy outside the circle, nor the one we
            // just dropped for being unreachable (short debounce).
            if (!IsInReach(health.transform.position)) continue;
            if (health == unreachableTarget && Time.time < unreachableUntil) continue;

            float distance = Vector2.Distance(rb.position, health.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = health;
            }
        }

        return nearest;
    }

    private void UpdateAttacking()
    {
        // Target died (or was destroyed) — chain to the nearest living enemy in aggroRange,
        // otherwise resume following the player.
        if (attackTarget == null || attackTarget.IsDead)
        {
            attackTarget = null;
            Health next = FindNearestEnemyInAggroRange();
            if (next != null)
            {
                Attack(next);
            }
            else
            {
                CurrentState = MinionState.Following;
            }
            return;
        }

        // Target walked (or was pushed) outside Reach — keep fighting for attackReachGraceSeconds (same idea
        // as the minion's own leash grace), then drop it, even under Target Lock. Back inside = timer resets.
        if (IsInReach(attackTarget.transform.position))
        {
            targetOutsideReachTimer = 0f;
        }
        else
        {
            targetOutsideReachTimer += Time.fixedDeltaTime;
            if (targetOutsideReachTimer >= attackReachGraceSeconds)
            {
                DropUnreachableTarget();
                return;
            }
        }

        if (!ElevationRules.SameElevation(this, attackTarget))
        {
            if (!attackTargetFromTargetLock)
            {
                attackTarget = null;
                attackTargetFromTargetLock = false;
                Health next = FindNearestEnemyInAggroRange();
                if (next != null)
                {
                    Attack(next);
                }
                else
                {
                    CurrentState = MinionState.Following;
                }

                return;
            }
        }

        if (!MoveToward(attackTarget.transform.position, attackRange))
        {
            return;
        }

        // Ready on first engagement (nextAttackReadyTime starts at 0). After a hit, cooldown
        // must elapse even if the player recalls and re-commands.
        if (Time.time < nextAttackReadyTime) return;

        if (!ElevationRules.SameElevation(this, attackTarget))
        {
            return;
        }

        attackTarget.TakeDamage(attackDamage, rb.position);
        hitSparkOnAttack?.Play(attackTarget, rb.position);
        attackLunge?.Play(attackTarget.transform.position);
        hitStopOnAttack?.Play(attackTarget);
        specialCharge?.RegisterHit();
        nextAttackReadyTime = Time.time + AttackInterval;
    }

    private Vector2 FollowTargetPosition()
    {
        if (followTarget == null)
        {
            Debug.LogWarning($"MinionController on '{name}' has no Follow Target assigned — drag the Player " +
                "into the Follow Target slot in the Inspector.", this);
            return rb.position;
        }

        return followTarget.position;
    }

    // Moves toward targetPosition; returns true once within stopDistance (arrived).
    private bool MoveToward(Vector2 targetPosition, float stopDistance)
    {
        Vector2 toTarget = targetPosition - rb.position;
        if (toTarget.magnitude > stopDistance)
        {
            float speed = IsSprintingBack ? moveSpeed * sprintSpeedMultiplier : moveSpeed;
            rb.linearVelocity = toTarget.normalized * speed;
            return false;
        }

        rb.linearVelocity = Vector2.zero;
        return true;
    }
}
