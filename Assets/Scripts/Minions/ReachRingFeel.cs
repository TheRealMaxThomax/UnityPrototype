using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Feel-only: draws the Reach circle as pixel-art sprites around the player.
//  - Ring line: one crisp hand-drawn sprite per Reach radius step (5 -> 9), picked from "Ring Steps".
//    Drawn at 16 PPU, Pivot = Center, scale 1, so the drawn rim lands exactly on MinionCommandCircle.Radius.
//  - Glow (optional): one soft sprite behind the line, scaled to the current radius. Invisible when idle.
// Out of combat = faded white line. In combat (any minion Attacking OR any enemy Chase/Attacking) =
// white line + white glow, smoothly blended (never a snap). GDD §11 Command Circle rule 10.
// Out of combat the ring line also fades fully out while the cursor is inside Reach and fades back in when
// the cursor leaves (cursorVisibility). In combat the cursor is ignored.
// Sorting: one layer (AmbientFX) = drawn over the whole world AND over actors. A sorting layer can't be
// "over cliffs but under actors" (Foreground sits above Characters); the real fix is Sprite Mask holes.
// Reads MinionCommandCircle + MinionController + EnemyCombat state; never writes gameplay truth.
// Denied-flash wedge + upgrade shockwave are deferred (separate milestone).
public class ReachRingFeel : MonoBehaviour
{
    [Serializable]
    private struct RingStep
    {
        [Tooltip("Reach radius (world units) this sprite was drawn for. Sprite canvas = radius x 2 x 16 px.")]
        public float radius;
        public Sprite ringSprite;
    }

    [SerializeField] private MinionCommandCircle circle;

    [Header("Renderers")]
    [Tooltip("SpriteRenderer for the crisp ring line. Empty = the one on this GameObject.")]
    [SerializeField] private SpriteRenderer ringRenderer;
    [Tooltip("Optional SpriteRenderer for the soft glow behind the line. Empty = no glow.")]
    [SerializeField] private SpriteRenderer glowRenderer;

    [Header("Art")]
    [Tooltip("One entry per Reach radius step (5, 6, 7, 8, 9). The closest radius to the live Reach is used.")]
    [SerializeField] private RingStep[] ringSteps;
    [Tooltip("Soft glow sprite (reused for every radius; scaled to fit).")]
    [SerializeField] private Sprite glowSprite;
    [Tooltip("The Reach radius the glow sprite was drawn for. Glow scale = live radius / this.")]
    [SerializeField] private float glowReferenceRadius = 5f;

    [Header("Colours")]
    // Faded white while idle.
    [SerializeField] private Color idleColor = new Color(1f, 1f, 1f, 0.25f);
    // White (hero/essence register — COLOUR_PALETTE.md) while any minion is fighting.
    [SerializeField] private Color combatColor = new Color(1f, 1f, 1f, 1f);
    // Glow colour at full combat blend (alpha = peak glow strength). Alpha is 0 when idle.
    [SerializeField] private Color glowCombatColor = new Color(1f, 1f, 1f, 0.6f);
    [Tooltip("How fast the idle <-> combat blend moves (per second). Lower = slower fade.")]
    [SerializeField] private float blendSpeed = 6f;

    [Header("Cursor Fade")]
    [Tooltip("Camera used only to turn the mouse into world space for the inside/outside check. Empty = MainCamera.")]
    [SerializeField] private Camera targetCamera;
    [Tooltip("Out of combat, the ring line fades fully out while the cursor is inside Reach and fades back in " +
             "when the cursor leaves. Higher = quicker fade (1 = about one second).")]
    [SerializeField] private float cursorFadeSpeed = 5f;

    [Header("Sorting")]
    [Tooltip("AmbientFX = drawn over the whole world (floors, walls, cliffs) and over every actor.")]
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [Tooltip("-1 = just under the ambient motes. Glow sits one below the line.")]
    [SerializeField] private int sortingOrder = -1;

    private const float CombatPollInterval = 0.25f;
    private const float RadiusMatchTolerance = 0.01f;

    private float appliedRadius = -1f;
    private float combatBlend;
    // Starts hidden (not 1) so a fresh scene never draws the ring before we know where the cursor is.
    private float cursorVisibility;
    private bool inCombat;
    private float nextCombatPollTime;
    private bool initialized;
    // Frames to wait before trusting the cursor check. On arrival through a scene door the Player is moved in
    // SceneSpawnPoint.Start and the camera only catches up in LateUpdate, so the first Update's mouse -> world
    // conversion still uses the OLD camera position and wrongly says "outside Reach" (a one-frame ring flash).
    private int warmupFramesLeft = 2;

    private void Awake()
    {
        if (circle == null)
        {
            circle = GetComponentInParent<MinionCommandCircle>();
        }

        if (circle == null)
        {
            circle = FindFirstObjectByType<MinionCommandCircle>();
        }

        if (circle == null)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}' found no MinionCommandCircle — add it to the Player " +
                "(or assign the Circle slot). The ring won't draw until it exists.", this);
            enabled = false;
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}' found no camera — assign the Target Camera slot or tag a " +
                "camera MainCamera. The ring just stays visible (no hide-when-cursor-inside) until it exists.", this);
        }

        if (ringRenderer == null)
        {
            ringRenderer = GetComponent<SpriteRenderer>();
        }

        if (ringRenderer == null)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}' has no Ring Renderer — add a SpriteRenderer to this " +
                "GameObject (or assign the Ring Renderer slot). The ring won't draw until it exists.", this);
            enabled = false;
            return;
        }

        if (ringSteps == null || ringSteps.Length == 0)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}' has no Ring Steps — add one entry per Reach radius " +
                "(radius + ring sprite). The ring is invisible until at least one is set.", this);
        }

        if (glowRenderer != null)
        {
            glowRenderer.sprite = glowSprite;

            if (glowSprite == null)
            {
                Debug.LogWarning($"ReachRingFeel on '{name}' has a Glow Renderer but no Glow Sprite — " +
                    "assign the soft glow sprite or the glow stays empty.", this);
            }
        }

        ringRenderer.sortingLayerName = sortingLayerName;
        ringRenderer.sortingOrder = sortingOrder;

        if (glowRenderer != null)
        {
            glowRenderer.sortingLayerName = sortingLayerName;
            glowRenderer.sortingOrder = sortingOrder - 1;
        }

        // Fully transparent before the first frame is ever drawn (the Editor colour is opaque white).
        HideRenderers();
    }

    private void HideRenderers()
    {
        Color ringClear = ringRenderer.color;
        ringClear.a = 0f;
        ringRenderer.color = ringClear;

        if (glowRenderer != null)
        {
            Color glowClear = glowRenderer.color;
            glowClear.a = 0f;
            glowRenderer.color = glowClear;
        }
    }

    private void Update()
    {
        if (!Mathf.Approximately(appliedRadius, circle.Radius))
        {
            ApplyRadius(circle.Radius);
        }

        if (Time.time >= nextCombatPollTime)
        {
            nextCombatPollTime = Time.time + CombatPollInterval;
            inCombat = AnyCombatActive();
        }

        // Warm-up: stay invisible while the Player / camera settle after a scene load (see warmupFramesLeft).
        if (warmupFramesLeft > 0)
        {
            warmupFramesLeft--;
            return;
        }

        float target = inCombat ? 1f : 0f;

        // Out of combat: hide the ring while the cursor is inside Reach (player doesn't need the reminder),
        // show it when the cursor is outside. In combat: always visible, cursor ignored.
        float visibilityTarget = (inCombat || !IsCursorInsideReach()) ? 1f : 0f;

        if (!initialized)
        {
            // First trustworthy frame: start the combat colour in its correct state; the ring itself then
            // eases in from hidden (or simply stays hidden if the cursor is inside Reach).
            combatBlend = target;
            initialized = true;
        }
        else
        {
            combatBlend = Mathf.MoveTowards(combatBlend, target, blendSpeed * Time.deltaTime);
        }

        cursorVisibility = Mathf.MoveTowards(cursorVisibility, visibilityTarget, cursorFadeSpeed * Time.deltaTime);

        Color ringColor = Color.Lerp(idleColor, combatColor, combatBlend);
        ringColor.a *= cursorVisibility;
        ringRenderer.color = ringColor;

        if (glowRenderer != null)
        {
            Color glow = glowCombatColor;
            glow.a *= combatBlend;
            glowRenderer.color = glow;
        }
    }

    // Same mouse -> world conversion as ReachCursorFeel. No mouse/camera = treated as outside (ring stays visible).
    private bool IsCursorInsideReach()
    {
        if (Mouse.current == null || targetCamera == null) return false;

        Vector2 world = targetCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        return circle.IsWithinReach(world);
    }

    // Runs once at start and again whenever Reach grows (upgrade): swap the ring sprite for the new
    // radius step and rescale the glow.
    private void ApplyRadius(float radius)
    {
        appliedRadius = radius;
        ringRenderer.sprite = FindRingSprite(radius);

        if (glowRenderer != null)
        {
            float scale = glowReferenceRadius > 0.01f ? radius / glowReferenceRadius : 1f;
            glowRenderer.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private Sprite FindRingSprite(float radius)
    {
        if (ringSteps == null || ringSteps.Length == 0) return null;

        Sprite best = null;
        float bestDiff = float.MaxValue;
        foreach (RingStep step in ringSteps)
        {
            if (step.ringSprite == null) continue;

            float diff = Mathf.Abs(step.radius - radius);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = step.ringSprite;
            }
        }

        if (best != null && bestDiff > RadiusMatchTolerance)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}': no Ring Step matches Reach radius {radius} — using the " +
                $"closest one (off by {bestDiff:0.##}). The drawn ring won't match the real Reach until a step " +
                "with this radius is added.", this);
        }

        return best;
    }

    // "A fight is on": any minion committed to a target, OR any enemy chasing/attacking.
    // Tracks the whole fight (enemy aggro + minion engagement) instead of one minion's state flicker.
    private static bool AnyCombatActive()
    {
        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            if (minion.CurrentState == MinionController.MinionState.Attacking) return true;
        }

        foreach (EnemyCombat enemy in FindObjectsByType<EnemyCombat>(FindObjectsSortMode.None))
        {
            if (enemy.CurrentState != EnemyCombat.CombatState.Idle) return true;
        }

        return false;
    }
}

