using System;
using UnityEngine;

// Orchestrator: the reclaimable death-site pickup (the "bloodstain"). The Essence amount lives in
// EssenceState — this object is just the place in the world where the player walks back to and presses E.
// Player within Interact Radius + E = Essence returns to Held (up to the carry cap). When the bloodstain is
// used up (or replaced by a newer death) this object removes itself.
// No collider needed. Prefab = this script + a SpriteRenderer (placeholder sprite is fine for now).
// EssenceBloodstainSpawner (on the Player) creates it when the scene that holds the bloodstain loads.
// The white outline + "E" prompt are the shared feel scripts InteractableOutlineFeel / InteractPrompt (they read CanInteract).
public class EssenceBloodstain : MonoBehaviour, IInteractable
{
    [Tooltip("How close (world units) the Player's feet must be to this object to press E.")]
    [SerializeField] private float interactRadius = 1.5f;

    // Raised once per successful reclaim with the amount actually moved back into Held (after the carry cap).
    // Feel scripts (pickup SFX) and the future HUD "+N" toast listen to this.
    public event Action<int> Reclaimed;

    private PlayerInputReader playerInput;
    private DefeatHandler defeatHandler;
    private EssenceBloodstainPickupSfx pickupSfx;
    private int bloodstainId;

    // True when pressing E right now would reclaim the Essence. A future prompt can read this.
    public bool CanInteract =>
        playerInput != null
        && EssenceState.HasBloodstain
        && EssenceState.BloodstainId == bloodstainId
        && !(defeatHandler != null && defeatHandler.IsControlLocked)
        && Vector2.Distance(playerInput.transform.position, transform.position) <= interactRadius;

    private void Awake()
    {
        bloodstainId = EssenceState.BloodstainId;
        pickupSfx = GetComponent<EssenceBloodstainPickupSfx>();
        playerInput = FindFirstObjectByType<PlayerInputReader>();
        if (playerInput == null)
        {
            Debug.LogWarning($"EssenceBloodstain on '{name}' found no Player (PlayerInputReader) in the scene.", this);
            return;
        }

        defeatHandler = playerInput.GetComponent<DefeatHandler>();
    }

    private void OnEnable()
    {
        EssenceState.BloodstainChanged += HandleBloodstainChanged;
        if (playerInput != null)
        {
            playerInput.InteractRequested += HandleInteractRequested;
        }
    }

    private void OnDisable()
    {
        EssenceState.BloodstainChanged -= HandleBloodstainChanged;
        if (playerInput != null)
        {
            playerInput.InteractRequested -= HandleInteractRequested;
        }
    }

    private void HandleInteractRequested()
    {
        if (!CanInteract) return;

        // Pickup sound first, straight to the feel script — doesn't depend on the Reclaimed event or on
        // this object surviving the reclaim below.
        if (pickupSfx != null)
        {
            pickupSfx.Play();
        }

        int gained = EssenceState.TryReclaimBloodstain();
        if (gained <= 0)
        {
            Debug.Log("EssenceBloodstain: carry cap is full — spend or bank Essence first, then come back.", this);
            return;
        }

        Reclaimed?.Invoke(gained);

        Debug.Log(
            $"EssenceBloodstain: reclaimed {gained}. Held {EssenceState.Held}/{EssenceState.CarryCap}, " +
            $"left in bloodstain {EssenceState.BloodstainAmount}.",
            this);
    }

    // Used up, or replaced by a newer death (different id) -> this world object is no longer needed.
    // A partial reclaim (carry cap was full) keeps the same id, so the object stays for the rest.
    private void HandleBloodstainChanged()
    {
        if (!EssenceState.HasBloodstain || EssenceState.BloodstainId != bloodstainId)
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
