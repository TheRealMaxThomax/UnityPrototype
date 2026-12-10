using System.Collections.Generic;
using UnityEngine;

// Feel-only: the floating essence orb bobs up and down on a slow sine wave, and the
// "anti shadow" (a soft light pool on the floor under it) reacts to the height. Orb low =
// pool small + bright; orb high = pool wide + faint. It's HopShadowFeel inverted: light,
// not darkness. The pool itself stays on the floor (it is never moved, only scaled/faded).
// The orb's position snaps to the 1/16 pixel grid (PixelSnap); scale + alpha stay smooth.
// Reads its own timer only; never writes gameplay truth.
public class EssenceBobFeel : MonoBehaviour
{
    [Header("Bob")]
    [Tooltip("Everything that floats: drag GlassSphere, Essence and Halo here (and EssenceLight too if you want the light to float with them). They all move together.")]
    [SerializeField] private List<Transform> bobTargets = new List<Transform>();
    [Tooltip("How far up and down the orb travels from its resting spot, in world units (16 = one tile). 0.25 = 4 pixels each way.")]
    [SerializeField] private float bobHeight = 0.25f;
    [Tooltip("Seconds for one full up-and-down cycle. Bigger = slower, lazier float.")]
    [SerializeField] private float bobPeriod = 3f;

    [Header("Anti Shadow (floor light pool)")]
    [Tooltip("The SpriteRenderer of the 'anti shadow' child on the floor. Its position is never changed, only its size and transparency.")]
    [SerializeField] private SpriteRenderer antiShadowRenderer;
    [Tooltip("Pool size multiplier when the orb is at its LOWEST point (1 = the size you set in the Editor).")]
    [SerializeField] private float scaleWhenLow = 0.85f;
    [Tooltip("Pool size multiplier when the orb is at its HIGHEST point.")]
    [SerializeField] private float scaleWhenHigh = 1.15f;
    [Tooltip("Pool transparency multiplier when the orb is LOW (1 = the Alpha you set in the Editor, so it can't go brighter than that).")]
    [Range(0f, 1f)]
    [SerializeField] private float alphaWhenLow = 1f;
    [Tooltip("Pool transparency multiplier when the orb is HIGH. Lower = fainter when the orb is high.")]
    [Range(0f, 1f)]
    [SerializeField] private float alphaWhenHigh = 0.45f;

    private Vector3[] baseLocalPositions;
    private Vector3 baseAntiShadowScale = Vector3.one;
    private Color baseAntiShadowColor = Color.white;
    private float phaseSeconds;
    private bool warnedNoTargets;
    private bool warnedNoAntiShadow;

    private void OnEnable()
    {
        // Remember the resting values now so OnDisable can put everything back exactly.
        baseLocalPositions = new Vector3[bobTargets.Count];
        for (int i = 0; i < bobTargets.Count; i++)
        {
            if (bobTargets[i] != null)
            {
                baseLocalPositions[i] = bobTargets[i].localPosition;
            }
        }

        if (antiShadowRenderer != null)
        {
            baseAntiShadowScale = antiShadowRenderer.transform.localScale;
            baseAntiShadowColor = antiShadowRenderer.color;
        }

        phaseSeconds = 0f;
    }

    private void OnDisable()
    {
        // Never leave the orb or the pool stuck mid-bob.
        for (int i = 0; i < bobTargets.Count && i < baseLocalPositions.Length; i++)
        {
            if (bobTargets[i] != null)
            {
                bobTargets[i].localPosition = baseLocalPositions[i];
            }
        }

        if (antiShadowRenderer != null)
        {
            antiShadowRenderer.transform.localScale = baseAntiShadowScale;
            antiShadowRenderer.color = baseAntiShadowColor;
        }
    }

    // LateUpdate: runs after the Animator, so the bob layers on top of whatever it set.
    private void LateUpdate()
    {
        WarnIfMissing();

        phaseSeconds += Time.deltaTime;
        float period = Mathf.Max(0.01f, bobPeriod);

        // Sine already slows at the top and bottom, so the bob eases on its own.
        float wave = Mathf.Sin(phaseSeconds / period * Mathf.PI * 2f); // -1 (low) .. 1 (high)
        float height01 = (wave + 1f) * 0.5f;                           // 0 = low, 1 = high

        // Position steps in whole pixels (1/16 unit) so the orb moves like the rest of the pixel
        // world instead of gliding. Only the offset is snapped, so the rest position you set in
        // the Editor is never nudged. Scale + alpha below stay smooth on purpose.
        Vector3 offset = Vector3.up * PixelSnap.Snap(wave * bobHeight);
        for (int i = 0; i < bobTargets.Count && i < baseLocalPositions.Length; i++)
        {
            if (bobTargets[i] != null)
            {
                bobTargets[i].localPosition = baseLocalPositions[i] + offset;
            }
        }

        if (antiShadowRenderer != null)
        {
            float scale = Mathf.Lerp(scaleWhenLow, scaleWhenHigh, height01);
            antiShadowRenderer.transform.localScale = new Vector3(
                baseAntiShadowScale.x * scale,
                baseAntiShadowScale.y * scale,
                baseAntiShadowScale.z);

            Color color = baseAntiShadowColor;
            color.a = Mathf.Clamp01(baseAntiShadowColor.a * Mathf.Lerp(alphaWhenLow, alphaWhenHigh, height01));
            antiShadowRenderer.color = color;
        }
    }

    private void WarnIfMissing()
    {
        if (!warnedNoTargets && !HasAnyTarget())
        {
            warnedNoTargets = true;
            Debug.LogWarning(
                $"EssenceBobFeel on '{name}' has no Bob Targets — drag GlassSphere, Essence and Halo into the list. Nothing will float.",
                this);
        }

        if (!warnedNoAntiShadow && antiShadowRenderer == null)
        {
            warnedNoAntiShadow = true;
            Debug.LogWarning(
                $"EssenceBobFeel on '{name}' has no Anti Shadow Renderer — drag the 'anti shadow' child (Sprite Renderer) into the slot. The orb still bobs, but the floor glow won't react.",
                this);
        }
    }

    private bool HasAnyTarget()
    {
        for (int i = 0; i < bobTargets.Count; i++)
        {
            if (bobTargets[i] != null) return true;
        }

        return false;
    }
}
