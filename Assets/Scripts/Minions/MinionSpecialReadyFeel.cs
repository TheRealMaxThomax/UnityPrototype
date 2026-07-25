using UnityEngine;

// Feel-only: toggles the ready outline on the body SpriteRenderer when MinionSpecialCharge is full.
// Never writes charge. Uses MaterialPropertyBlock so per-minion colour/on-off don't share state.
[RequireComponent(typeof(MinionSpecialCharge))]
public class MinionSpecialReadyFeel : MonoBehaviour
{
    private static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");
    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private Color outlineColor = new Color(1f, 0.55f, 0.15f, 1f);
    [SerializeField] private float outlineWidthPixels = 1f;

    private MinionSpecialCharge charge;
    private MaterialPropertyBlock propertyBlock;
    private bool warnedMissing;

    private void Awake()
    {
        charge = GetComponent<MinionSpecialCharge>();
        propertyBlock = new MaterialPropertyBlock();
        ResolveTargetRenderer();

        if (targetRenderer == null)
        {
            WarnOnce(
                $"MinionSpecialReadyFeel on '{name}' has no body SpriteRenderer — assign Target Renderer " +
                "(Visual child) or ensure a non-Shadow SpriteRenderer exists.");
            return;
        }

        if (outlineMaterial == null)
        {
            WarnOnce(
                $"MinionSpecialReadyFeel on '{name}' has no Outline Material — create a material using " +
                "shader Custom/MinionReadyOutline and assign it here (and on Visual's Sprite Renderer).");
            return;
        }

        // Shared material asset; per-instance on/off + colour via property block.
        targetRenderer.sharedMaterial = outlineMaterial;
        ApplyOutline(charge != null && charge.IsReady);
    }

    private void OnEnable()
    {
        if (charge != null)
        {
            charge.ReadyChanged += HandleReadyChanged;
        }

        ApplyOutline(charge != null && charge.IsReady);
    }

    private void OnDisable()
    {
        if (charge != null)
        {
            charge.ReadyChanged -= HandleReadyChanged;
        }

        ApplyOutline(false);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || targetRenderer == null || propertyBlock == null) return;
        ApplyOutline(charge != null && charge.IsReady);
    }

    private void HandleReadyChanged()
    {
        ApplyOutline(charge != null && charge.IsReady);
    }

    private void ApplyOutline(bool enabled)
    {
        if (targetRenderer == null) return;

        targetRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(OutlineEnabledId, enabled ? 1f : 0f);
        propertyBlock.SetColor(OutlineColorId, outlineColor);
        propertyBlock.SetFloat(OutlineWidthId, Mathf.Max(0f, outlineWidthPixels));
        targetRenderer.SetPropertyBlock(propertyBlock);
    }

    private void ResolveTargetRenderer()
    {
        if (targetRenderer != null && IsShadowObject(targetRenderer.gameObject))
        {
            Debug.LogWarning(
                $"MinionSpecialReadyFeel on '{name}' had Target Renderer pointing at shadow — " +
                "rebinding to body Visual.",
                this);
            targetRenderer = null;
        }

        if (targetRenderer != null) return;

        targetRenderer = GetComponent<SpriteRenderer>();
        if (targetRenderer != null && IsShadowObject(targetRenderer.gameObject))
        {
            targetRenderer = null;
        }

        if (targetRenderer != null) return;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.transform == transform) continue;
            if (IsShadowObject(renderer.gameObject)) continue;
            targetRenderer = renderer;
            return;
        }
    }

    private void WarnOnce(string message)
    {
        if (warnedMissing) return;
        warnedMissing = true;
        Debug.LogWarning(message, this);
    }

    private static bool IsShadowObject(GameObject go)
    {
        return go != null && (go.name == "Shadow" || go.name == "BlobShadow");
    }
}
