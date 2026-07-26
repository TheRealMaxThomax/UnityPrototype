using UnityEngine;

// Feel-only: swaps between a wide (X) and tall (Y) shadow sprite from Animator facing.
// Tunable verticalFacingOffset nudges the shadow up/down only while facing up or down.
// Never writes gameplay truth. Always targets a child named Shadow/BlobShadow — never the body Visual.
public class DirectionalShadow : MonoBehaviour
{
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private Animator sourceAnimator;
    [SerializeField] private Sprite shadowX;
    [SerializeField] private Sprite shadowY;
    [Tooltip("Extra local Y applied only while facing up/down (pixels÷16). Positive = higher.")]
    [SerializeField] private float verticalFacingOffset = 0.3125f;

    private Vector3 restLocalPosition;
    private bool warnedMissing;

    private void Awake()
    {
        if (sourceAnimator == null)
        {
            sourceAnimator = GetComponent<Animator>();
        }

        if (sourceAnimator == null)
        {
            // Rat etc. may keep Animator on a Visual child with the body SpriteRenderer.
            sourceAnimator = GetComponentInChildren<Animator>(true);
        }

        ResolveShadowRenderer();

        if (shadowRenderer != null)
        {
            restLocalPosition = shadowRenderer.transform.localPosition;
        }

        if ((shadowRenderer == null || sourceAnimator == null || shadowX == null || shadowY == null)
            && !warnedMissing)
        {
            warnedMissing = true;
            Debug.LogWarning(
                $"DirectionalShadow on '{name}' needs a Shadow/BlobShadow child SpriteRenderer, " +
                "Source Animator (on this object or Visual child), Shadow X, and Shadow Y.",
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

    private void ResolveShadowRenderer()
    {
        // After moving the body SpriteRenderer onto Visual, an old Inspector reference can still
        // point at the body — reject anything that isn't on Shadow/BlobShadow.
        if (shadowRenderer != null && !IsShadowObject(shadowRenderer.gameObject))
        {
            Debug.LogWarning(
                $"DirectionalShadow on '{name}' had Shadow Renderer pointing at '{shadowRenderer.gameObject.name}' " +
                "(body Visual) — rebinding to the Shadow child so the rat art isn't overwritten.",
                this);
            shadowRenderer = null;
        }

        if (shadowRenderer != null) return;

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

    private static bool IsShadowObject(GameObject go)
    {
        return go != null && (go.name == "Shadow" || go.name == "BlobShadow");
    }
}
