using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

// Feel-only: the essence light, glass sphere and halo flicker every time the essence
// animation changes frame, so the glow feels like one thing with the animation. The essence
// itself is never tinted (always pure white). Reads the sprite the Animator is showing;
// never writes gameplay truth. Put on the Essence object (same one as the SpriteRenderer
// + Animator).
[RequireComponent(typeof(SpriteRenderer))]
public class EssenceFlickerFeel : MonoBehaviour
{
    [Header("Light")]
    [SerializeField] private Light2D essenceLight;
    [Tooltip("How far the light intensity swings around its normal value on each frame change. 0.2 = up to ±20%.")]
    [SerializeField] private float lightFlickerAmount = 0.2f;

    [Header("Glass")]
    [Tooltip("The GlassSphere's SpriteRenderer. It dims when the light dips. The essence is never dimmed.")]
    [SerializeField] private SpriteRenderer glassRenderer;
    [Tooltip("How much the glass sphere dims when the light dips. 0.15 = up to 15% darker. The glass never goes brighter than its normal colour.")]
    [FormerlySerializedAs("orbDimAmount")]
    [SerializeField] private float glassDimAmount = 0.15f;

    [Header("Halo")]
    [Tooltip("The Halo's SpriteRenderer (the soft glow behind the essence). Its transparency pulses with the light.")]
    [SerializeField] private SpriteRenderer haloRenderer;
    [Tooltip("How far the halo's transparency swings on each frame change. 0.3 = up to ±30%. It can't get more opaque than fully opaque, so set the Halo's own colour Alpha a bit below 255 to leave room to brighten.")]
    [SerializeField] private float haloFlickerAmount = 0.3f;

    [Header("Feel")]
    [Tooltip("How quickly the glow eases toward each new flicker value. Higher = snappier, lower = softer.")]
    [SerializeField] private float smoothing = 18f;

    // The essence's own renderer: only read, to notice frame changes. Never tinted.
    private SpriteRenderer essenceRenderer;
    private Sprite lastSprite;
    private float baseIntensity;
    private Color baseGlassColor;
    private Color baseHaloColor;
    private float targetLightFactor = 1f;
    private float currentLightFactor = 1f;
    private float targetGlassFactor = 1f;
    private float currentGlassFactor = 1f;
    private float targetHaloFactor = 1f;
    private float currentHaloFactor = 1f;
    private bool warnedNoLight;
    private bool warnedNoGlass;
    private bool warnedNoHalo;

    private void Awake()
    {
        essenceRenderer = GetComponent<SpriteRenderer>();

        if (glassRenderer != null)
        {
            baseGlassColor = glassRenderer.color;
        }

        if (haloRenderer != null)
        {
            baseHaloColor = haloRenderer.color;
        }

        if (essenceLight != null)
        {
            baseIntensity = essenceLight.intensity;
        }
    }

    private void OnEnable()
    {
        lastSprite = essenceRenderer.sprite;
        targetLightFactor = 1f;
        currentLightFactor = 1f;
        targetGlassFactor = 1f;
        currentGlassFactor = 1f;
        targetHaloFactor = 1f;
        currentHaloFactor = 1f;
    }

    private void OnDisable()
    {
        // Never leave the light or glass stuck at a flicker value.
        if (essenceLight != null)
        {
            essenceLight.intensity = baseIntensity;
        }

        if (glassRenderer != null)
        {
            glassRenderer.color = baseGlassColor;
        }

        if (haloRenderer != null)
        {
            haloRenderer.color = baseHaloColor;
        }
    }

    // LateUpdate: the Animator swaps the sprite after Update, so this sees this frame's sprite.
    private void LateUpdate()
    {
        if (essenceLight == null)
        {
            if (!warnedNoLight)
            {
                warnedNoLight = true;
                Debug.LogWarning(
                    $"EssenceFlickerFeel on '{name}' has no Essence Light assigned — drag the EssenceLight (Light 2D) into the slot. Only the glass will flicker.",
                    this);
            }
        }

        if (glassRenderer == null && !warnedNoGlass)
        {
            warnedNoGlass = true;
            Debug.LogWarning(
                $"EssenceFlickerFeel on '{name}' has no Glass Renderer assigned — drag the GlassSphere (Sprite Renderer) into the slot. Only the light will flicker.",
                this);
        }

        if (haloRenderer == null && !warnedNoHalo)
        {
            warnedNoHalo = true;
            Debug.LogWarning(
                $"EssenceFlickerFeel on '{name}' has no Halo Renderer assigned — drag the Halo (Sprite Renderer) into the slot. The halo won't flicker.",
                this);
        }

        Sprite currentSprite = essenceRenderer.sprite;
        if (currentSprite != lastSprite)
        {
            lastSprite = currentSprite;
            PickNewFlicker();
        }

        float blend = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        currentLightFactor = Mathf.Lerp(currentLightFactor, targetLightFactor, blend);
        currentGlassFactor = Mathf.Lerp(currentGlassFactor, targetGlassFactor, blend);
        currentHaloFactor = Mathf.Lerp(currentHaloFactor, targetHaloFactor, blend);

        if (essenceLight != null)
        {
            essenceLight.intensity = baseIntensity * currentLightFactor;
        }

        if (glassRenderer != null)
        {
            Color color = baseGlassColor;
            color.r *= currentGlassFactor;
            color.g *= currentGlassFactor;
            color.b *= currentGlassFactor;
            glassRenderer.color = color;
        }

        if (haloRenderer != null)
        {
            // Pulse transparency (not colour) so the glow fades like light instead of turning grey.
            Color color = baseHaloColor;
            color.a = Mathf.Clamp01(baseHaloColor.a * currentHaloFactor);
            haloRenderer.color = color;
        }
    }

    // One random value drives both, so the light and the glass dip and brighten together.
    private void PickNewFlicker()
    {
        float swing = Random.Range(-1f, 1f);
        targetLightFactor = 1f + swing * lightFlickerAmount;

        // Glass only ever dims (it can't go brighter than its normal colour): dips when the light dips.
        float dip = Mathf.Clamp01(-swing);
        targetGlassFactor = 1f - dip * glassDimAmount;

        // Halo follows the light both ways: fainter when the light dips, stronger when it surges.
        targetHaloFactor = 1f + swing * haloFlickerAmount;
    }
}
