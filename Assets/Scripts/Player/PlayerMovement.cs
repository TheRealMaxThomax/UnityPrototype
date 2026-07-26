using UnityEngine;

// Orchestrator: owns the movement tunable and the actual gameplay outcome (velocity).
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private PlayerInputReader playerInput;
    private HitStopLock hitStopLock;
    private DefeatHandler defeatHandler;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputReader>();
        hitStopLock = GetComponent<HitStopLock>();
        defeatHandler = GetComponent<DefeatHandler>();
    }

    private void FixedUpdate()
    {
        if (defeatHandler != null && defeatHandler.IsControlLocked)
        {
            rb.linearVelocity = Vector2.zero;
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
