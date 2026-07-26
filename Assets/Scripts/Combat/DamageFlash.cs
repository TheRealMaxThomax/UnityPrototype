using System.Collections;
using UnityEngine;

// Feel-only: red body tint on the victim's SpriteRenderer when Health.Damaged fires.
// Never writes gameplay truth. Overlapping hits restart the flash timer.
// Body may live on a Visual child (SpriteHop convention) — auto-find skips Shadow / BlobShadow.
// (Hit-spark overlay FX stay white — different system.)
[RequireComponent(typeof(Health))]
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    // Matches Rat/Stone/Player Inspector — palette HP-missing red #8c322a.
    [SerializeField] private Color flashColor = new Color(0.549f, 0.196f, 0.165f, 1f);
    [SerializeField] private float flashDuration = 0.08f;

    public float FlashDuration => flashDuration;
    public Color FlashColor => flashColor;

    private Health health;
    private Color originalColor;
    private Coroutine flashRoutine;
    // DeathFeel holds the kill tint through squash/fade — don't restore mid-death.
    private bool holdFlash;

    private void Awake()
    {
        health = GetComponent<Health>();
        ResolveTargetRenderer();

        if (targetRenderer == null)
        {
            Debug.LogWarning(
                $"DamageFlash on '{name}' has no body SpriteRenderer — add one on this GameObject " +
                "or a Visual child (not Shadow), or assign Target Renderer in the Inspector.",
                this);
            return;
        }

        originalColor = targetRenderer.color;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += HandleDamaged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= HandleDamaged;
        }

        StopFlashAndRestore();
    }

    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        if (holdFlash || targetRenderer == null || flashDuration <= 0f) return;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    // Keep the flash tint on (no restore). Used by DeathFeel for the corpse beat.
    public void HoldFlash()
    {
        if (targetRenderer == null) return;

        holdFlash = true;
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        targetRenderer.color = flashColor;
    }

    private IEnumerator FlashRoutine()
    {
        targetRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        if (!holdFlash)
        {
            targetRenderer.color = originalColor;
        }

        flashRoutine = null;
    }

    private void StopFlashAndRestore()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (!holdFlash && targetRenderer != null)
        {
            targetRenderer.color = originalColor;
        }
    }

    private void ResolveTargetRenderer()
    {
        // Old Inspector refs can still point at Shadow after the Visual-child move — reject those.
        if (targetRenderer != null && IsShadowObject(targetRenderer.gameObject))
        {
            Debug.LogWarning(
                $"DamageFlash on '{name}' had Target Renderer pointing at '{targetRenderer.gameObject.name}' " +
                "(shadow) — rebinding to the body Visual so the flash tints the character, not the blob.",
                this);
            targetRenderer = null;
        }

        if (targetRenderer != null) return;

        targetRenderer = GetComponent<SpriteRenderer>();
        if (targetRenderer != null && IsShadowObject(targetRenderer.gameObject))
        {
            targetRenderer = null;
        }

        if (targetRenderer != null) return;

        targetRenderer = FindBodyRenderer();
    }

    private SpriteRenderer FindBodyRenderer()
    {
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
