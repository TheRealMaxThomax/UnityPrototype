using UnityEngine;

// Feel-only: reads StoneSpecial hop height and lifts a Visual sprite child on local Y.
// Feet/Rigidbody + Shadow stay on the ground. Prefer a child with the body SpriteRenderer
// (not the Shadow). Never writes gameplay outcomes.
public class StoneSpecialFeel : MonoBehaviour
{
    [SerializeField] private Transform visual;

    private StoneSpecial stoneSpecial;
    private Vector3 visualRestLocal;
    private bool warnedMissingVisual;

    private void Awake()
    {
        stoneSpecial = GetComponent<StoneSpecial>();

        if (visual == null)
        {
            visual = FindBodyVisual();
        }

        if (visual != null && visual != transform)
        {
            visualRestLocal = visual.localPosition;
        }
        else if (!warnedMissingVisual)
        {
            warnedMissingVisual = true;
            Debug.LogWarning(
                $"StoneSpecialFeel on '{name}' needs a Visual child (body SpriteRenderer, not Shadow) " +
                "for the hop — leap still works, but without a Visual the sprite won't rise. " +
                "Create a child, move the body SpriteRenderer onto it, assign Visual.",
                this);
            visual = null;
        }
    }

    private void OnDisable()
    {
        RestoreVisual();
    }

    private void LateUpdate()
    {
        if (stoneSpecial == null || visual == null) return;

        float hop = stoneSpecial.VisualHopHeight;
        visual.localPosition = visualRestLocal + new Vector3(0f, hop, 0f);
    }

    private void RestoreVisual()
    {
        if (visual != null)
        {
            visual.localPosition = visualRestLocal;
        }
    }

    private Transform FindBodyVisual()
    {
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.transform == transform) continue;
            string n = renderer.gameObject.name;
            if (n == "Shadow" || n == "BlobShadow") continue;
            return renderer.transform;
        }

        return null;
    }
}
