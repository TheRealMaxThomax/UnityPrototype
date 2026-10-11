using UnityEngine;

// Orchestrator: owns minion state + movement tunables and the gameplay outcome (velocity + damage).
// No input layer (commands come from MinionCommandManager). Hit feel: HitSparkOnAttack / AttackLunge / HitStopOnAttack.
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
    [SerializeField] private float idleReturnTimeout = 10f;

    public MinionState CurrentState { get; private set; } = MinionState.Following;
    public float AttackDamage => attackDamage;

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
    private float idleTimer;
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
                    idleTimer = 0f;
                }
                break;

            case MinionState.Attacking:
                UpdateAttacking();
                break;

            // Idle: holds position at a commanded spot — still watches for a nearby enemy to
            // Sweep-engage (e.g. arrived next to one), just isn't actively moving anymore. If
            // nothing happens for idleReturnTimeout seconds, gives up and resumes Following
            // rather than holding a stale command position forever.
            case MinionState.Idle:
                if (TryAutoAggro()) break;
                rb.linearVelocity = Vector2.zero;
                idleTimer += Time.fixedDeltaTime;
                if (idleTimer >= idleReturnTimeout)
                {
                    CurrentState = MinionState.Following;
                }
                break;

            default:
                rb.linearVelocity = Vector2.zero;
                break;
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
            rb.linearVelocity = toTarget.normalized * moveSpeed;
            return false;
        }

        rb.linearVelocity = Vector2.zero;
        return true;
    }
}
