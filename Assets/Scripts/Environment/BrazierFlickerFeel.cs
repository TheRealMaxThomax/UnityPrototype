using UnityEngine;
using UnityEngine.Rendering.Universal;

// Feel-only: a brazier's warm light flickers like a real fire, in step with the flame
// animation. Each time the Flame sprite changes frame it picks a new random brightness and
// glides toward it, now and then taking a deeper dip. The light's size breathes a little with
// the brightness. If no Flame Renderer is set it falls back to a random-interval timer.
// Never writes gameplay truth. Put on the brazier prefab root (the Light 2D can be a child).
public class BrazierFlickerFeel : MonoBehaviour
{
    [Header("Light")]
    [Tooltip("The brazier's Light 2D (Point). Empty = looks for one on this object or its children.")]
    [SerializeField] private Light2D brazierLight;
    [Tooltip("How far the light intensity swings around its normal value on each twitch. 0.25 = up to ±25%.")]
    [SerializeField] private float flickerAmount = 0.25f;
    [Tooltip("How much the light's size follows the brightness change. 0 = size never changes, 0.25 = size swings a quarter as much as the brightness.")]
    [SerializeField] private float radiusFollow = 0.25f;

    [Header("Flame sync")]
    [Tooltip("The Flame child's SpriteRenderer. Every time its sprite changes frame, the light picks a new brightness. Empty = looks for a child named 'Flame'.")]
    [SerializeField] private SpriteRenderer flameRenderer;

    [Header("Fallback timing (only used when there is no Flame Renderer)")]
    [Tooltip("Shortest wait (seconds) before the flame picks a new brightness.")]
    [SerializeField] private float minInterval = 0.05f;
    [Tooltip("Longest wait (seconds) before the flame picks a new brightness.")]
    [SerializeField] private float maxInterval = 0.18f;

    [Header("Dips")]
    [Tooltip("Chance (0-1) that a twitch is a deeper dip, like the fire catching its breath. 0.12 = about 1 in 8.")]
    [Range(0f, 1f)]
    [SerializeField] private float dipChance = 0.12f;
    [Tooltip("How much extra the light drops on a dip. 0.3 = another 30% dimmer.")]
    [SerializeField] private float dipAmount = 0.3f;

    [Header("Feel")]
    [Tooltip("How quickly the light glides toward each new brightness. Higher = snappier, lower = softer.")]
    [SerializeField] private float smoothing = 14f;

    private float baseIntensity;
    private float baseOuterRadius;
    private float targetFactor = 1f;
    private float currentFactor = 1f;
    private float timer;
    private bool warnedNoLight;
    private bool warnedNoFlame;
    private Sprite lastFlameSprite;

    private void OnEnable()
    {
        if (brazierLight == null)
        {
            brazierLight = GetComponentInChildren<Light2D>();
        }

        // Remember the normal values now so OnDisable can put them back exactly.
        if (brazierLight != null)
        {
            baseIntensity = brazierLight.intensity;
            baseOuterRadius = brazierLight.pointLightOuterRadius;
        }

        if (flameRenderer == null)
        {
            Transform flame = transform.Find("Flame");
            if (flame != null)
            {
                flameRenderer = flame.GetComponent<SpriteRenderer>();
            }
        }

        lastFlameSprite = flameRenderer != null ? flameRenderer.sprite : null;

        targetFactor = 1f;
        currentFactor = 1f;

        // Fallback timer only: random head start so braziers don't twitch together.
        timer = Random.Range(0f, Mathf.Max(0.01f, maxInterval));
    }

    private void OnDisable()
    {
        // Never leave the light stuck at a flicker value.
        if (brazierLight != null)
        {
            brazierLight.intensity = baseIntensity;
            brazierLight.pointLightOuterRadius = baseOuterRadius;
        }
    }

    // LateUpdate: the Animator swaps the flame sprite after Update, so this sees this frame's sprite.
    private void LateUpdate()
    {
        if (brazierLight == null)
        {
            if (!warnedNoLight)
            {
                warnedNoLight = true;
                Debug.LogWarning(
                    $"BrazierFlickerFeel on '{name}' has no Light 2D — add a Point Light 2D under the brazier (or drag it into Brazier Light). Nothing will flicker.",
                    this);
            }

            return;
        }

        if (flameRenderer != null)
        {
            // Synced: a new flame frame = a new twitch.
            Sprite currentSprite = flameRenderer.sprite;
            if (currentSprite != lastFlameSprite)
            {
                lastFlameSprite = currentSprite;
                PickNewTwitch();
            }
        }
        else
        {
            if (!warnedNoFlame)
            {
                warnedNoFlame = true;
                Debug.LogWarning(
                    $"BrazierFlickerFeel on '{name}' has no Flame Renderer (and no child named 'Flame') — drag the Flame child's Sprite Renderer into the slot. Using a random timer instead, so the light won't match the flame frames.",
                    this);
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                PickNewTwitch();
            }
        }

        float blend = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        currentFactor = Mathf.Lerp(currentFactor, targetFactor, blend);

        brazierLight.intensity = baseIntensity * currentFactor;
        brazierLight.pointLightOuterRadius = baseOuterRadius * (1f + (currentFactor - 1f) * radiusFollow);
    }

    private void PickNewTwitch()
    {
        float low = Mathf.Min(minInterval, maxInterval);
        float high = Mathf.Max(minInterval, maxInterval);
        timer = Random.Range(low, high);

        float swing = Random.Range(-1f, 1f);
        float factor = 1f + swing * flickerAmount;

        if (Random.value < dipChance)
        {
            factor -= dipAmount;
        }

        targetFactor = Mathf.Max(0f, factor);
    }
}
