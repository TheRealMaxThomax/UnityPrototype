using UnityEngine;
using UnityEngine.Serialization;

// Feel-only: a white outline that slowly breathes (opacity rises and falls) around an interactable's sprite,
// but only while the interactable's CanInteract is true (IInteractable: ScenePortal, EssenceBloodstain, ...).
// Reads it; never writes gameplay truth. Reuses the MinionReadyOutline material + SpriteOutlineUtil like
// TargetLockOutlineFeel, so the outline hugs the sprite's own silhouette (a cut-out gate gets a cut-out outline).
// Mount on the interactable's sprite object (e.g. Castle_Door, the phial's Visual). The sprite needs 1px of
// transparent padding around the art, or the outline has no room to draw at the sprite's edges.
[RequireComponent(typeof(SpriteRenderer))]
public class InteractableOutlineFeel : MonoBehaviour
{
    [Tooltip("The interactable this outline follows: drag the object that has its script (ScenePortal, EssenceBloodstain, ...).")]
    [FormerlySerializedAs("portal")]
    [SerializeField] private Component interactable;
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private Color outlineColor = Color.white;
    [SerializeField] private float outlineWidthPixels = 1f;
    [Tooltip("Seconds for one full fade-up-and-down breath.")]
    [SerializeField] private float pulsePeriod = 2f;
    [Tooltip("Outline opacity at the dimmest point of the breath.")]
    [SerializeField] [Range(0f, 1f)] private float minAlpha = 0.2f;
    [Tooltip("Outline opacity at the brightest point of the breath.")]
    [SerializeField] [Range(0f, 1f)] private float maxAlpha = 0.8f;
    [Tooltip("Seconds to fade the whole outline in/out when you get in range / leave. 0 = instant.")]
    [SerializeField] private float fadeDuration = 0.25f;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private IInteractable target;
    private Material originalMaterial;
    private float intensity;
    private float phaseSeconds;
    private bool outlineActive;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();

        if (outlineMaterial == null)
        {
            Debug.LogWarning($"InteractableOutlineFeel on '{name}' has no Outline Material — assign " +
                "Assets/Art/Materials/MinionReadyOutline so it can show an outline.", this);
        }

        target = InteractableLookup.Find(interactable);
        if (target == null)
        {
            Debug.LogWarning($"InteractableOutlineFeel on '{name}' has no Interactable (or the object has no " +
                "interactable script like ScenePortal / EssenceBloodstain) — drag the object that has it into " +
                "the Interactable slot. The outline will never show until then.", this);
        }
    }

    private void OnDisable()
    {
        ClearOutline();
        intensity = 0f;
        phaseSeconds = 0f;
    }

    private void LateUpdate()
    {
        if (target == null || outlineMaterial == null) return;

        float goal = target.CanInteract ? 1f : 0f;
        intensity = fadeDuration > 0f
            ? Mathf.MoveTowards(intensity, goal, Time.unscaledDeltaTime / fadeDuration)
            : goal;

        if (intensity <= 0f)
        {
            ClearOutline();
            phaseSeconds = 0f;
            return;
        }

        if (!outlineActive)
        {
            // Swap to the outline material only while it's needed; ClearOutline puts the original back.
            originalMaterial = spriteRenderer.sharedMaterial;
            spriteRenderer.sharedMaterial = outlineMaterial;
            outlineActive = true;
        }

        phaseSeconds += Time.deltaTime;
        float period = Mathf.Max(0.01f, pulsePeriod);
        // Cosine starts at the dim point, so each appearance fades up from dim -> bright -> dim.
        float breath01 = (1f - Mathf.Cos(phaseSeconds / period * Mathf.PI * 2f)) * 0.5f;

        Color color = outlineColor;
        color.a = outlineColor.a * intensity * Mathf.Lerp(minAlpha, maxAlpha, breath01);
        SpriteOutlineUtil.WriteOutline(spriteRenderer, propertyBlock, true, color, outlineWidthPixels);
    }

    private void ClearOutline()
    {
        if (!outlineActive || spriteRenderer == null) return;

        SpriteOutlineUtil.WriteOutline(spriteRenderer, propertyBlock, false, outlineColor, outlineWidthPixels);
        spriteRenderer.sharedMaterial = originalMaterial;
        originalMaterial = null;
        outlineActive = false;
    }
}
