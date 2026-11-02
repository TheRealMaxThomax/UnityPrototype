using UnityEngine;
using UnityEngine.InputSystem;

// Feel-only: a world-space cursor marker that follows the mouse.
//  - Outside Reach: dimmed (GDD §11 Command Circle rule 3 — "faded outside = can't command here").
//  - Inside Reach over a commandable enemy: swaps to the purple-glow hover sprite.
//  - Otherwise: the base cursor sprite.
// Snaps between states, no easing. Hover uses the same enemy mask as MinionCommandManager
// (copied from it when this script's mask is empty) so the cursor never disagrees with Target Lock.
// The transform sits on the mouse, so set the sprite pivot to the arrow tip.
// Reads MinionCommandCircle / MinionCommandManager only; never writes gameplay truth.
[RequireComponent(typeof(SpriteRenderer))]
public class ReachCursorFeel : MonoBehaviour
{
    [SerializeField] private MinionCommandCircle circle;
    [SerializeField] private Camera targetCamera;
    [Tooltip("Base cursor (cursor_basic_0). Empty = whatever Sprite the SpriteRenderer already has.")]
    [SerializeField] private Sprite defaultSprite;
    [Tooltip("Purple-glow cursor (cursor_basic_1) shown over a commandable enemy inside Reach.")]
    [SerializeField] private Sprite hoverSprite;
    [Tooltip("Enemies that count as hoverable. Leave empty to copy MinionCommandManager's Enemy Layer Mask.")]
    [SerializeField] private LayerMask enemyLayerMask;
    [Range(0f, 1f)] [SerializeField] private float insideAlpha = 1f;
    [Range(0f, 1f)] [SerializeField] private float outsideAlpha = 0.3f;
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [SerializeField] private int sortingOrder = 100;
    [Tooltip("Hide the OS cursor while this marker is active. Tick once the marker has real cursor art.")]
    [SerializeField] private bool hideSystemCursor = true;

    private SpriteRenderer marker;

    private void Awake()
    {
        marker = GetComponent<SpriteRenderer>();

        if (circle == null)
        {
            circle = FindFirstObjectByType<MinionCommandCircle>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (circle == null || targetCamera == null)
        {
            Debug.LogWarning($"ReachCursorFeel on '{name}' needs a MinionCommandCircle in the scene and a " +
                "MainCamera (or assign the slots). The cursor marker won't update until both exist.", this);
            enabled = false;
            return;
        }

        if (defaultSprite == null)
        {
            defaultSprite = marker.sprite;
        }

        if (hoverSprite == null)
        {
            Debug.LogWarning($"ReachCursorFeel on '{name}' has no Hover Sprite — assign cursor_basic_1. " +
                "The cursor won't glow over enemies until then.", this);
        }

        if (enemyLayerMask.value == 0)
        {
            MinionCommandManager manager = FindFirstObjectByType<MinionCommandManager>();
            if (manager != null)
            {
                enemyLayerMask = manager.EnemyLayerMask;
            }
        }

        if (enemyLayerMask.value == 0)
        {
            Debug.LogWarning($"ReachCursorFeel on '{name}' has no Enemy Layer Mask (and no MinionCommandManager " +
                "mask to copy) — the hover glow won't show.", this);
        }

        marker.sortingLayerName = sortingLayerName;
        marker.sortingOrder = sortingOrder;
    }

    private void OnEnable()
    {
        if (hideSystemCursor) Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }

    private void LateUpdate()
    {
        if (Mouse.current == null) return;

        Vector2 world = targetCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = new Vector3(world.x, world.y, 0f);

        bool inReach = circle.IsWithinReach(world);

        Sprite wanted = inReach && hoverSprite != null && IsHoveringCommandableEnemy(world)
            ? hoverSprite
            : defaultSprite;
        if (marker.sprite != wanted) marker.sprite = wanted;

        Color color = marker.color;
        color.a = inReach ? insideAlpha : outsideAlpha;
        marker.color = color;
    }

    // Same check as MinionCommandManager's Target Lock click, plus the Reach rule on the enemy itself.
    private bool IsHoveringCommandableEnemy(Vector2 world)
    {
        if (enemyLayerMask.value == 0) return false;

        Collider2D hit = Physics2D.OverlapPoint(world, enemyLayerMask);
        if (hit == null) return false;

        Health health = hit.GetComponent<Health>();
        return health != null && circle.IsWithinReach(health.transform.position);
    }
}
