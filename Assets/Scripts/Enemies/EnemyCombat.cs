using UnityEngine;

// Orchestrator: shared chase → hit → cooldown for basic melee enemies (same cadence idea
// as MinionController — no telegraph on basics). Tunables are per-prefab. Signature /
// AoE moves can add AttackTelegraph later on their own scripts.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class EnemyCombat : MonoBehaviour
{
    public enum CombatState
    {
        Idle,
        Chase,
        Attacking
    }

    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float aggroRange = 5f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackSpeed = 0.3f;
    [SerializeField] private LayerMask targetLayerMask;

    public CombatState CurrentState { get; private set; } = CombatState.Idle;

    private Rigidbody2D rb;
    private Health selfHealth;
    private HitStopLock hitStopLock;
    private StunState stunState;
    private HitSparkOnAttack hitSparkOnAttack;
    private AttackLunge attackLunge;
    private HitStopOnAttack hitStopOnAttack;
    private Health attackTarget;
    private float nextAttackReadyTime;
    private float AttackInterval => 1f / Mathf.Max(0.01f, attackSpeed);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        selfHealth = GetComponent<Health>();
        hitStopLock = GetComponent<HitStopLock>();
        stunState = GetComponent<StunState>();
        hitSparkOnAttack = GetComponent<HitSparkOnAttack>();
        attackLunge = GetComponent<AttackLunge>();
        hitStopOnAttack = GetComponent<HitStopOnAttack>();

        if (targetLayerMask.value == 0)
        {
            Debug.LogWarning(
                $"EnemyCombat on '{name}' has no Target Layer Mask assigned — it will never " +
                "aggro Player/Minions. Set the mask to Player + Minions in the Inspector.",
                this);
        }

        if (GetComponentInChildren<ActorElevation>(true) == null)
        {
            Debug.LogWarning(
                $"EnemyCombat on '{name}' has no ActorElevation on this object or its children — " +
                "elevation combat treats this enemy as height 0. Add ActorElevation (e.g. Initial Elevation 1 on the lip).",
                this);
        }
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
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

        // Stun outlasts knockback hit-stop — keep target, just don't chase/bite until it ends.
        // Pause basic attack cooldown while stunned (fair middle: doesn't reset, doesn't keep ticking).
        if (stunState != null && stunState.IsStunned)
        {
            rb.linearVelocity = Vector2.zero;
            if (nextAttackReadyTime > Time.time)
            {
                nextAttackReadyTime += Time.fixedDeltaTime;
            }

            return;
        }

        switch (CurrentState)
        {
            case CombatState.Idle:
                UpdateIdle();
                break;
            case CombatState.Chase:
                UpdateChase();
                break;
            case CombatState.Attacking:
                UpdateAttacking();
                break;
        }
    }

    private void UpdateIdle()
    {
        rb.linearVelocity = Vector2.zero;

        Health nearest = FindNearestTarget(aggroRange);
        if (nearest == null) return;

        attackTarget = nearest;
        CurrentState = CombatState.Chase;
    }

    private void UpdateChase()
    {
        if (!IsTargetValid(attackTarget) || DistanceTo(attackTarget) > aggroRange)
        {
            ClearTargetAndIdle();
            return;
        }

        if (!ElevationRules.SameElevation(this, attackTarget))
        {
            ClearTargetAndIdle();
            return;
        }

        if (DistanceTo(attackTarget) <= attackRange)
        {
            CurrentState = CombatState.Attacking;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)attackTarget.transform.position - rb.position;
        rb.linearVelocity = toTarget.normalized * moveSpeed;
    }

    // In range: hit when cooldown is ready. First engagement is instant (ready time starts at 0);
    // after a hit, attackSpeed must elapse — leaving/re-entering range does not skip it.
    private void UpdateAttacking()
    {
        if (!IsTargetValid(attackTarget) || DistanceTo(attackTarget) > aggroRange)
        {
            ClearTargetAndIdle();
            return;
        }

        if (!ElevationRules.SameElevation(this, attackTarget))
        {
            ClearTargetAndIdle();
            return;
        }

        if (DistanceTo(attackTarget) > attackRange)
        {
            CurrentState = CombatState.Chase;
            return;
        }

        rb.linearVelocity = Vector2.zero;
        if (Time.time < nextAttackReadyTime) return;

        attackTarget.TakeDamage(attackDamage, rb.position);
        hitSparkOnAttack?.Play(attackTarget, rb.position);
        attackLunge?.Play(attackTarget.transform.position);
        hitStopOnAttack?.Play(attackTarget);
        nextAttackReadyTime = Time.time + AttackInterval;
    }

    // Feel scripts (EnemyAnimator) read this so facing tracks the chase/attack target while standing still.
    public bool TryGetCombatFaceDirection(out Vector2 direction)
    {
        if ((CurrentState == CombatState.Chase || CurrentState == CombatState.Attacking)
            && IsTargetValid(attackTarget))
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

    private void ClearTargetAndIdle()
    {
        attackTarget = null;
        CurrentState = CombatState.Idle;
        rb.linearVelocity = Vector2.zero;
    }

    private Health FindNearestTarget(float range)
    {
        if (targetLayerMask.value == 0) return null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(rb.position, range, targetLayerMask);
        Health nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null || health.IsDead) continue;
            if (health == selfHealth) continue;
            if (!ElevationRules.SameElevation(this, health)) continue;

            float distance = Vector2.Distance(rb.position, hit.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = health;
            }
        }

        return nearest;
    }

    private static bool IsTargetValid(Health target)
    {
        return target != null && !target.IsDead;
    }

    private float DistanceTo(Health target)
    {
        return Vector2.Distance(rb.position, target.transform.position);
    }
}
