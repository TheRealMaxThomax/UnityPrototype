using UnityEngine;

// Feel-only: above-head stars while StunState is active. Bob in place; never writes stun.
// Parent Stars Visual under the body Visual child so knockup carries the stars with the sprite.
[RequireComponent(typeof(StunState))]
public class StunStarsFeel : MonoBehaviour
{
    [SerializeField] private Transform starsVisual;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private float heightPadding = 0.1f;
    [SerializeField] private float bobAmplitude = 0.04f;
    [SerializeField] private float bobSpeed = 10f;

    private StunState stunState;
    private bool showing;
    private bool warnedMissing;

    private void Awake()
    {
        stunState = GetComponent<StunState>();
        ResolveStarsVisual();
        ResolveBodyRenderer();

        if (starsVisual == null)
        {
            WarnOnce(
                $"StunStarsFeel on '{name}' has no Stars Visual — create a child named StunStars " +
                "(SpriteRenderer with basic_stars), parent it under Visual, and assign Stars Visual.");
            return;
        }

        SetShowing(false);
    }

    private void OnEnable()
    {
        if (stunState != null)
        {
            stunState.StunnedChanged += HandleStunnedChanged;
        }

        SetShowing(stunState != null && stunState.IsStunned);
    }

    private void OnDisable()
    {
        if (stunState != null)
        {
            stunState.StunnedChanged -= HandleStunnedChanged;
        }

        SetShowing(false);
    }

    private void LateUpdate()
    {
        if (!showing || starsVisual == null) return;

        Vector3 anchor = ResolveHeadAnchor();
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        starsVisual.position = anchor + Vector3.up * bob;
    }

    private void HandleStunnedChanged(bool stunned)
    {
        SetShowing(stunned);
    }

    private void SetShowing(bool show)
    {
        showing = show;
        if (starsVisual == null) return;

        if (starsVisual.gameObject.activeSelf != show)
        {
            starsVisual.gameObject.SetActive(show);
        }
    }

    private Vector3 ResolveHeadAnchor()
    {
        if (bodyRenderer != null)
        {
            Bounds bounds = bodyRenderer.bounds;
            return new Vector3(bounds.center.x, bounds.max.y + heightPadding, transform.position.z);
        }

        return transform.position + Vector3.up * (0.75f + heightPadding);
    }

    private void ResolveStarsVisual()
    {
        if (starsVisual != null) return;

        Transform found = transform.Find("StunStars");
        if (found == null)
        {
            // Common: StunStars under Visual
            Transform visual = transform.Find("Visual");
            if (visual != null)
            {
                found = visual.Find("StunStars");
            }
        }

        starsVisual = found;
    }

    private void ResolveBodyRenderer()
    {
        if (bodyRenderer != null && IsShadowObject(bodyRenderer.gameObject))
        {
            bodyRenderer = null;
        }

        if (bodyRenderer != null) return;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (IsShadowObject(renderer.gameObject)) continue;
            if (renderer.gameObject.name == "StunStars") continue;
            if (starsVisual != null && renderer.transform == starsVisual) continue;
            bodyRenderer = renderer;
            return;
        }
    }

    private void WarnOnce(string message)
    {
        if (warnedMissing) return;
        warnedMissing = true;
        Debug.LogWarning(message, this);
    }

    private static bool IsShadowObject(GameObject go)
    {
        return go != null && (go.name == "Shadow" || go.name == "BlobShadow");
    }
}
