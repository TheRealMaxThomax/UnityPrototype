using System.Collections;
using UnityEngine;

// Feel-only: white (or tinted) flash on the victim's SpriteRenderer when Health.Damaged fires.
// Never writes gameplay truth. Overlapping hits restart the flash timer.
[RequireComponent(typeof(Health))]
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.08f;

    private Health health;
    private Color originalColor;
    private Coroutine flashRoutine;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetRenderer == null)
        {
            Debug.LogWarning(
                $"DamageFlash on '{name}' has no SpriteRenderer — add one on this GameObject " +
                "or assign Target Renderer in the Inspector.",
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
        if (targetRenderer == null || flashDuration <= 0f) return;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        targetRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        targetRenderer.color = originalColor;
        flashRoutine = null;
    }

    private void StopFlashAndRestore()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (targetRenderer != null)
        {
            targetRenderer.color = originalColor;
        }
    }
}
