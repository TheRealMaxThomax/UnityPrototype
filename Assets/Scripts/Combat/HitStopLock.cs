using UnityEngine;

// Shared freeze flag for local hit-stop. Does not use timeScale — only this actor pauses.
// Orchestrators skip movement while IsFrozen; this script pauses the Animator and zeros velocity.
// Feel scripts (HitStopOnAttack) call Freeze; overlapping hits extend the freeze window.
[RequireComponent(typeof(Rigidbody2D))]
public class HitStopLock : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private float frozenUntil;
    private float cachedAnimatorSpeed = 1f;
    private bool animatorPaused;

    public bool IsFrozen => Time.time < frozenUntil;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            // Stone etc. may keep Animator on a Visual child with the body SpriteRenderer.
            animator = GetComponentInChildren<Animator>(true);
        }
    }

    private void OnDisable()
    {
        frozenUntil = 0f;
        RestoreAnimator();
    }

    // Extends freeze so stacked hits on the same actor don't cancel each other early.
    public void Freeze(float duration)
    {
        if (duration <= 0f) return;
        frozenUntil = Mathf.Max(frozenUntil, Time.time + duration);
    }

    private void FixedUpdate()
    {
        if (!IsFrozen) return;
        rb.linearVelocity = Vector2.zero;
    }

    private void LateUpdate()
    {
        if (IsFrozen)
        {
            PauseAnimator();
            return;
        }

        RestoreAnimator();
    }

    private void PauseAnimator()
    {
        if (animator == null || animatorPaused) return;
        cachedAnimatorSpeed = animator.speed;
        animator.speed = 0f;
        animatorPaused = true;
    }

    private void RestoreAnimator()
    {
        if (animator == null || !animatorPaused) return;
        animator.speed = cachedAnimatorSpeed;
        animatorPaused = false;
    }
}
