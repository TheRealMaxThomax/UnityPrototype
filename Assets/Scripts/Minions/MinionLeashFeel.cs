using System.Collections;
using UnityEngine;

// Feel-only: per-minion Reach leash feedback. Reads MinionController, never writes gameplay truth.
//  - Sprint-back: speeds up the walk animation to match the movement speed boost.
//  - Out-of-range flash: brief body tint when the minion drops a target outside Reach.
// Animator / body SpriteRenderer may live on a Visual child (auto-found, Shadow skipped).
[RequireComponent(typeof(MinionController))]
public class MinionLeashFeel : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer bodyRenderer;
    // Pale cool tint — placeholder, retune with palette/art.
    [SerializeField] private Color dropFlashColor = new Color(0.6f, 0.75f, 1f, 1f);
    [SerializeField] private float dropFlashDuration = 0.15f;

    private MinionController minion;
    private HitStopLock hitStopLock;
    private Color originalColor;
    private Coroutine flashRoutine;
    private bool animatorSpeedChanged;

    private void Awake()
    {
        minion = GetComponent<MinionController>();
        hitStopLock = GetComponent<HitStopLock>();

        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);

        if (bodyRenderer == null) bodyRenderer = FindBodyRenderer();

        if (animator == null)
        {
            Debug.LogWarning($"MinionLeashFeel on '{name}' found no Animator — the sprint-back walk won't speed up.", this);
        }

        if (bodyRenderer == null)
        {
            Debug.LogWarning($"MinionLeashFeel on '{name}' found no body SpriteRenderer — the out-of-range flash won't show.", this);
        }
        else
        {
            originalColor = bodyRenderer.color;
        }
    }

    private void OnEnable()
    {
        minion.UnreachableTargetDropped += HandleUnreachableTargetDropped;
    }

    private void OnDisable()
    {
        minion.UnreachableTargetDropped -= HandleUnreachableTargetDropped;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (bodyRenderer != null) bodyRenderer.color = originalColor;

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

        float desired = minion.IsSprintingBack ? minion.SprintSpeedMultiplier : 1f;
        if (!Mathf.Approximately(animator.speed, desired))
        {
            animator.speed = desired;
            animatorSpeedChanged = true;
        }
    }

    private void HandleUnreachableTargetDropped()
    {
        if (bodyRenderer == null || dropFlashDuration <= 0f) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        bodyRenderer.color = dropFlashColor;
        yield return new WaitForSeconds(dropFlashDuration);
        bodyRenderer.color = originalColor;
        flashRoutine = null;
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
