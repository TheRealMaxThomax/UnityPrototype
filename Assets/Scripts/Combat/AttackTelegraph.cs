using UnityEngine;

// Feel-only: generic pre-attack warning visual (loud telegraph colour). Driven by
// EnemyCombat (or future boss brains) via Show/Hide — never deals damage.
public class AttackTelegraph : MonoBehaviour
{
    [SerializeField] private SpriteRenderer telegraphRenderer;
    [SerializeField] private Color telegraphColor = new Color(0.902f, 0.765f, 0.090f, 0.55f); // #e6c317
    [SerializeField] private int sortingOrderOffset = 5;

    // Assumes the sprite is authored ~1 world-unit across (diameter). Scale = diameter.
    private Transform telegraphTransform;
    private bool warnedMissingRenderer;

    private void Awake()
    {
        // Must be assigned — do not auto-grab the body SpriteRenderer.
        if (telegraphRenderer == null)
        {
            Debug.LogWarning(
                $"AttackTelegraph on '{name}' has no Telegraph Renderer assigned — add a child " +
                "with a circle/mark SpriteRenderer and drag it into Telegraph Renderer.",
                this);
            return;
        }

        telegraphTransform = telegraphRenderer.transform;
        telegraphRenderer.color = telegraphColor;
        telegraphRenderer.enabled = false;
    }

    // worldPosition = usually the attacker's feet; radius = attack reach (world units).
    public void Show(Vector2 worldPosition, float radius)
    {
        if (telegraphRenderer == null)
        {
            if (!warnedMissingRenderer)
            {
                warnedMissingRenderer = true;
                Debug.LogWarning(
                    $"AttackTelegraph on '{name}' cannot Show — Telegraph Renderer is missing.",
                    this);
            }

            return;
        }

        float diameter = Mathf.Max(0.05f, radius * 2f);
        telegraphTransform.position = new Vector3(worldPosition.x, worldPosition.y, 0f);
        telegraphTransform.localScale = new Vector3(diameter, diameter, 1f);
        telegraphRenderer.color = telegraphColor;
        telegraphRenderer.sortingOrder = ResolveSortingOrder();
        telegraphRenderer.enabled = true;
    }

    public void Hide()
    {
        if (telegraphRenderer != null)
        {
            telegraphRenderer.enabled = false;
        }
    }

    private void OnDisable()
    {
        Hide();
    }

    private int ResolveSortingOrder()
    {
        SpriteRenderer body = GetComponent<SpriteRenderer>();
        if (body != null)
        {
            return body.sortingOrder + sortingOrderOffset;
        }

        return sortingOrderOffset;
    }
}
