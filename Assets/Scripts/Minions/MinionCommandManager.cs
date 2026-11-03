using System;
using UnityEngine;

// Orchestrator: turns raw command-input events into gameplay outcomes — telling minions
// where to go, or what to attack. Left-click always targets all active minions for now
// (Tab-narrowing to a single type comes later, once there's more than one minion type to
// choose between).
//
// Two command modes (Overlord-inspired): Target Lock OFF (default/"Sweep") always issues a
// move-to-position order and lets each minion's own MinionController.TryAutoAggro decide what
// to engage along the way — good for clearing a general area without precise per-enemy clicks.
// Target Lock ON forces every minion onto the exact enemy under the cursor, overriding whatever
// they were doing — for picking one priority target out of a crowd.
//
// LockedTarget = the enemy committed under Target Lock (outline feel reads this). Cleared when
// mode turns off, click misses / hits ground while locked, recall, that enemy dies, or it leaves Reach. Sweep never sets it.
//
// Reach (leash): click destinations are clamped to the rim of MinionCommandCircle; an enemy outside
// Reach can't be Target-Locked (the click becomes a plain move-to-rim command instead).
[RequireComponent(typeof(MinionCommandInputReader))]
public class MinionCommandManager : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private LayerMask enemyLayerMask;

    public bool IsTargetLockActive { get; private set; }

    // Read-only so feel scripts (ReachCursorFeel hover) agree with what's actually commandable.
    public LayerMask EnemyLayerMask => enemyLayerMask;

    // Enemy Health currently designated by Target Lock click. Null in Sweep / when cleared.
    public Health LockedTarget { get; private set; }

    public event Action LockedTargetChanged;

    // Raised for every plain move order (not Target Lock attacks): final destination (already clamped to
    // Reach) + whether the click was actually cut off by the rim. Fires every frame the click is held.
    // MinionCommandFeel reads this for the move marker + rim echo; nothing here depends on it.
    public event Action<Vector2, bool> MoveCommandIssued;

    private MinionCommandInputReader inputReader;
    private DefeatHandler defeatHandler;
    private MinionCommandCircle commandCircle;

    private void Awake()
    {
        inputReader = GetComponent<MinionCommandInputReader>();
        defeatHandler = FindFirstObjectByType<DefeatHandler>();
        commandCircle = FindFirstObjectByType<MinionCommandCircle>();

        if (commandCircle == null)
        {
            Debug.LogWarning($"MinionCommandManager on '{name}' found no MinionCommandCircle in the scene — add it to " +
                "the Player. Without it Reach isn't enforced: clicks aren't clamped and any enemy can be locked.", this);
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning($"MinionCommandManager on '{name}' couldn't find a camera — assign one in the " +
                "Target Camera slot, or make sure a Camera is tagged MainCamera.", this);
        }

        if (enemyLayerMask.value == 0)
        {
            Debug.LogWarning($"MinionCommandManager on '{name}' has no Enemy Layer Mask assigned — Target " +
                "Lock's precise attack-this-exact-enemy behavior won't work (falls back to send-to-position) " +
                "until it's set. Sweep (default) mode is unaffected — it doesn't check this mask at all.", this);
        }
    }

    private bool IsPlayerControlLocked =>
        defeatHandler != null && defeatHandler.IsControlLocked;

    private void OnEnable()
    {
        inputReader.SendCommandRequested += HandleSendCommand;
        inputReader.RecallRequested += HandleRecall;
        inputReader.TargetLockToggleRequested += HandleTargetLockToggle;
        inputReader.SpecialRequested += HandleSpecial;
    }

    private void OnDisable()
    {
        inputReader.SendCommandRequested -= HandleSendCommand;
        inputReader.RecallRequested -= HandleRecall;
        inputReader.TargetLockToggleRequested -= HandleTargetLockToggle;
        inputReader.SpecialRequested -= HandleSpecial;
        ClearLockedTarget();
    }

    private void HandleSendCommand(Vector2 screenPosition)
    {
        if (IsPlayerControlLocked) return;
        if (targetCamera == null) return;

        Vector2 worldPosition = targetCamera.ScreenToWorldPoint(screenPosition);
        Health targetHealth = null;

        if (IsTargetLockActive)
        {
            // Target Lock only: an enemy's click-detection Trigger collider at this point means
            // "force everyone onto this exact enemy" — checked fresh every frame so dragging
            // on/off an enemy while still holding the click re-routes accordingly. In Sweep
            // (default) mode this check is skipped entirely — every click is just a move order.
            Collider2D hit = Physics2D.OverlapPoint(worldPosition, enemyLayerMask);
            targetHealth = hit != null ? hit.GetComponent<Health>() : null;

            // Reach: an enemy outside the circle can't be locked — the click falls through to a
            // move-to-rim command below (and clears any previous lock).
            if (targetHealth != null && !IsInReach(targetHealth.transform.position))
            {
                targetHealth = null;
            }

            if (targetHealth != null)
            {
                SetLockedTarget(targetHealth);
            }
            else
            {
                // Clicked empty ground (or left the enemy) while Target Lock is on.
                ClearLockedTarget();
            }
        }

        // Click beyond the rim -> the point on the rim along player -> click (minions head as
        // far as they can in the clicked direction; never a silent failed command).
        Vector2 destination = commandCircle != null ? commandCircle.ClampToReach(worldPosition) : worldPosition;

        if (targetHealth == null)
        {
            bool wasClamped = commandCircle != null && !commandCircle.IsWithinReach(worldPosition);
            MoveCommandIssued?.Invoke(destination, wasClamped);
        }

        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            if (targetHealth != null)
            {
                minion.Attack(targetHealth, fromTargetLock: true);
            }
            else
            {
                // allowAutoAggro mirrors the mode: Sweep (Target Lock off) lets minions engage
                // anything they encounter and never interrupts one already fighting; Target
                // Lock (on) never auto-engages and always obeys this latest click.
                minion.SendToPosition(destination, allowAutoAggro: !IsTargetLockActive);
            }
        }
    }

    private bool IsInReach(Vector2 worldPosition)
    {
        return commandCircle == null || commandCircle.IsWithinReach(worldPosition);
    }

    // A locked enemy that leaves Reach (player walked away / enemy fled) is no longer locked (the outline
    // goes). Minions aren't told to drop it: they keep fighting until they're dragged outside the circle and
    // MinionController.UpdateLeash (leashGraceSeconds) pulls them back.
    private void Update()
    {
        if (LockedTarget != null && !IsInReach(LockedTarget.transform.position))
        {
            ClearLockedTarget();
        }
    }

    private void HandleRecall()
    {
        if (IsPlayerControlLocked) return;

        ClearLockedTarget();

        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            minion.Recall();
        }
    }

    private void HandleTargetLockToggle()
    {
        if (IsPlayerControlLocked) return;

        IsTargetLockActive = !IsTargetLockActive;
        if (!IsTargetLockActive)
        {
            ClearLockedTarget();
        }
    }

    // Slice A: every Stone with a valid in-range attack target leaps (charge gating later).
    private void HandleSpecial()
    {
        if (IsPlayerControlLocked) return;

        foreach (StoneSpecial special in FindObjectsByType<StoneSpecial>(FindObjectsSortMode.None))
        {
            special.TrySpecial();
        }
    }

    private void SetLockedTarget(Health target)
    {
        if (LockedTarget == target) return;

        if (LockedTarget != null)
        {
            LockedTarget.Died -= HandleLockedTargetDied;
        }

        LockedTarget = target;

        if (LockedTarget != null)
        {
            LockedTarget.Died += HandleLockedTargetDied;
        }

        LockedTargetChanged?.Invoke();
    }

    private void ClearLockedTarget()
    {
        SetLockedTarget(null);
    }

    private void HandleLockedTargetDied()
    {
        ClearLockedTarget();
    }
}
