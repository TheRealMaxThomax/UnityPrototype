using System;
using System.Collections;
using UnityEngine;

// Orchestrator: Stage 1 dodge — short dash, brief i-frames, cooldown, pass through enemies.
// Feel lives on PlayerDodgeFeel. Movement yields while IsDodging (see PlayerMovement).
// Tunables locked in GDD §3.3 (playtest freely in the Inspector).
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(Health))]
public class PlayerDodge : MonoBehaviour
{
    [SerializeField] private float dashDistance = 3f;
    [Tooltip("Total dash length. Keep slightly above Invulnerability Duration so a short vulnerable tail remains.")]
    [SerializeField] private float dashDuration = 0.14f;
    [SerializeField] private float invulnerabilityDuration = 0.12f;
    [SerializeField] private float cooldown = 1.5f;

    public bool IsDodging { get; private set; }

    public event Action DodgeStarted;
    public event Action DodgeEnded;

    private Rigidbody2D rb;
    private PlayerInputReader playerInput;
    private Health health;
    private HitStopLock hitStopLock;
    private DefeatHandler defeatHandler;
    private Vector2 lastFacing = Vector2.down;
    private float cooldownReadyTime;
    private Coroutine dashRoutine;
    private int enemyLayerLow = -1;
    private int enemyLayerHigh = -1;
    private int ignoringEnemyLayerId = -1;
    private int ignoreFromLayer = -1;
    private bool ignoringEnemyLayer;
    private ActorElevation actorElevation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputReader>();
        health = GetComponent<Health>();
        hitStopLock = GetComponent<HitStopLock>();
        defeatHandler = GetComponent<DefeatHandler>();
        actorElevation = GetComponent<ActorElevation>();

        enemyLayerLow = LayerMask.NameToLayer("Enemies");
        enemyLayerHigh = LayerMask.NameToLayer("EnemiesHigh");
        if (enemyLayerLow < 0)
        {
            Debug.LogWarning(
                $"PlayerDodge on '{name}' can't find Enemies layer — dodge won't pass through low enemies.",
                this);
        }

        if (enemyLayerHigh < 0)
        {
            Debug.LogWarning(
                $"PlayerDodge on '{name}' can't find EnemiesHigh layer — dodge won't pass through high enemies.",
                this);
        }
    }

    private void OnEnable()
    {
        if (playerInput != null)
        {
            playerInput.DodgeRequested += HandleDodgeRequested;
        }

        if (actorElevation != null)
        {
            actorElevation.ElevationChanged += HandleElevationChanged;
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            playerInput.DodgeRequested -= HandleDodgeRequested;
        }

        if (actorElevation != null)
        {
            actorElevation.ElevationChanged -= HandleElevationChanged;
        }

        if (dashRoutine != null)
        {
            StopCoroutine(dashRoutine);
            dashRoutine = null;
        }

        EndDodgeCleanup(invokeEnded: IsDodging);
    }

    private void HandleElevationChanged(int _)
    {
        // Physics layer may have changed mid-dash (stair zone) — refresh pass-through.
        if (IsDodging)
        {
            SetEnemyPassThrough(true);
        }
    }

    private void Update()
    {
        Vector2 move = playerInput != null ? playerInput.MoveInput : Vector2.zero;
        if (move.sqrMagnitude > 0.0001f)
        {
            // Remember a cardinal facing for standing-still dodges (matches walk facing).
            lastFacing = ToCardinal(move);
        }
    }

    private void HandleDodgeRequested()
    {
        if (IsDodging) return;
        if (Time.time < cooldownReadyTime) return;
        if (health != null && health.IsDead) return;
        if (defeatHandler != null && defeatHandler.IsControlLocked) return;
        if (hitStopLock != null && hitStopLock.IsFrozen) return;

        Vector2 move = playerInput != null ? playerInput.MoveInput : Vector2.zero;
        // Moving: dash along stick/keys (diagonals OK). Still: last cardinal facing.
        Vector2 direction = move.sqrMagnitude > 0.0001f ? move.normalized : lastFacing;
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.down;
        }

        cooldownReadyTime = Time.time + Mathf.Max(0f, cooldown);
        dashRoutine = StartCoroutine(DashRoutine(direction.normalized));
    }

    private IEnumerator DashRoutine(Vector2 direction)
    {
        IsDodging = true;
        float duration = Mathf.Max(0.01f, dashDuration);
        float speed = dashDistance / duration;

        SetEnemyPassThrough(true);
        health?.GrantInvulnerability(invulnerabilityDuration);
        DodgeStarted?.Invoke();

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (defeatHandler != null && defeatHandler.IsControlLocked)
            {
                break;
            }

            if (hitStopLock != null && hitStopLock.IsFrozen)
            {
                rb.linearVelocity = Vector2.zero;
                yield return new WaitForFixedUpdate();
                continue;
            }

            rb.linearVelocity = direction * speed;
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;
        EndDodgeCleanup(invokeEnded: true);
        dashRoutine = null;
    }

    private void EndDodgeCleanup(bool invokeEnded)
    {
        bool wasDodging = IsDodging;
        IsDodging = false;
        SetEnemyPassThrough(false);

        if (invokeEnded && wasDodging)
        {
            DodgeEnded?.Invoke();
        }
    }

    // Pass through enemies at the player's current height only (Player↔Enemies, PlayerHigh↔EnemiesHigh).
    private int ResolveEnemyLayerForPassThrough()
    {
        int playerHigh = LayerMask.NameToLayer("PlayerHigh");
        if (playerHigh >= 0 && gameObject.layer == playerHigh)
        {
            return enemyLayerHigh;
        }

        return enemyLayerLow;
    }

    private void SetEnemyPassThrough(bool ignore)
    {
        int enemyLayer = ResolveEnemyLayerForPassThrough();
        if (enemyLayer < 0) return;

        int currentLayer = gameObject.layer;
        if (ignore)
        {
            if (ignoringEnemyLayer && ignoreFromLayer == currentLayer && ignoringEnemyLayerId == enemyLayer)
            {
                return;
            }

            if (ignoringEnemyLayer && ignoreFromLayer >= 0 && ignoringEnemyLayerId >= 0)
            {
                Physics2D.IgnoreLayerCollision(ignoreFromLayer, ignoringEnemyLayerId, false);
            }

            Physics2D.IgnoreLayerCollision(currentLayer, enemyLayer, true);
            ignoreFromLayer = currentLayer;
            ignoringEnemyLayerId = enemyLayer;
            ignoringEnemyLayer = true;
            return;
        }

        if (!ignoringEnemyLayer) return;

        int clearLayer = ignoreFromLayer >= 0 ? ignoreFromLayer : currentLayer;
        int clearEnemyLayer = ignoringEnemyLayerId >= 0 ? ignoringEnemyLayerId : enemyLayer;
        Physics2D.IgnoreLayerCollision(clearLayer, clearEnemyLayer, false);
        ignoringEnemyLayer = false;
        ignoreFromLayer = -1;
        ignoringEnemyLayerId = -1;
    }

    private static Vector2 ToCardinal(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            return new Vector2(Mathf.Sign(input.x), 0f);
        }

        return new Vector2(0f, Mathf.Sign(input.y));
    }
}
