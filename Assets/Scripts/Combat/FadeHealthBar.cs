using UnityEngine;
using UnityEngine.UI;

// Feel-only: world-space mini HP bar via World Space Canvas + UI Image fillAmount
// (avoids SpriteRenderer scale jitter under Pixel Perfect). Lives on MiniHealthBar under
// an actor with Health. Green fill left→right; red background. Hidden until damage,
// or forced visible while HealthBarReveal is held (hold Left Shift).
public class FadeHealthBar : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Image fillImage;
    [SerializeField] private float hideAfterSeconds = 3f;
    [Tooltip("World units from feet (parent) to canvas top. 18px @ PPU 16 → 1.125.")]
    [SerializeField] private float anchorHeight = 1.125f;
    [SerializeField] private float heightPadding = 0.12f;
    [Tooltip("World-space canvas sorting per elevation (matches ElevationSortFeel).")]
    [SerializeField] private string[] sortingLayersByElevation = { "Characters", "Characters_High" };
    [SerializeField] private int sortingOrder = 10;

    private Health health;
    private ActorElevation actorElevation;
    private Canvas canvas;
    private float hideTimer;
    private bool isVisible;

    // Matches Docs/COLOUR_PALETTE.md HP swatches (also set on the Images in the prefab).
    public static readonly Color HealthyColor = new Color(0x40 / 255f, 0x80 / 255f, 0x60 / 255f, 1f); // #408060
    public static readonly Color MissingColor = new Color(0x8c / 255f, 0x32 / 255f, 0x2a / 255f, 1f); // #8c322a

    private void Awake()
    {
        health = GetComponentInParent<Health>();
        actorElevation = GetComponentInParent<ActorElevation>();
        canvas = GetComponent<Canvas>();

        if (health == null)
        {
            Debug.LogWarning(
                $"FadeHealthBar on '{name}' found no Health on a parent — add Health to the " +
                "character this bar is under.",
                this);
        }

        if (background == null || fillImage == null)
        {
            Debug.LogWarning(
                $"FadeHealthBar on '{name}' needs Background and Fill Image assigned — " +
                "drag those UI Images into the slots.",
                this);
        }
        else
        {
            background.color = MissingColor;
            fillImage.color = HealthyColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        ApplyAnchorPosition();
        ApplyCanvasSorting(actorElevation != null ? actorElevation.CurrentElevation : 0);
        SetVisible(false);
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += HandleDamaged;
            health.HealthChanged += HandleHealthChanged;
        }

        if (actorElevation != null)
        {
            actorElevation.ElevationChanged += HandleElevationChanged;
            ApplyCanvasSorting(actorElevation.CurrentElevation);
        }

        HealthBarReveal.Changed += RefreshVisibility;
        RefreshVisibility();
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= HandleDamaged;
            health.HealthChanged -= HandleHealthChanged;
        }

        if (actorElevation != null)
        {
            actorElevation.ElevationChanged -= HandleElevationChanged;
        }

        HealthBarReveal.Changed -= RefreshVisibility;
    }

    private void HandleElevationChanged(int elevation)
    {
        ApplyCanvasSorting(elevation);
    }

    private void ApplyCanvasSorting(int elevation)
    {
        if (canvas == null || sortingLayersByElevation == null || sortingLayersByElevation.Length == 0)
        {
            return;
        }

        int index = Mathf.Clamp(elevation, 0, sortingLayersByElevation.Length - 1);
        string layerName = sortingLayersByElevation[index];
        if (string.IsNullOrWhiteSpace(layerName))
        {
            return;
        }

        int layerId = SortingLayer.NameToID(layerName);
        if (layerId == 0 && layerName != "Default")
        {
            Debug.LogWarning(
                $"FadeHealthBar on '{name}' can't find Sorting Layer '{layerName}' (elevation {elevation}).",
                this);
            return;
        }

        canvas.overrideSorting = true;
        canvas.sortingLayerID = layerId;
        canvas.sortingOrder = sortingOrder;
    }

    private void LateUpdate()
    {
        // Pause the post-damage fade while reveal is held so releasing Shift doesn't
        // instantly hide a bar that was mid-timer.
        if (!HealthBarReveal.IsHeld && hideTimer > 0f)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f)
            {
                hideTimer = 0f;
                RefreshVisibility();
            }
        }
    }

    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        hideTimer = hideAfterSeconds;
        RefreshVisibility();
    }

    private void HandleHealthChanged(float current, float max)
    {
        if (!isVisible) return;
        UpdateFill();
    }

    private void RefreshVisibility()
    {
        bool show = HealthBarReveal.IsHeld || hideTimer > 0f;
        if (show)
        {
            UpdateFill();
        }

        SetVisible(show);
    }

    private void UpdateFill()
    {
        if (fillImage == null || health == null) return;

        fillImage.fillAmount = health.MaxHealth > 0f
            ? Mathf.Clamp01(health.CurrentHealth / health.MaxHealth)
            : 0f;
    }

    private void SetVisible(bool visible)
    {
        isVisible = visible;

        if (canvas != null)
        {
            canvas.enabled = visible;
        }
        else
        {
            if (background != null) background.enabled = visible;
            if (fillImage != null) fillImage.enabled = visible;
        }
    }

    // Fixed local offset above feet — no live sprite bounds (no walk bob).
    private void ApplyAnchorPosition()
    {
        transform.localPosition = new Vector3(0f, anchorHeight + heightPadding, 0f);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            ApplyAnchorPosition();
        }
    }
#endif
}
