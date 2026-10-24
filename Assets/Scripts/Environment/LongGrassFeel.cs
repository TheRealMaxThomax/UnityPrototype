using System.Collections.Generic;
using UnityEngine;

// Feel-only: long grass tuft leans when player/minions overlap the trigger. No collision, no gameplay.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class LongGrassFeel : MonoBehaviour
{
    [SerializeField] private LayerMask walkerLayerMask;
    [SerializeField] private float maxLeanAngle = 12f;
    [SerializeField] private float leanSmoothing = 14f;
    [SerializeField] private float returnSpeed = 10f;
    [SerializeField] private float horizontalInfluence = 8f;

    private readonly HashSet<Collider2D> walkersInside = new HashSet<Collider2D>();
    private float currentLeanZ;
    private bool wasInWind;
    private bool warnedNotTrigger;
    private bool warnedEmptyMask;

    private void Awake()
    {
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
                        influence = Mathf.Clamp(velocityX * 0.15f, -1f, 1f);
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
        transform.rotation = Quaternion.Euler(0f, 0f, currentLeanZ);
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
