using UnityEngine;

// Feel-only: reads Rigidbody2D velocity and drives Idle/Walk + facing (MoveX/MoveY).
// Never writes gameplay truth — passive single-file exception (no input layer).
// Idle art = first frame of each walk direction (Animator Idle blend tree); no flipX.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class MinionAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private float moveSpeedThreshold = 0.05f;

    private Rigidbody2D rb;
    private Animator animator;
    private float lastMoveX;
    private float lastMoveY = -1f; // default face down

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
            // Cardinal facing: pick the stronger axis so diagonals don't blend weirdly.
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
}
