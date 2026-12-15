using UnityEngine;

// Orchestrator: a doorway between scenes. The gameplay outcome is "load the target scene".
// Interact mode (castle gates): the Player must be near the door, FACING it, and press E.
// WalkIn mode (hub exit): walking onto the zone is enough — no key.
// Needs a Collider2D that marks the door area (tick Is Trigger so it never blocks walking).
// The Player appears at the SceneSpawnPoint with the matching id in the target scene.
// The "Press E" prompt is a separate feel script (added later) — nothing visual lives here.
[RequireComponent(typeof(Collider2D))]
public class ScenePortal : MonoBehaviour, IInteractable
{
    private enum PortalMode { Interact, WalkIn }

    [SerializeField] private string targetSceneName;
    [SerializeField] private string targetSpawnPointId;
    [SerializeField] private PortalMode mode = PortalMode.Interact;
    [Tooltip("Interact mode: how close (world units, measured to the edge of this collider) the Player must be.")]
    [SerializeField] private float interactRadius = 1.5f;
    [Tooltip("Interact mode: the door must be within this many degrees of where the Player is facing. " +
             "Player facing is up/down/left/right, so 60 still allows a door that is diagonally ahead.")]
    [SerializeField] [Range(10f, 180f)] private float facingHalfAngle = 60f;

    private Collider2D portalCollider;
    private PlayerInputReader playerInput;
    private PlayerAnimator playerAnimator;
    private DefeatHandler defeatHandler;
    private SceneFade sceneFade;
    private bool triggered;

    // Raised once, the moment the door is used (before the fade starts). Feel scripts (e.g. ScenePortalSfxFeel) listen.
    public event System.Action Triggered;

    private void Awake()
    {
        portalCollider = GetComponent<Collider2D>();
        if (!portalCollider.isTrigger)
        {
            Debug.LogWarning($"ScenePortal on '{name}' has a Collider2D that is not a Trigger — tick Is Trigger " +
                "so it doesn't block the Player.", this);
        }

        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning($"ScenePortal on '{name}' has no Target Scene Name — type the exact scene name " +
                "(e.g. CastleHub or StoneArea1).", this);
        }

        if (string.IsNullOrEmpty(targetSpawnPointId))
        {
            Debug.LogWarning($"ScenePortal on '{name}' has no Target Spawn Point Id — type the Spawn Point Id of the " +
                "SceneSpawnPoint in the target scene. Without it the Player arrives wherever they were placed.", this);
        }

        sceneFade = FindFirstObjectByType<SceneFade>();
        if (sceneFade == null)
        {
            Debug.LogWarning($"ScenePortal on '{name}' found no SceneFade in the scene — add it to the HUD object " +
                "that holds the black fade Image. Until then this door cuts instantly (visible load hitch).", this);
        }

        playerInput = FindFirstObjectByType<PlayerInputReader>();
        if (playerInput == null)
        {
            Debug.LogWarning($"ScenePortal on '{name}' found no Player (PlayerInputReader) in the scene.", this);
            return;
        }

        defeatHandler = playerInput.GetComponent<DefeatHandler>();
        playerAnimator = playerInput.GetComponent<PlayerAnimator>();
        if (mode == PortalMode.Interact && playerAnimator == null)
        {
            Debug.LogWarning($"ScenePortal on '{name}': the Player has no PlayerAnimator, so the 'must face the door' " +
                "check is skipped.", this);
        }
    }

    private void OnEnable()
    {
        if (mode == PortalMode.Interact && playerInput != null)
        {
            playerInput.InteractRequested += HandleInteractRequested;
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            playerInput.InteractRequested -= HandleInteractRequested;
        }
    }

    private void Update()
    {
        if (mode != PortalMode.WalkIn || triggered || playerInput == null || IsPlayerControlLocked)
        {
            return;
        }

        // The Player's position is at their feet, so "walking into the exit" = feet inside the zone.
        if (portalCollider.OverlapPoint(playerInput.transform.position))
        {
            Trigger();
        }
    }

    private bool IsPlayerControlLocked => defeatHandler != null && defeatHandler.IsControlLocked;

    // True when pressing E right now would use this door (Interact mode, in range, facing it, not already
    // transitioning). InteractPrompt reads this so the "Press E" hint and the real check can never disagree.
    public bool CanInteract =>
        mode == PortalMode.Interact && !triggered && playerInput != null
        && !IsPlayerControlLocked && IsPlayerInInteractRange();

    private void HandleInteractRequested()
    {
        if (!CanInteract) return;

        Trigger();
    }

    private bool IsPlayerInInteractRange()
    {
        Vector2 playerPosition = playerInput.transform.position;
        Vector2 nearestDoorPoint = portalCollider.ClosestPoint(playerPosition);
        Vector2 toDoor = nearestDoorPoint - playerPosition;
        float distance = toDoor.magnitude;

        if (distance > interactRadius) return false;

        // Standing inside the zone: close enough, and there is no "direction" to the door to check.
        if (distance < 0.01f || playerAnimator == null) return true;

        float angleToDoor = Vector2.Angle(playerAnimator.Facing, toDoor);
        return angleToDoor <= facingHalfAngle;
    }

    private void Trigger()
    {
        // Set even if the load fails (bad scene name) so a WalkIn zone doesn't spam the Console every frame.
        triggered = true;
        Triggered?.Invoke();

        if (sceneFade != null)
        {
            sceneFade.TransitionTo(targetSceneName, targetSpawnPointId);
        }
        else
        {
            SceneTransition.Load(targetSceneName, targetSpawnPointId);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (mode != PortalMode.Interact) return;

        Collider2D zone = GetComponent<Collider2D>();
        if (zone == null) return;

        Gizmos.color = Color.cyan;
        Bounds bounds = zone.bounds;
        Gizmos.DrawWireCube(bounds.center, bounds.size + new Vector3(interactRadius * 2f, interactRadius * 2f, 0f));
    }
}
