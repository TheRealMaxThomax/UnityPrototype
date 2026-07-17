using UnityEngine;

// Orchestrator: owns minion state + movement tunables and the gameplay outcome (velocity).
// Single file for now — no input layer (commands come from a separate manager, later)
// and no feel/polish plumbing (no animations/SFX exist yet to trigger).
[RequireComponent(typeof(Rigidbody2D))]
public class MinionController : MonoBehaviour
{
    public enum MinionState
    {
        Idle,
        Following,
        MovingToCommand,
        Attacking,
        Returning
    }

    [SerializeField] private Transform followTarget;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float followStopDistance = 1f;

    public MinionState CurrentState { get; private set; } = MinionState.Following;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        switch (CurrentState)
        {
            case MinionState.Following:
                FollowTarget();
                break;

            // Idle, MovingToCommand, Attacking, Returning: not implemented yet —
            // added when the command system and combat are built.
            default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    private void FollowTarget()
    {
        if (followTarget == null)
        {
            Debug.LogWarning($"MinionController on '{name}' has no Follow Target assigned — drag the Player " +
                "into the Follow Target slot in the Inspector.", this);
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)followTarget.position - rb.position;
        if (toTarget.magnitude > followStopDistance)
        {
            rb.linearVelocity = toTarget.normalized * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
