using System.Collections;
using UnityEngine;

// Orchestrator: Stone leap slam special. F calls TrySpecial when charged + target in leapRange.
// Consumes MinionSpecialCharge when the special starts (windup begin). Tunables live here.
[RequireComponent(typeof(MinionController))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteHopState))]
public class StoneSpecial : MonoBehaviour
{
    public enum LeapPhase
    {
        None,
        Windup,
        Air
    }

    [SerializeField] private float leapRange = 5f;
    [SerializeField] private float landStopDistance = 0.6f;
    [SerializeField] private float specialDamageMultiplier = 1.5f;
    [SerializeField] private float windupDuration = 0.15f;
    [SerializeField] private float leapDuration = 0.5f;
    [SerializeField] private float hopHeight = 2f;
    [SerializeField] private float stunDuration = 1f;

    public bool IsBusy => Phase != LeapPhase.None;
    public LeapPhase Phase { get; private set; } = LeapPhase.None;
    public float HopHeight => hopHeight;

    private MinionController minion;
    private Health selfHealth;
    private Rigidbody2D rb;
    private SpriteHopState hopState;
    private MinionSpecialCharge specialCharge;
    private HitSparkOnAttack hitSparkOnAttack;
    private HitStopOnAttack hitStopOnAttack;
    private CombatKnockback combatKnockback;
    private StoneSlamDustFeel slamDustFeel;
    private Coroutine leapRoutine;

    private void Awake()
    {
        minion = GetComponent<MinionController>();
        selfHealth = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();
        hopState = GetComponent<SpriteHopState>();
        specialCharge = GetComponent<MinionSpecialCharge>();
        hitSparkOnAttack = GetComponent<HitSparkOnAttack>();
        hitStopOnAttack = GetComponent<HitStopOnAttack>();
        combatKnockback = GetComponent<CombatKnockback>();
        slamDustFeel = GetComponent<StoneSlamDustFeel>();

        if (combatKnockback == null)
        {
            Debug.LogWarning(
                $"StoneSpecial on '{name}' has no CombatKnockback — add it on Stone so the slam can shove.",
                this);
        }

        if (specialCharge == null)
        {
            Debug.LogWarning(
                $"StoneSpecial on '{name}' has no MinionSpecialCharge — add it so F stays charge-gated.",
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

        Phase = LeapPhase.None;
        hopState?.Clear();
        minion?.SetMovementSuppressed(false);
    }

    // Returns true if windup+leap started. False if busy / not charged / no target / out of range.
    public bool TrySpecial()
    {
        if (IsBusy) return false;
        if (selfHealth != null && selfHealth.IsDead) return false;
        if (specialCharge == null || !specialCharge.IsReady) return false;
        if (!minion.TryGetAttackTarget(out Health target)) return false;
        if (target == null || target.IsDead) return false;
        if (!ElevationRules.SameElevation(this, target)) return false;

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

        specialCharge.Consume();
        leapRoutine = StartCoroutine(LeapRoutine(target, start, landPos, leapDir));
        return true;
    }

    private IEnumerator LeapRoutine(Health target, Vector2 start, Vector2 landPos, Vector2 leapDir)
    {
        minion.SetMovementSuppressed(true);
        rb.linearVelocity = Vector2.zero;

        Phase = LeapPhase.Windup;
        float windup = Mathf.Max(0f, windupDuration);
        float windupElapsed = 0f;
        while (windupElapsed < windup)
        {
            if (selfHealth != null && selfHealth.IsDead) yield break;
            windupElapsed += Time.deltaTime;
            rb.linearVelocity = Vector2.zero;
            yield return null;
        }

        // Re-sample start so windup didn't leave a stale feet position if something nudged us.
        start = rb.position;

        Phase = LeapPhase.Air;
        float duration = Mathf.Max(0.01f, leapDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (selfHealth != null && selfHealth.IsDead) yield break;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rb.MovePosition(Vector2.Lerp(start, landPos, t));
            hopState.SetHeight(hopHeight * 4f * t * (1f - t), hopHeight);
            yield return null;
        }

        rb.MovePosition(landPos);
        hopState.Clear();
        slamDustFeel?.Play(landPos);

        if (target != null && !target.IsDead && ElevationRules.SameElevation(this, target))
        {
            float damage = minion.AttackDamage * specialDamageMultiplier;
            target.TakeDamage(damage, landPos);
            hitSparkOnAttack?.Play(target, landPos);
            hitStopOnAttack?.Play(target);
            combatKnockback?.ApplyTo(target, leapDir);
            ApplyStun(target);
        }

        Phase = LeapPhase.None;
        minion.SetMovementSuppressed(false);
        leapRoutine = null;
    }

    private void ApplyStun(Health target)
    {
        if (stunDuration <= 0f) return;

        StunState stun = target.GetComponent<StunState>();
        if (stun == null)
        {
            Debug.LogWarning(
                $"StoneSpecial on '{name}' slammed '{target.name}' but that target has no StunState — " +
                "add StunState on the victim so the special can stun.",
                target);
            return;
        }

        stun.Apply(stunDuration);
    }
}
