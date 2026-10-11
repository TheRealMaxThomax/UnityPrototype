using System.Collections;
using TMPro;
using UnityEngine;

// Feel-only: one floating damage digit. Spawns from DamageNumberFeel, then self-destroys.
// Uses world-space TextMeshPro (3D), NOT TextMeshProUGUI/Canvas — canvas + Pixel Perfect
// clips/garbles small bitmap glyphs. Never writes gameplay truth.
public class DamageNumberPopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro label;
    [SerializeField] private float riseDistance = 0.55f;
    [SerializeField] private float duration = 0.65f;
    // Loud FX — white like hit sparks (COLOUR_PALETTE).
    [SerializeField] private Color textColor = Color.white;

    private Coroutine playRoutine;

    private void Awake()
    {
        if (label == null)
        {
            label = GetComponentInChildren<TextMeshPro>(true);
        }

        if (label == null)
        {
            Debug.LogWarning(
                $"DamageNumberPopup on '{name}' has no TextMeshPro — add a 3D TextMeshPro " +
                "(not UI TMP) with the m5x7 font asset and assign Label.",
                this);
            return;
        }

        // Default layer; Play() sets Characters vs Characters_High from victim elevation.
        ApplySortingForElevation(0);
        label.sortingOrder = 20;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Overflow;

        if (label.font != null && label.font.atlasTexture != null)
        {
            label.font.atlasTexture.filterMode = FilterMode.Point;
        }
    }

    // Called by DamageNumberFeel right after Instantiate. elevation: 0 = Characters, ≥1 = Characters_High.
    public void Play(float amount, int elevation = 0)
    {
        if (label == null)
        {
            Destroy(gameObject);
            return;
        }

        ApplySortingForElevation(elevation);
        label.text = FormatAmount(amount);
        label.color = textColor;

        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
        }

        playRoutine = StartCoroutine(RiseAndFade());
    }

    private IEnumerator RiseAndFade()
    {
        Vector3 start = PixelSnap.Snap(transform.position);
        transform.position = start;
        Vector3 end = PixelSnap.Snap(start + Vector3.up * riseDistance);
        float time = Mathf.Max(0.01f, duration);
        float elapsed = 0f;
        Color startColor = textColor;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / time);
            float ease = 1f - (1f - t) * (1f - t);
            transform.position = PixelSnap.Snap(Vector3.Lerp(start, end, ease));

            Color c = startColor;
            c.a = startColor.a * (1f - t);
            label.color = c;

            yield return null;
        }

        playRoutine = null;
        Destroy(gameObject);
    }

    private static string FormatAmount(float amount)
    {
        // Health already half-up-rounds to whole numbers; show that value.
        return Mathf.RoundToInt(amount).ToString();
    }

    private void ApplySortingForElevation(int elevation)
    {
        if (label == null) return;

        string layerName = elevation >= 1 ? "Characters_High" : "Characters";
        label.sortingLayerID = SortingLayer.NameToID(layerName);
    }
}
