using UnityEngine;

// Feel-only: toggles the ready outline on the body SpriteRenderer when MinionSpecialCharge is full,
// plus optional ready SFX when charge flips to full (not on consume).
// Never writes charge. Uses MaterialPropertyBlock so per-minion colour/on-off don't share state.
// Refreshes sprite UV rect while ready so walk-frame changes keep sheet-bleed clamp correct.
[RequireComponent(typeof(MinionSpecialCharge))]
public class MinionSpecialReadyFeel : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Material outlineMaterial;
    // Matches Stone prefab (~#FF9B4F).
    [SerializeField] private Color outlineColor = new Color(1f, 0.60784316f, 0.30980393f, 1f);
    [SerializeField] private float outlineWidthPixels = 1f;
    [Header("SFX")]
    [SerializeField] private AudioClip readySfx;
    [SerializeField] [Range(0f, 1f)] private float readySfxVolume = 0.7f;

    private MinionSpecialCharge charge;
    private MaterialPropertyBlock propertyBlock;
    private Sprite lastSprite;
    private bool outlineOn;
    private bool warnedMissing;
    private bool warnedMissingReadySfx;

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

        if (readySfx == null)
        {
            warnedMissingReadySfx = true;
            Debug.LogWarning(
                $"MinionSpecialReadyFeel on '{name}' has no Ready Sfx — assign minion_special_charge " +
                "(Assets/Audio/SFX/Minion/) so full charge plays a blip.",
                this);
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

    private void LateUpdate()
    {
        if (!outlineOn || targetRenderer == null) return;

        Sprite sprite = targetRenderer.sprite;
        if (sprite == lastSprite) return;

        lastSprite = sprite;
        SpriteOutlineUtil.WriteOutline(
            targetRenderer, propertyBlock, true, outlineColor, outlineWidthPixels);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || targetRenderer == null || propertyBlock == null) return;
        ApplyOutline(charge != null && charge.IsReady);
    }

    private void HandleReadyChanged()
    {
        bool ready = charge != null && charge.IsReady;
        ApplyOutline(ready);
        if (ready)
        {
            PlayReadySfx();
        }
    }

    private void PlayReadySfx()
    {
        if (readySfx == null)
        {
            if (!warnedMissingReadySfx)
            {
                warnedMissingReadySfx = true;
                Debug.LogWarning(
                    $"MinionSpecialReadyFeel on '{name}' has no Ready Sfx — assign minion_special_charge " +
                    "(Assets/Audio/SFX/Minion/) so full charge plays a blip.",
                    this);
            }

            return;
        }

        AudioSource.PlayClipAtPoint(readySfx, transform.position, readySfxVolume);
    }

    private void ApplyOutline(bool enabled)
    {
        if (targetRenderer == null) return;

        outlineOn = enabled;
        lastSprite = targetRenderer.sprite;
        SpriteOutlineUtil.WriteOutline(
            targetRenderer, propertyBlock, enabled, outlineColor, outlineWidthPixels);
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
