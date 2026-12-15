using UnityEngine;

// Feel-only: the Essence Phial (bloodstain) shivers side to side on a timer, like a Pokeball mid-catch,
// then sits still until the next shake. Fully automatic — nothing to do with the player walking up to it.
// Each shake = a few swings that shrink to nothing (left, right, smaller left, smaller right ... still).
// PIXEL-PERFECT: it SLIDES the Wobble Target sideways in whole 1/16 steps (PixelSnap) and never rotates it,
// so no pixel is ever resampled or shimmers (rotating a Point-filtered sprite does that).
// Reads its own timer only; never writes gameplay truth. Mount on the phial's Visual child (the sprite object),
// so the outline follows it and the sibling "E" prompt stays still.
public class EssenceBloodstainWobbleFeel : MonoBehaviour
{
    [Tooltip("What to shake. Leave empty to shake this GameObject. Use the Visual child, not the prefab root.")]
    [SerializeField] private Transform wobbleTarget;
    [Tooltip("Seconds from the START of one shake to the START of the next. Must be longer than one shake (swing period x swing count) or it just shakes non-stop.")]
    [SerializeField] private float wobbleInterval = 3f;
    [Tooltip("How far the first swing slides each way, in world units (16 = one tile). 0.125 = 2 pixels. Later swings shrink from this.")]
    [SerializeField] private float maxOffset = 0.125f;
    [Tooltip("Seconds for one full left-and-right swing. Smaller = quicker, twitchier.")]
    [SerializeField] private float swingPeriod = 0.5f;
    [Tooltip("How many full left-and-right swings in one shake. 2 = left, right, smaller left, smaller right, still.")]
    [SerializeField] private int swingCount = 2;

    private float clockSeconds;
    private Vector3 basePosition;
    private Transform target;

    private void OnEnable()
    {
        target = wobbleTarget != null ? wobbleTarget : transform;
        basePosition = target.localPosition;
        clockSeconds = 0f;
    }

    private void OnDisable()
    {
        // Never leave the phial stuck off to one side.
        if (target != null)
        {
            target.localPosition = basePosition;
        }
    }

    // LateUpdate: runs after the Animator, so the shake layers on top of the Essence-swirl frames.
    private void LateUpdate()
    {
        if (target == null) return;

        clockSeconds += Time.deltaTime;

        float shakeLength = Mathf.Max(0.01f, swingPeriod) * Mathf.Max(1, swingCount);
        float cycleLength = Mathf.Max(wobbleInterval, shakeLength);

        // Each cycle = still for a while, then the shake at the END of the cycle.
        // (So the very first shake comes after one quiet stretch, not the moment it appears.)
        float cyclePosition = Mathf.Repeat(clockSeconds, cycleLength);
        float shakeStart = cycleLength - shakeLength;

        float offsetX = 0f;
        if (cyclePosition >= shakeStart)
        {
            float t = cyclePosition - shakeStart;                   // 0 .. shakeLength
            float swing = Mathf.Sin(t / Mathf.Max(0.01f, swingPeriod) * Mathf.PI * 2f);
            float fade = 1f - t / shakeLength;                      // 1 -> 0: swings die away
            // Only the OFFSET is snapped, so the rest position you set in the Editor is never nudged.
            offsetX = PixelSnap.Snap(maxOffset * swing * fade);
        }

        target.localPosition = basePosition + new Vector3(offsetX, 0f, 0f);
    }
}
