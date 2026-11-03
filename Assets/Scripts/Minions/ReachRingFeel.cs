using System;
using UnityEngine;

// Feel-only: draws the Reach circle as pixel-art sprites around the player.
//  - Ring line: one crisp hand-drawn sprite per Reach radius step (5 -> 9), picked from "Ring Steps".
//    Drawn at 16 PPU, Pivot = Center, scale 1, so the drawn rim lands exactly on MinionCommandCircle.Radius.
//  - Glow (optional): one soft sprite behind the line, scaled to the current radius. Invisible when idle.
// Out of combat = faded white line. In combat (any minion Attacking) = hero purple line + purple glow,
// smoothly blended (never a snap). GDD §11 Command Circle rule 10.
// Reads MinionCommandCircle + MinionController state; never writes gameplay truth.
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
    // Hero purple #884dff (COLOUR_PALETTE.md) while any minion is fighting.
    [SerializeField] private Color combatColor = new Color(0.533f, 0.302f, 1f, 1f);
    // Glow colour at full combat blend (alpha = peak glow strength). Alpha is 0 when idle.
    [SerializeField] private Color glowCombatColor = new Color(0.533f, 0.302f, 1f, 0.6f);
    [Tooltip("How fast the idle <-> combat blend moves (per second). Lower = slower fade.")]
    [SerializeField] private float blendSpeed = 6f;

    [Header("Sorting")]
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [SerializeField] private int sortingOrder = 0;

    private const float CombatPollInterval = 0.25f;
    private const float RadiusMatchTolerance = 0.01f;

    private float appliedRadius = -1f;
    private float combatBlend;
    private bool inCombat;
    private float nextCombatPollTime;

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

        ringRenderer.sortingLayerName = sortingLayerName;
        ringRenderer.sortingOrder = sortingOrder;

        if (glowRenderer != null)
        {
            glowRenderer.sprite = glowSprite;
            glowRenderer.sortingLayerName = sortingLayerName;
            glowRenderer.sortingOrder = sortingOrder - 1;

            if (glowSprite == null)
            {
                Debug.LogWarning($"ReachRingFeel on '{name}' has a Glow Renderer but no Glow Sprite — " +
                    "assign the soft glow sprite or the glow stays empty.", this);
            }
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
            inCombat = AnyMinionFighting();
        }

        float target = inCombat ? 1f : 0f;
        combatBlend = Mathf.MoveTowards(combatBlend, target, blendSpeed * Time.deltaTime);

        ringRenderer.color = Color.Lerp(idleColor, combatColor, combatBlend);

        if (glowRenderer != null)
        {
            Color glow = glowCombatColor;
            glow.a *= combatBlend;
            glowRenderer.color = glow;
        }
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

    private static bool AnyMinionFighting()
    {
        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            if (minion.CurrentState == MinionController.MinionState.Attacking) return true;
        }

        return false;
    }
}

