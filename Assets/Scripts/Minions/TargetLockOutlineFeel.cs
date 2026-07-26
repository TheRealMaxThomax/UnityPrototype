using UnityEngine;

// Feel-only: white outline on the Target-Lock committed enemy (Alt on + click enemy).
// Reads MinionCommandManager.LockedTarget — never writes lock state.
// Reuses MinionReadyOutline material (different colour from minion-ready type tints).
// Refreshes sprite UV rect while locked so walk frames keep sheet-bleed clamp correct.
[RequireComponent(typeof(MinionCommandManager))]
public class TargetLockOutlineFeel : MonoBehaviour
{
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private Color outlineColor = Color.white;
    [SerializeField] private float outlineWidthPixels = 1f;

    private MinionCommandManager commandManager;
    private MaterialPropertyBlock propertyBlock;
    private SpriteRenderer outlinedRenderer;
    private Sprite lastSprite;
    private bool warnedMissingMaterial;

    private void Awake()
    {
        commandManager = GetComponent<MinionCommandManager>();
        propertyBlock = new MaterialPropertyBlock();

        if (outlineMaterial == null && !warnedMissingMaterial)
        {
            warnedMissingMaterial = true;
            Debug.LogWarning(
                $"TargetLockOutlineFeel on '{name}' has no Outline Material — assign " +
                "Assets/Art/Materials/MinionReadyOutline so locked enemies can show an outline.",
                this);
        }
    }

    private void OnEnable()
    {
        if (commandManager != null)
        {
            commandManager.LockedTargetChanged += HandleLockedTargetChanged;
        }

        RefreshOutline();
    }

    private void OnDisable()
    {
        if (commandManager != null)
        {
            commandManager.LockedTargetChanged -= HandleLockedTargetChanged;
        }

        ClearOutline();
    }

    private void LateUpdate()
    {
        if (outlinedRenderer == null) return;

        Sprite sprite = outlinedRenderer.sprite;
        if (sprite == lastSprite) return;

        lastSprite = sprite;
        SpriteOutlineUtil.WriteOutline(
            outlinedRenderer, propertyBlock, true, outlineColor, outlineWidthPixels);
    }

    private void HandleLockedTargetChanged()
    {
        RefreshOutline();
    }

    private void RefreshOutline()
    {
        ClearOutline();

        Health locked = commandManager != null ? commandManager.LockedTarget : null;
        if (locked == null || outlineMaterial == null) return;

        SpriteRenderer body = FindBodyRenderer(locked.gameObject);
        if (body == null)
        {
            Debug.LogWarning(
                $"TargetLockOutlineFeel: locked '{locked.name}' has no body SpriteRenderer " +
                "(Visual child) — can't show target-lock outline.",
                locked);
            return;
        }

        outlinedRenderer = body;
        outlinedRenderer.sharedMaterial = outlineMaterial;
        lastSprite = outlinedRenderer.sprite;
        SpriteOutlineUtil.WriteOutline(
            outlinedRenderer, propertyBlock, true, outlineColor, outlineWidthPixels);
    }

    private void ClearOutline()
    {
        if (outlinedRenderer != null)
        {
            SpriteOutlineUtil.WriteOutline(
                outlinedRenderer, propertyBlock, false, outlineColor, outlineWidthPixels);
            outlinedRenderer = null;
            lastSprite = null;
        }
    }

    private static SpriteRenderer FindBodyRenderer(GameObject root)
    {
        foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer == null) continue;
            string n = renderer.gameObject.name;
            if (n == "Shadow" || n == "BlobShadow" || n == "StunStars") continue;
            return renderer;
        }

        return null;
    }
}
