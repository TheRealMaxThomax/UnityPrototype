using System.Collections;
using UnityEngine;

// Feel-only: Stone leap polish — windup crouch, stretch in air, land squash pulse.
// Leap-only (reads StoneSpecial.Phase); not used for knockup.
// Apex shadow shrink lives on shared HopShadowFeel. Never writes gameplay.
[RequireComponent(typeof(StoneSpecial))]
[RequireComponent(typeof(SpriteHopState))]
public class StoneLeapFeel : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [Header("In-air")]
    [SerializeField] private float apexScaleX = 0.94f;
    [SerializeField] private float apexScaleY = 1.2f;
    [Header("Windup crouch + land squash (shared scale)")]
    [SerializeField] private float landSquashX = 1.08f;
    [SerializeField] private float landSquashY = 0.8f;
    [SerializeField] private float landSquashDuration = 0.2f;

    private StoneSpecial stoneSpecial;
    private SpriteHopState hopState;
    private Vector3 visualRestScale = Vector3.one;
    private StoneSpecial.LeapPhase previousPhase = StoneSpecial.LeapPhase.None;
    private Coroutine landRoutine;
    private bool warnedMissing;

    private void Awake()
    {
        stoneSpecial = GetComponent<StoneSpecial>();
        hopState = GetComponent<SpriteHopState>();
        ResolveVisual();

        if (visual != null)
        {
            visualRestScale = visual.localScale;
        }

        if (visual == null && !warnedMissing)
        {
            warnedMissing = true;
            Debug.LogWarning(
                $"StoneLeapFeel on '{name}' needs a Visual child for squash/stretch — " +
                "assign Visual (body SpriteRenderer child).",
                this);
        }
    }

    private void OnDisable()
    {
        if (landRoutine != null)
        {
            StopCoroutine(landRoutine);
            landRoutine = null;
        }

        RestoreVisual();
        previousPhase = StoneSpecial.LeapPhase.None;
    }

    private void LateUpdate()
    {
        StoneSpecial.LeapPhase phase = stoneSpecial != null
            ? stoneSpecial.Phase
            : StoneSpecial.LeapPhase.None;

        if (phase == StoneSpecial.LeapPhase.Windup)
        {
            StopLandRoutine();
            ApplyCrouchPresentation();
        }
        else if (phase == StoneSpecial.LeapPhase.Air)
        {
            StopLandRoutine();
            ApplyAirPresentation();
        }
        else if (previousPhase == StoneSpecial.LeapPhase.Air)
        {
            if (visual != null && landSquashDuration > 0f)
            {
                landRoutine = StartCoroutine(LandSquashRoutine());
            }
            else
            {
                RestoreVisual();
            }
        }
        else if (previousPhase == StoneSpecial.LeapPhase.Windup)
        {
            RestoreVisual();
        }
        else if (landRoutine == null)
        {
            RestoreVisual();
        }

        previousPhase = phase;
    }

    private void ApplyCrouchPresentation()
    {
        if (visual == null) return;

        visual.localScale = new Vector3(
            visualRestScale.x * landSquashX,
            visualRestScale.y * landSquashY,
            visualRestScale.z);
    }

    private void ApplyAirPresentation()
    {
        if (visual == null) return;

        float peak = hopState != null ? hopState.PeakHeight : 0f;
        if (peak <= 0.0001f) peak = stoneSpecial != null ? stoneSpecial.HopHeight : 0.75f;
        float t = hopState != null ? Mathf.Clamp01(hopState.Height / Mathf.Max(0.01f, peak)) : 0f;
        float apex = t * t * (3f - 2f * t);

        float sx = Mathf.Lerp(visualRestScale.x, visualRestScale.x * apexScaleX, apex);
        float sy = Mathf.Lerp(visualRestScale.y, visualRestScale.y * apexScaleY, apex);
        visual.localScale = new Vector3(sx, sy, visualRestScale.z);
    }

    private IEnumerator LandSquashRoutine()
    {
        float duration = Mathf.Max(0.01f, landSquashDuration);
        float elapsed = 0f;
        Vector3 squash = new Vector3(
            visualRestScale.x * landSquashX,
            visualRestScale.y * landSquashY,
            visualRestScale.z);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = t * t;
            visual.localScale = Vector3.Lerp(squash, visualRestScale, ease);
            yield return null;
        }

        RestoreVisual();
        landRoutine = null;
    }

    private void StopLandRoutine()
    {
        if (landRoutine == null) return;
        StopCoroutine(landRoutine);
        landRoutine = null;
    }

    private void RestoreVisual()
    {
        if (visual != null)
        {
            visual.localScale = visualRestScale;
        }
    }

    private void ResolveVisual()
    {
        if (visual != null) return;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.transform == transform) continue;
            string n = renderer.gameObject.name;
            if (n == "Shadow" || n == "BlobShadow" || n == "StunStars") continue;
            visual = renderer.transform;
            return;
        }
    }
}
