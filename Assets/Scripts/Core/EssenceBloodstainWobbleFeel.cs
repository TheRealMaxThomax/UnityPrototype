using UnityEngine;

// Feel-only: the Essence Phial (bloodstain) rocks side to side on a timer, like a Pokeball mid-catch,
// then sits still until the next wobble. Fully automatic — nothing to do with the player walking up to it.
// Each wobble = a few swings that shrink to nothing (left, right, smaller left, smaller right ... still).
// Rotates the Wobble Target around ITS pivot, so set the sprite Pivot to Bottom and the phial rocks on its base.
// Reads its own timer only; never writes gameplay truth. Sits on the EssenceBloodstain prefab root.
public class EssenceBloodstainWobbleFeel : MonoBehaviour
{
    [Tooltip("What to rock. Leave empty to rock this GameObject (fine — the bloodstain has no collider, and rotating doesn't move it).")]
    [SerializeField] private Transform wobbleTarget;
    [Tooltip("Seconds from the START of one wobble to the START of the next. Must be longer than one wobble (swing period x swing count) or it just wobbles non-stop.")]
    [SerializeField] private float wobbleInterval = 3f;
    [Tooltip("How far the first swing tilts, in degrees. Later swings shrink from this.")]
    [SerializeField] private float maxAngle = 14f;
    [Tooltip("Seconds for one full left-and-right rock. Smaller = quicker, twitchier.")]
    [SerializeField] private float swingPeriod = 0.5f;
    [Tooltip("How many full left-and-right rocks in one wobble. 2 = left, right, smaller left, smaller right, still.")]
    [SerializeField] private int swingCount = 2;

    private float clockSeconds;
    private Quaternion baseRotation;
    private Transform target;

    private void OnEnable()
    {
        target = wobbleTarget != null ? wobbleTarget : transform;
        baseRotation = target.localRotation;
        clockSeconds = 0f;
    }

    private void OnDisable()
    {
        // Never leave the phial stuck mid-tilt.
        if (target != null)
        {
            target.localRotation = baseRotation;
        }
    }

    // LateUpdate: runs after the Animator, so the wobble layers on top of the Essence-swirl frames.
    private void LateUpdate()
    {
        if (target == null) return;

        clockSeconds += Time.deltaTime;

        float wobbleLength = Mathf.Max(0.01f, swingPeriod) * Mathf.Max(1, swingCount);
        float cycleLength = Mathf.Max(wobbleInterval, wobbleLength);

        // Each cycle = still for a while, then the wobble at the END of the cycle.
        // (So the very first wobble comes after one quiet stretch, not the moment it appears.)
        float cyclePosition = Mathf.Repeat(clockSeconds, cycleLength);
        float wobbleStart = cycleLength - wobbleLength;

        float angle = 0f;
        if (cyclePosition >= wobbleStart)
        {
            float t = cyclePosition - wobbleStart;                  // 0 .. wobbleLength
            float swing = Mathf.Sin(t / swingPeriod * Mathf.PI * 2f);
            float fade = 1f - t / wobbleLength;                     // 1 -> 0: swings die away
            angle = maxAngle * swing * fade;
        }

        target.localRotation = baseRotation * Quaternion.Euler(0f, 0f, angle);
    }
}
