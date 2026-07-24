using System.Collections;
using UnityEngine;

// Orchestrator: Stone leap slam special. Slice A — F (via MinionCommandManager) calls TrySpecial
// whenever this Stone has a live attack target within leapRange (charge gating comes later).
// Tunables live here. Sibling StoneSpecialFeel reads VisualHopHeight only.
[RequireComponent(typeof(MinionController))]
[RequireComponent(typeof(Rigidbody2D))]
public class StoneSpecial : MonoBehaviour
{
    [SerializeField] private float leapRange = 5f;
    [SerializeField] private float landStopDistance = 0.6f;
    [SerializeField] private float specialDamageMultiplier = 1.5f;
    [SerializeField] private float knockbackDistance = 1f;
    [SerializeField] private float knockbackDuration = 0.12f;
    [SerializeField] private float leapDuration = 0.35f;
    [SerializeField] private float hopHeight = 0.75f;

    public bool IsBusy { get; private set; }
    public float VisualHopHeight { get; private set; }

    private MinionController minion;
    private Rigidbody2D rb;
    private HitSparkOnAttack hitSparkOnAttack;
    private HitStopOnAttack hitStopOnAttack;
    private CombatKnockback combatKnockback;
    private Coroutine leapRoutine;

    private void Awake()
    {
        minion = GetComponent<MinionController>();
        rb = GetComponent<Rigidbody2D>();
        hitSparkOnAttack = GetComponent<HitSparkOnAttack>();
        hitStopOnAttack = GetComponent<HitStopOnAttack>();
        combatKnockback = GetComponent<CombatKnockback>();

        if (combatKnockback == null)
        {
            Debug.LogWarning(
                $"StoneSpecial on '{name}' has no CombatKnockback — add it on Stone so the slam can shove.",
                this);
        }
    }

    private void OnDisable()
    {
        if (leapRoutine != null)
        {
            StopCoroutine(leapRoutine);
            leapRoutine = null;
        }

        IsBusy = false;
        VisualHopHeight = 0f;
        minion?.SetMovementSuppressed(false);
    }

    // Returns true if the leap started. False if busy / no target / out of range / dead target.
    public bool TrySpecial()
    {
        if (IsBusy) return false;
        if (!minion.TryGetAttackTarget(out Health target)) return false;
        if (target == null || target.IsDead) return false;

        Vector2 start = rb.position;
        Vector2 targetPos = target.transform.position;
        float distance = Vector2.Distance(start, targetPos);
        if (distance > leapRange) return false;

        Vector2 toTarget = targetPos - start;
        Vector2 leapDir;
        Vector2 landPos;

        if (toTarget.sqrMagnitude < 0.0001f)
        {
            leapDir = Vector2.down;
            landPos = start;
        }
        else
        {
            leapDir = toTarget.normalized;
            float landDistance = Mathf.Max(0f, distance - landStopDistance);
            landPos = start + leapDir * landDistance;
        }

        leapRoutine = StartCoroutine(LeapRoutine(target, start, landPos, leapDir));
        return true;
    }

    private IEnumerator LeapRoutine(Health target, Vector2 start, Vector2 landPos, Vector2 leapDir)
    {
        IsBusy = true;
        minion.SetMovementSuppressed(true);
        rb.linearVelocity = Vector2.zero;

        float duration = Mathf.Max(0.01f, leapDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rb.MovePosition(Vector2.Lerp(start, landPos, t));
            // Parabola: 0 at start/end, 1 at mid-air.
            VisualHopHeight = hopHeight * 4f * t * (1f - t);
            yield return null;
        }

        rb.MovePosition(landPos);
        VisualHopHeight = 0f;

        if (target != null && !target.IsDead)
        {
            float damage = minion.AttackDamage * specialDamageMultiplier;
            target.TakeDamage(damage, landPos);
            hitSparkOnAttack?.Play(target, landPos);
            // Impact hit-stop still plays (pair freeze) — not removed for specials.
            hitStopOnAttack?.Play(target);
            combatKnockback?.ApplyTo(target, leapDir, knockbackDistance, knockbackDuration);
        }

        IsBusy = false;
        minion.SetMovementSuppressed(false);
        leapRoutine = null;
    }
}
