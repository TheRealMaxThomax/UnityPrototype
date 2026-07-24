using UnityEngine;

// Feel-only: lifts a Visual sprite child on local Y from sibling SpriteHopState.
// Feet/Rigidbody + Shadow stay on the ground. Never writes gameplay outcomes.
[RequireComponent(typeof(SpriteHopState))]
public class SpriteHopFeel : MonoBehaviour
{
    [SerializeField] private Transform visual;

    private SpriteHopState hopState;
    private Vector3 visualRestLocal;
    private bool warnedMissingVisual;

    private void Awake()
    {
        hopState = GetComponent<SpriteHopState>();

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
                $"SpriteHopFeel on '{name}' needs a Visual child (body SpriteRenderer, not Shadow) " +
                "for hop — create Visual, move body SpriteRenderer (+ Animator) onto it, assign Visual.",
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
        if (hopState == null || visual == null) return;
        visual.localPosition = visualRestLocal + new Vector3(0f, hopState.Height, 0f);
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
