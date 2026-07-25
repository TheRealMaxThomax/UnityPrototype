using UnityEngine;

// Feel-only: shrinks the ground Shadow as SpriteHopState.Height rises (leap or knockup).
// Uses PeakHeight from the hop writer — no manual reference height. Apex Shadow Scale stays tunable.
[RequireComponent(typeof(SpriteHopState))]
public class HopShadowFeel : MonoBehaviour
{
    [SerializeField] private Transform shadow;
    [SerializeField] private float apexShadowScale = 0.55f;

    private SpriteHopState hopState;
    private Vector3 shadowRestScale = Vector3.one;
    private bool warnedMissing;

    private void Awake()
    {
        hopState = GetComponent<SpriteHopState>();
        ResolveShadow();

        if (shadow != null)
        {
            shadowRestScale = shadow.localScale;
        }
        else if (!warnedMissing)
        {
            warnedMissing = true;
            Debug.LogWarning(
                $"HopShadowFeel on '{name}' needs a Shadow/BlobShadow child — " +
                "create one or assign Shadow.",
                this);
        }
    }

    private void OnDisable()
    {
        RestoreShadow();
    }

    private void LateUpdate()
    {
        if (shadow == null || hopState == null) return;

        if (hopState.PeakHeight <= 0.0001f)
        {
            RestoreShadow();
            return;
        }

        float t = Mathf.Clamp01(hopState.Height / hopState.PeakHeight);
        float apex = t * t * (3f - 2f * t);
        float s = Mathf.Lerp(1f, apexShadowScale, apex);

        shadow.localScale = new Vector3(
            shadowRestScale.x * s,
            shadowRestScale.y * s,
            shadowRestScale.z);
    }

    private void RestoreShadow()
    {
        if (shadow != null)
        {
            shadow.localScale = shadowRestScale;
        }
    }

    private void ResolveShadow()
    {
        if (shadow != null) return;

        Transform found = transform.Find("Shadow");
        if (found == null)
        {
            found = transform.Find("BlobShadow");
        }

        shadow = found;
    }
}
