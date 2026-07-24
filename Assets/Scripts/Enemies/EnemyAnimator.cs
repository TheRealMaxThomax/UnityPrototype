using UnityEngine;

// Feel-only: reads Rigidbody2D velocity and drives Idle/Walk + facing (MoveX/MoveY).
// While EnemyCombat is Chase/Attacking, faces the combat target even when standing still.
// Never writes gameplay truth — passive single-file exception (no input layer).
// Same parameter contract as MinionAnimator / PlayerAnimator (IsMoving / MoveX / MoveY). No flipX.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private float moveSpeedThreshold = 0.05f;

    private Rigidbody2D rb;
    private Animator animator;
    private EnemyCombat enemyCombat;
    private float lastMoveX;
    private float lastMoveY = -1f; // default face down

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyCombat = GetComponent<EnemyCombat>();
    }

    private void Update()
    {
        Vector2 velocity = rb.linearVelocity;
        bool isMoving = velocity.sqrMagnitude > moveSpeedThreshold * moveSpeedThreshold;

        animator.SetBool(IsMovingHash, isMoving);

        if (enemyCombat != null
            && enemyCombat.TryGetCombatFaceDirection(out Vector2 combatDirection))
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
