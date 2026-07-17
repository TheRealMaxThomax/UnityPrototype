using UnityEngine;

// Orchestrator: owns minion state + movement tunables and the gameplay outcome (velocity).
// Single file for now — no input layer (commands come from MinionCommandManager)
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
    [SerializeField] private float commandStopDistance = 0.2f;

    public MinionState CurrentState { get; private set; } = MinionState.Following;

    private Rigidbody2D rb;
    private Vector2 commandTarget;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Called by MinionCommandManager on a left-click send command.
    public void SendToPosition(Vector2 worldPosition)
    {
        commandTarget = worldPosition;
        CurrentState = MinionState.MovingToCommand;
    }

    // Called by MinionCommandManager on a right-click recall.
    public void Recall()
    {
        CurrentState = MinionState.Returning;
    }

    private void FixedUpdate()
    {
        switch (CurrentState)
        {
            case MinionState.Following:
                MoveToward(FollowTargetPosition(), followStopDistance);
                break;

            case MinionState.Returning:
                if (MoveToward(FollowTargetPosition(), followStopDistance))
                {
                    CurrentState = MinionState.Following;
                }
                break;

            case MinionState.MovingToCommand:
                if (MoveToward(commandTarget, commandStopDistance))
                {
                    CurrentState = MinionState.Idle;
                }
                break;

            // Idle: holds position. Attacking: not implemented yet — no enemies to attack.
            default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    private Vector2 FollowTargetPosition()
    {
        if (followTarget == null)
        {
            Debug.LogWarning($"MinionController on '{name}' has no Follow Target assigned — drag the Player " +
                "into the Follow Target slot in the Inspector.", this);
            return rb.position;
        }

        return followTarget.position;
    }

    // Moves toward targetPosition; returns true once within stopDistance (arrived).
    private bool MoveToward(Vector2 targetPosition, float stopDistance)
    {
        Vector2 toTarget = targetPosition - rb.position;
        if (toTarget.magnitude > stopDistance)
        {
            rb.linearVelocity = toTarget.normalized * moveSpeed;
            return false;
        }

        rb.linearVelocity = Vector2.zero;
        return true;
    }
}
