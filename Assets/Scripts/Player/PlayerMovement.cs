using UnityEngine;

// Orchestrator: owns the movement tunable and the actual gameplay outcome (velocity).
// Yields the Rigidbody while PlayerDodge is active (dodge drives velocity itself).
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private PlayerInputReader playerInput;
    private HitStopLock hitStopLock;
    private DefeatHandler defeatHandler;
    private PlayerDodge playerDodge;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputReader>();
        hitStopLock = GetComponent<HitStopLock>();
        defeatHandler = GetComponent<DefeatHandler>();
        playerDodge = GetComponent<PlayerDodge>();
    }

    private void FixedUpdate()
    {
        if (defeatHandler != null && defeatHandler.IsControlLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (playerDodge != null && playerDodge.IsDodging)
        {
            return;
        }

        if (hitStopLock != null && hitStopLock.IsFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = playerInput.MoveInput * moveSpeed;
    }
}
