using System.Collections;
using UnityEngine;

// Feel-only: per-minion Reach leash feedback. Reads MinionController, never writes gameplay truth.
//  - Sprint-back: speeds up the walk animation to match the movement speed boost.
//  - Alert (!): a small purple ! pops above the head and fades when the minion gives up (left outside
//    Reach past leashGraceSeconds, in or out of combat) and starts sprinting back. Parented to the Visual,
//    so it rides the startled hop with the body.
//  - Startled hop: a quick surprised hop on the same moment, written to the sibling SpriteHopState (the
//    same lift Stone's leap uses, so SpriteHopFeel + HopShadowFeel animate it). Skipped if the minion has
//    no SpriteHopState or is already hopping (leap / knockback).
// Animator / body SpriteRenderer may live on a Visual child (auto-found, Shadow skipped).
[RequireComponent(typeof(MinionController))]
public class MinionLeashFeel : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer bodyRenderer;

    [Header("Alert (!)")]
    [Tooltip("Small purple ! prefab (just a SpriteRenderer). Add OneShotSfx to it if you want a pop sound.")]
    [SerializeField] private GameObject alertPrefab;
    [Tooltip("Gap in world units between the top of the body sprite and the !.")]
    [SerializeField] private float alertHeadPadding = 0.2f;
    [Tooltip("Total seconds the ! lives (quick pop, hold, then fade).")]
    [SerializeField] private float alertDuration = 0.8f;
    [Tooltip("Same layer as the reach ring so it's never hidden. Empty = keep the prefab's own.")]
    [SerializeField] private string alertSortingLayerName = "AmbientFX";
    [Tooltip("Above the reach ring (-1) and the move marker (0).")]
    [SerializeField] private int alertSortingOrder = 1;

    [Header("Startled hop")]
    [Tooltip("Peak lift of the surprised hop (world units). 0 = no hop. The hop's length is the minion's " +
             "Sprint Wind Up Seconds (MinionController) — the minion stands still while it hops, then sprints.")]
    [SerializeField] private float startleHopHeight = 0.25f;

    private MinionController minion;
    private HitStopLock hitStopLock;
    private SpriteHopState hopState;
    private Coroutine hopRoutine;
    private Coroutine alertRoutine;
    private GameObject activeAlert;
    private bool warnedMissingAlertPrefab;
    private bool animatorSpeedChanged;

    private void Awake()
    {
        minion = GetComponent<MinionController>();
        hitStopLock = GetComponent<HitStopLock>();
        hopState = GetComponent<SpriteHopState>();

        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);

        if (bodyRenderer == null) bodyRenderer = FindBodyRenderer();

        if (animator == null)
        {
            Debug.LogWarning($"MinionLeashFeel on '{name}' found no Animator — the sprint-back walk won't speed up.", this);
        }

        if (bodyRenderer == null)
        {
            Debug.LogWarning($"MinionLeashFeel on '{name}' found no body SpriteRenderer — the ! can't find the top of " +
                "the sprite, so it appears a fixed distance above the feet instead.", this);
        }
    }

    private void OnEnable()
    {
        minion.SprintBackStarted += HandleSprintBackStarted;
    }

    private void OnDisable()
    {
        minion.SprintBackStarted -= HandleSprintBackStarted;

        ClearAlert();
        StopStartleHop();

        if (animator != null && animatorSpeedChanged)
        {
            animator.speed = 1f;
            animatorSpeedChanged = false;
        }
    }

    private void Update()
    {
        if (animator == null) return;
        // HitStopLock owns the animator speed while frozen — don't fight it.
        if (hitStopLock != null && hitStopLock.IsFrozen) return;

        // Faster walk only once the sprint is actually moving the minion (not during the standing hop).
        float desired = minion.IsSprintingBack && !minion.IsSprintWindingUp ? minion.SprintSpeedMultiplier : 1f;
        if (!Mathf.Approximately(animator.speed, desired))
        {
            animator.speed = desired;
            animatorSpeedChanged = true;
        }
    }

    private void HandleSprintBackStarted()
    {
        ShowAlert();
        StartStartleHop();
    }

    // Quick parabola up and back down through SpriteHopState, lasting the minion's sprint wind-up (it
    // stands still for exactly this long, so it lands just as the sprint starts). Bails out if another
    // writer (Stone leap, knockback) is using the hop, and stops writing if one takes over mid-hop.
    private void StartStartleHop()
    {
        if (hopState == null || startleHopHeight <= 0f || minion.SprintWindUpSeconds <= 0f) return;
        if (hopState.Height > 0.001f) return;

        StopStartleHop();
        hopRoutine = StartCoroutine(StartleHopRoutine(minion.SprintWindUpSeconds));
    }

    private IEnumerator StartleHopRoutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (hopState.PeakHeight > 0.001f && !Mathf.Approximately(hopState.PeakHeight, startleHopHeight)) break;

            float t = elapsed / duration;
            hopState.SetHeight(startleHopHeight * 4f * t * (1f - t), startleHopHeight);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (Mathf.Approximately(hopState.PeakHeight, startleHopHeight)) hopState.Clear();
        hopRoutine = null;
    }

    private void StopStartleHop()
    {
        if (hopRoutine == null) return;

        StopCoroutine(hopRoutine);
        hopRoutine = null;
        if (hopState != null && Mathf.Approximately(hopState.PeakHeight, startleHopHeight)) hopState.Clear();
    }

    private void ShowAlert()
    {
        if (alertPrefab == null)
        {
            if (!warnedMissingAlertPrefab)
            {
                warnedMissingAlertPrefab = true;
                Debug.LogWarning($"MinionLeashFeel on '{name}' has no Alert Prefab — assign the purple ! prefab or " +
                    "the minion shows nothing when it gives up and sprints back.", this);
            }

            return;
        }

        ClearAlert();

        // Child of the Visual (the body sprite object SpriteHopFeel lifts), so the ! rides the startled hop
        // with the body instead of floating on its own. Falls back to the minion root with no Visual child.
        // It follows the minion while it sprints, and sits just above the top of the body sprite.
        Transform parent = bodyRenderer != null ? bodyRenderer.transform : transform;
        activeAlert = Instantiate(alertPrefab, parent);
        Vector3 localStart = new Vector3(0f, 1f, 0f);
        if (bodyRenderer != null)
        {
            Bounds bounds = bodyRenderer.bounds;
            Vector3 headWorld = new Vector3(bounds.center.x, bounds.max.y + alertHeadPadding, parent.position.z);
            localStart = parent.InverseTransformPoint(headWorld);
        }

        activeAlert.transform.localPosition = localStart;
        alertRoutine = StartCoroutine(AlertRoutine(activeAlert, localStart));
    }

    // Quick pop (overshoot then settle), hold, then fade out. No rise of its own — the hop lifts it.
    private IEnumerator AlertRoutine(GameObject alert, Vector3 localStart)
    {
        SpriteRenderer[] renderers = alert.GetComponentsInChildren<SpriteRenderer>(true);
        Color[] baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].color;
            if (!string.IsNullOrEmpty(alertSortingLayerName))
            {
                renderers[i].sortingLayerName = alertSortingLayerName;
                renderers[i].sortingOrder = alertSortingOrder;
            }
        }

        Vector3 baseScale = alert.transform.localScale;
        float duration = Mathf.Max(0.01f, alertDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            float scale = t < 0.2f
                ? Mathf.Lerp(0.4f, 1.2f, t / 0.2f)
                : Mathf.Lerp(1.2f, 1f, (t - 0.2f) / 0.2f);
            alert.transform.localScale = baseScale * scale;
            alert.transform.localPosition = localStart;

            float alpha = t < 0.5f ? 1f : 1f - (t - 0.5f) / 0.5f;
            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = baseColors[i];
                c.a *= alpha;
                renderers[i].color = c;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (activeAlert == alert) activeAlert = null;
        alertRoutine = null;
        Destroy(alert);
    }

    private void ClearAlert()
    {
        if (alertRoutine != null)
        {
            StopCoroutine(alertRoutine);
            alertRoutine = null;
        }

        if (activeAlert != null)
        {
            Destroy(activeAlert);
            activeAlert = null;
        }
    }

    private SpriteRenderer FindBodyRenderer()
    {
        SpriteRenderer own = GetComponent<SpriteRenderer>();
        if (own != null && !IsShadowObject(own.gameObject)) return own;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.transform == transform) continue;
            if (IsShadowObject(renderer.gameObject)) continue;
            return renderer;
        }

        return null;
    }

    private static bool IsShadowObject(GameObject go)
    {
        return go != null && (go.name == "Shadow" || go.name == "BlobShadow");
    }
}
