using UnityEngine;

// Orchestrator: owns the movement tunable and the actual gameplay outcome (velocity).
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private PlayerInputReader playerInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputReader>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = playerInput.MoveInput * moveSpeed;
    }
}
