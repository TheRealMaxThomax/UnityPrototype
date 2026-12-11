using UnityEngine;

// Feel-only: reads Rigidbody2D velocity and drives Idle/Walk + facing (MoveX/MoveY).
// Never writes gameplay truth — passive single-file exception (no input layer).
// Same parameter contract as MinionAnimator (IsMoving / MoveX / MoveY). No flipX.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private float moveSpeedThreshold = 0.05f;

    private Rigidbody2D rb;
    private Animator animator;
    private float lastMoveX;
    private float lastMoveY = -1f; // default face down

    // Current facing as a cardinal direction (up/down/left/right). Read by ScenePortal's "must face the door" check.
    public Vector2 Facing => new Vector2(lastMoveX, lastMoveY);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Vector2 velocity = rb.linearVelocity;
        bool isMoving = velocity.sqrMagnitude > moveSpeedThreshold * moveSpeedThreshold;

        animator.SetBool(IsMovingHash, isMoving);

        if (isMoving)
        {
            if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
            {
                lastMoveX = velocity.x > 0f ? 1f : -1f;
                lastMoveY = 0f;
            }
            else
            {
                lastMoveX = 0f;
                lastMoveY = velocity.y > 0f ? 1f : -1f;
            }
        }

        animator.SetFloat(MoveXHash, lastMoveX);
        animator.SetFloat(MoveYHash, lastMoveY);
    }

    // Called by SceneSpawnPoint on arrival. Holds until the player actually moves
    // (Update only overwrites facing while moving).
    public void SetFacing(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            lastMoveX = direction.x > 0f ? 1f : -1f;
            lastMoveY = 0f;
        }
        else
        {
            lastMoveX = 0f;
            lastMoveY = direction.y > 0f ? 1f : -1f;
        }
    }
}
