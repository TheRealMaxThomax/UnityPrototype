using System.Collections.Generic;
using UnityEngine;

// Feel-only: long grass tuft bends when player/minions overlap the trigger (and when a gust passes). No collision, no gameplay.
// PIXEL-PERFECT: nothing rotates. The smoothed lean is turned into a whole-pixel tip offset and handed to the
// Custom/GrassBend shader (via a MaterialPropertyBlock), which slides each sprite row sideways by whole pixels.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class LongGrassFeel : MonoBehaviour
{
    [SerializeField] private LayerMask walkerLayerMask;
    [SerializeField] private float maxLeanAngle = 12f;
    [SerializeField] private float leanSmoothing = 14f;
    [SerializeField] private float returnSpeed = 10f;
    [SerializeField] private float horizontalInfluence = 8f;
    [Tooltip("How many whole pixels the tip slides at full lean. The sprite needs transparent padding on each side of at least this + 1 (a gust shake can overshoot a little).")]
    [SerializeField] private float maxBendPixels = 6f;
    [Tooltip("Shape of the bend. 1 = straight lean (every row slides evenly). Higher = the tip swings most while the lower blades stay calmer. Try 1.4-2.")]
    [SerializeField] private float bendCurve = 1.6f;
    [Tooltip("How hard a moving walker pushes the grass: walker speed x this = push (capped at full lean). Higher = fast walkers bend it fully.")]
    [SerializeField] private float velocityInfluence = 0.25f;

    private readonly HashSet<Collider2D> walkersInside = new HashSet<Collider2D>();
    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock bendBlock;
    private float currentLeanZ;
    private float lastWrittenBend = float.NaN;
    private bool hasBendMaterial;
    private bool wasInWind;
    private bool warnedNotTrigger;
    private bool warnedEmptyMask;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        bendBlock = new MaterialPropertyBlock();

        hasBendMaterial = spriteRenderer.sharedMaterial != null
            && spriteRenderer.sharedMaterial.HasProperty(SpriteOutlineUtil.BendId);
        if (!hasBendMaterial)
        {
            Debug.LogWarning(
                $"LongGrassFeel on '{name}' needs the GrassBend material on its SpriteRenderer (shader Custom/GrassBend) — " +
                "without it the grass won't bend at all.",
                this);
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger && !warnedNotTrigger)
        {
            warnedNotTrigger = true;
            Debug.LogWarning(
                $"LongGrassFeel on '{name}' needs a trigger collider (Is Trigger on) — walkers won't wobble and solid colliders block movement.",
                this);
        }

        if (walkerLayerMask.value == 0 && !warnedEmptyMask)
        {
            warnedEmptyMask = true;
            Debug.LogWarning(
                $"LongGrassFeel on '{name}' has empty Walker Layer Mask — assign Player, Minions, PlayerHigh, MinionsHigh.",
                this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsWalker(other))
        {
            return;
        }

        walkersInside.Add(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!IsWalker(other))
        {
            return;
        }

        walkersInside.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        walkersInside.Remove(other);
    }

    private void Update()
    {
        PruneDestroyedWalkers();

        float targetLeanZ = 0f;
        if (walkersInside.Count > 0)
        {
            float influenceSum = 0f;
            int count = 0;

            Vector2 tuftPos = transform.position;
            foreach (Collider2D walker in walkersInside)
            {
                if (walker == null)
                {
                    continue;
                }

                Vector2 walkerPos = walker.attachedRigidbody != null
                    ? walker.attachedRigidbody.position
                    : walker.bounds.center;

                float offsetX = tuftPos.x - walkerPos.x;
                float influence = Mathf.Clamp(offsetX * horizontalInfluence, -1f, 1f);

                Rigidbody2D rb = walker.attachedRigidbody;
                if (rb != null && rb.linearVelocity.sqrMagnitude > 0.04f)
                {
                    float velocityX = rb.linearVelocity.x;
                    if (Mathf.Abs(velocityX) > 0.01f)
                    {
                        influence = Mathf.Clamp(velocityX * velocityInfluence, -1f, 1f);
                    }
                }

                influenceSum += influence;
                count++;
            }

            if (count > 0)
            {
                targetLeanZ = -(influenceSum / count) * maxLeanAngle;
            }
        }

        float windLeanZ = AmbientGustFeel.SampleWindLean(transform.position, maxLeanAngle);
        targetLeanZ += windLeanZ;

        bool inWind = windLeanZ != 0f;
        if (inWind && !wasInWind)
        {
            AmbientGustFeel.KickTuftBits(transform.position);
        }

        wasInWind = inWind;

        float smooth = (walkersInside.Count > 0 || inWind) ? leanSmoothing : returnSpeed;
        currentLeanZ = Mathf.Lerp(currentLeanZ, targetLeanZ, smooth * Time.deltaTime);
        ApplyBend();
    }

    // Lean degrees -> whole-pixel tip offset. The old rotation leaned the tip LEFT for positive degrees,
    // the shader slides RIGHT for a positive bend, so the sign flips here.
    private void ApplyBend()
    {
        if (!hasBendMaterial)
        {
            return;
        }

        float bendPixels = Mathf.Round(-currentLeanZ / Mathf.Max(0.01f, maxLeanAngle) * maxBendPixels);

        // Most tufts sit still most of the time — only touch the renderer when the pixel step changes.
        if (bendPixels == lastWrittenBend)
        {
            return;
        }

        lastWrittenBend = bendPixels;
        SpriteOutlineUtil.WriteBend(spriteRenderer, bendBlock, bendPixels, bendCurve);
    }

    private void OnDisable()
    {
        // Never leave a tuft stuck mid-bend.
        if (spriteRenderer != null && bendBlock != null)
        {
            spriteRenderer.SetPropertyBlock(null);
        }

        currentLeanZ = 0f;
        lastWrittenBend = float.NaN;
    }

    private bool IsWalker(Collider2D other)
    {
        if (walkerLayerMask.value == 0)
        {
            return false;
        }

        int layerBit = 1 << other.gameObject.layer;
        if ((walkerLayerMask.value & layerBit) == 0)
        {
            return false;
        }

        if (other.attachedRigidbody == null)
        {
            return false;
        }

        return true;
    }

    private void PruneDestroyedWalkers()
    {
        if (walkersInside.Count == 0)
        {
            return;
        }

        walkersInside.RemoveWhere(c => c == null);
    }
}
