using UnityEngine;

// Feel-only: swaps between a wide (X) and tall (Y) shadow sprite from Animator facing.
// Tunable verticalFacingOffset nudges the shadow up/down only while facing up or down.
// Never writes gameplay truth.
public class DirectionalShadow : MonoBehaviour
{
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private Animator sourceAnimator;
    [SerializeField] private Sprite shadowX;
    [SerializeField] private Sprite shadowY;
    [Tooltip("Extra local Y applied only while facing up/down (pixels÷16). Positive = higher.")]
    [SerializeField] private float verticalFacingOffset;

    private Vector3 restLocalPosition;
    private bool warnedMissing;

    private void Awake()
    {
        if (sourceAnimator == null)
        {
            sourceAnimator = GetComponent<Animator>();
        }

        if (shadowRenderer == null)
        {
            Transform shadowChild = transform.Find("Shadow");
            if (shadowChild == null)
            {
                shadowChild = transform.Find("BlobShadow");
            }

            if (shadowChild != null)
            {
                shadowRenderer = shadowChild.GetComponent<SpriteRenderer>();
            }
        }

        if (shadowRenderer != null)
        {
            restLocalPosition = shadowRenderer.transform.localPosition;
        }

        if ((shadowRenderer == null || sourceAnimator == null || shadowX == null || shadowY == null)
            && !warnedMissing)
        {
            warnedMissing = true;
            Debug.LogWarning(
                $"DirectionalShadow on '{name}' needs Shadow Renderer, Source Animator, " +
                "Shadow X, and Shadow Y assigned (or a child named Shadow/BlobShadow with a SpriteRenderer).",
                this);
        }
    }

    private void LateUpdate()
    {
        if (shadowRenderer == null || sourceAnimator == null || shadowX == null || shadowY == null)
        {
            return;
        }

        float moveX = sourceAnimator.GetFloat(MoveXHash);
        float moveY = sourceAnimator.GetFloat(MoveYHash);
        bool vertical = Mathf.Abs(moveY) >= Mathf.Abs(moveX);

        shadowRenderer.sprite = vertical ? shadowY : shadowX;

        Vector3 localPosition = restLocalPosition;
        if (vertical)
        {
            localPosition.y += verticalFacingOffset;
        }

        shadowRenderer.transform.localPosition = localPosition;
    }
}
