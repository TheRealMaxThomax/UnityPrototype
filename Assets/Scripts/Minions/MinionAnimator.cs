using UnityEngine;

// Feel-only: reads Rigidbody2D velocity and drives Idle/Walk + facing (MoveX/MoveY).
// While MinionController is Attacking, faces the attack target even when standing still.
// Never writes gameplay truth — passive single-file exception (no input layer).
// Idle art = first frame of each walk direction (Animator Idle blend tree); no flipX.
// Animator may live on a Visual child (with SpriteRenderer) while this script stays on the root.
[RequireComponent(typeof(Rigidbody2D))]
public class MinionAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private float moveSpeedThreshold = 0.05f;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private MinionController minionController;
    private float lastMoveX;
    private float lastMoveY = -1f; // default face down

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        minionController = GetComponent<MinionController>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }

        if (animator == null)
        {
            Debug.LogWarning(
                $"MinionAnimator on '{name}' found no Animator — put Animator on this object or on the " +
                "Visual child (with the body SpriteRenderer), or assign the Animator slot.",
                this);
        }
    }

    private void Update()
    {
        if (animator == null) return;

        Vector2 velocity = rb.linearVelocity;
        bool isMoving = velocity.sqrMagnitude > moveSpeedThreshold * moveSpeedThreshold;

        animator.SetBool(IsMovingHash, isMoving);

        if (minionController != null
            && minionController.TryGetCombatFaceDirection(out Vector2 combatDirection))
        {
            ApplyCardinalFacing(combatDirection);
        }
        else if (isMoving)
        {
            ApplyCardinalFacing(velocity);
        }

        animator.SetFloat(MoveXHash, lastMoveX);
        animator.SetFloat(MoveYHash, lastMoveY);
    }

    private void ApplyCardinalFacing(Vector2 direction)
    {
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
