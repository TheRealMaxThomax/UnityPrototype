using UnityEngine;
using UnityEngine.InputSystem;

// Feel-only: maps the hardware cursor to the Reach state using Cursor.SetCursor. The OS draws the
// cursor directly, so there is no Canvas/Image to position, no Pixel Perfect Camera snapping, and no
// "mouse not current" rendering gap — the cursor is always exactly where the OS pointer is.
//  - Outside Reach: the pre-dimmed faded cursor. (Hardware cursors can't apply a partial alpha, so
//    the dimming is baked into the art.)
//  - Inside Reach over a commandable enemy: the purple-glow hover cursor.
//  - Inside Reach otherwise: the base cursor.
// Hover uses the same enemy mask as MinionCommandManager (copied from it when this script's mask is
// empty) so the cursor never disagrees with Target Lock.
// Reads MinionCommandCircle / MinionCommandManager only; never writes gameplay truth.
public class ReachCursorFeel : MonoBehaviour
{
    [Tooltip("Base hardware cursor (cursor_main_0). Must be imported as a Texture2D with Read/Write.")]
    [SerializeField] private Texture2D defaultCursor;
    [Tooltip("Purple-glow cursor (cursor_glow_0) over a commandable enemy inside Reach.")]
    [SerializeField] private Texture2D hoverCursor;
    [Tooltip("Dimmed cursor (cursor_faded_0) shown whenever the mouse is outside Reach. Same Read/Write + Cursor import as the others. Empty = base cursor is used instead.")]
    [SerializeField] private Texture2D fadedCursor;
    [Tooltip("Offset in px from the texture's top-left to the arrow tip. x right, y DOWN.")]
    [SerializeField] private Vector2 hotspot = new Vector2(2f, 2f);
    [SerializeField] private MinionCommandCircle circle;
    [Tooltip("Camera used only to convert the mouse into world space for the Reach/enemy checks.")]
    [SerializeField] private Camera targetCamera;
    [Tooltip("Enemies that count as hoverable. Leave empty to copy MinionCommandManager's Enemy Layer Mask.")]
    [SerializeField] private LayerMask enemyLayerMask;

    private Texture2D currentCursor;

    private void Awake()
    {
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
                "MainCamera (or assign the slots). The hover swap won't work until both exist.", this);
        }

        if (enemyLayerMask.value == 0)
        {
            MinionCommandManager manager = FindFirstObjectByType<MinionCommandManager>();
            if (manager != null)
            {
                enemyLayerMask = manager.EnemyLayerMask;
            }
        }
    }

    private void Start()
    {
        currentCursor = defaultCursor;
        SetCursor(defaultCursor);
    }

    private void OnDisable()
    {
        // Restore the OS default cursor when this object is disabled/destroyed.
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    // Poll the state and swap the hardware cursor only when it changes (cheap).
    private void Update()
    {
        if (defaultCursor == null) return;

        Texture2D desired = defaultCursor;

        if (Mouse.current != null && circle != null && targetCamera != null)
        {
            Vector2 world = targetCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            if (!circle.IsWithinReach(world))
            {
                if (fadedCursor != null) desired = fadedCursor;
            }
            else if (hoverCursor != null && IsHoveringCommandableEnemy(world))
            {
                desired = hoverCursor;
            }
        }

        if (desired != currentCursor)
        {
            currentCursor = desired;
            SetCursor(desired);
        }
    }

    private void SetCursor(Texture2D tex)
    {
        if (tex == null) return;
        Cursor.SetCursor(tex, hotspot, CursorMode.Auto);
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
