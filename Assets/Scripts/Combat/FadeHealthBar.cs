using UnityEngine;

// Feel-only: world-space mini HP bar. Lives on a MiniHealthBar prefab under an actor.
// Finds Health + body SpriteRenderer on the parent. Hidden until damage (renderers off —
// root stays active so it keeps listening). Green = remaining (left), red = missing (right).
// Hides after idle seconds — does not heal. Works on enemies and minions.
public class FadeHealthBar : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer fillRenderer;
    [SerializeField] private float hideAfterSeconds = 3f;
    [SerializeField] private float heightPadding = 0.12f;
    [SerializeField] private float fullWidth = 0.75f;

    private Health health;
    private SpriteRenderer bodyRenderer;
    private float hideTimer;
    private bool isVisible;
    private float fillHeight = 1f;

    private void Awake()
    {
        health = GetComponentInParent<Health>();
        bodyRenderer = null;

        // Parent body sprite — skip our own bar sprites.
        SpriteRenderer[] renderers = GetComponentsInParent<SpriteRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != background && renderers[i] != fillRenderer)
            {
                bodyRenderer = renderers[i];
                break;
            }
        }

        if (health == null)
        {
            Debug.LogWarning(
                $"FadeHealthBar on '{name}' found no Health on a parent — add a Health component " +
                "to the character (e.g. Rat / Stone) this bar is under.",
                this);
        }

        if (background == null || fillRenderer == null)
        {
            Debug.LogWarning(
                $"FadeHealthBar on '{name}' needs Background and Fill Renderer assigned — " +
                "drag those child Sprite Renderers into the slots.",
                this);
        }

        if (fillRenderer != null)
        {
            fillHeight = fillRenderer.transform.localScale.y;
        }

        SetRenderersEnabled(false);
        isVisible = false;
    }

    private void OnEnable()
    {
        if (health == null) return;

        health.Damaged += HandleDamaged;
        health.HealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        if (health == null) return;

        health.Damaged -= HandleDamaged;
        health.HealthChanged -= HandleHealthChanged;
    }

    private void LateUpdate()
    {
        if (!isVisible) return;

        PositionBarAboveSprite();

        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0f)
        {
            HideBar();
        }
    }

    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        ShowBar();
        UpdateFill();
        hideTimer = hideAfterSeconds;
    }

    private void HandleHealthChanged(float current, float max)
    {
        if (!isVisible) return;
        UpdateFill();
    }

    private void ShowBar()
    {
        if (!isVisible)
        {
            SetRenderersEnabled(true);
            isVisible = true;
        }

        PositionBarAboveSprite();
        UpdateFill();
    }

    private void HideBar()
    {
        SetRenderersEnabled(false);
        isVisible = false;
        hideTimer = 0f;
    }

    private void SetRenderersEnabled(bool enabled)
    {
        if (background != null)
        {
            background.enabled = enabled;
        }

        if (fillRenderer != null)
        {
            fillRenderer.enabled = enabled;
        }
    }

    private void UpdateFill()
    {
        if (fillRenderer == null || health == null) return;

        float ratio = health.MaxHealth > 0f
            ? Mathf.Clamp01(health.CurrentHealth / health.MaxHealth)
            : 0f;

        float width = fullWidth * ratio;
        Transform fill = fillRenderer.transform;
        fill.localScale = new Vector3(width, fillHeight, 1f);
        fill.localPosition = new Vector3(-fullWidth * 0.5f + width * 0.5f, fill.localPosition.y, 0f);
    }

    private void PositionBarAboveSprite()
    {
        float topY = bodyRenderer != null
            ? bodyRenderer.bounds.max.y
            : transform.parent != null ? transform.parent.position.y : transform.position.y;

        Vector3 position = transform.position;
        position.x = transform.parent != null ? transform.parent.position.x : position.x;
        position.y = topY + heightPadding;
        transform.position = position;
    }
}
