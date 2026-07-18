using UnityEngine;

// Feel-only: reads Rigidbody2D velocity and drives Idle/Walk animation.
// Never writes gameplay truth — passive single-file exception (no input layer).
// Directional sprites (up/down/left/right) will come from art + Animator later, not flipX here.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class MinionAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    [SerializeField] private float moveSpeedThreshold = 0.05f;

    private Rigidbody2D rb;
    private Animator animator;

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
    }
}
