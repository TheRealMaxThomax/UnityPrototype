using UnityEngine;

// Feel-only: draws the Reach circle as a LineRenderer ring around the player.
// Thin/faint when idle, thicker/brighter while any minion is fighting (GDD §11 Command Circle rule 10).
// Reads MinionCommandCircle + MinionController state; never writes gameplay truth.
// Basic placeholder visual — swap for ring art later (logic stays). Denied-flash / upgrade
// shockwave are deferred polish.
[RequireComponent(typeof(LineRenderer))]
public class ReachRingFeel : MonoBehaviour
{
    [SerializeField] private MinionCommandCircle circle;
    [SerializeField] private int segments = 64;
    [Tooltip("Width in world units. 0.0625 = 1 pixel at 16 PPU.")]
    [SerializeField] private float idleWidth = 0.0625f;
    [SerializeField] private float combatWidth = 0.125f;
    // Hero purple #884dff at low / higher alpha (COLOUR_PALETTE.md) — placeholder, retune with art.
    [SerializeField] private Color idleColor = new Color(0.533f, 0.302f, 1f, 0.25f);
    [SerializeField] private Color combatColor = new Color(0.533f, 0.302f, 1f, 0.7f);
    [SerializeField] private float blendSpeed = 6f;
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [SerializeField] private int sortingOrder = 0;

    private const float CombatPollInterval = 0.25f;

    private LineRenderer line;
    private float drawnRadius = -1f;
    private float combatBlend;
    private bool inCombat;
    private float nextCombatPollTime;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();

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

        line.loop = true;
        line.useWorldSpace = false;
        line.sortingLayerName = sortingLayerName;
        line.sortingOrder = sortingOrder;

        if (line.sharedMaterial == null)
        {
            Debug.LogWarning($"ReachRingFeel on '{name}': the LineRenderer has no Material — assign " +
                "Sprites-Default (Materials > Element 0) or the ring renders pink.", this);
        }
    }

    private void Update()
    {
        if (!Mathf.Approximately(drawnRadius, circle.Radius))
        {
            RebuildRing(circle.Radius);
        }

        if (Time.time >= nextCombatPollTime)
        {
            nextCombatPollTime = Time.time + CombatPollInterval;
            inCombat = AnyMinionFighting();
        }

        float target = inCombat ? 1f : 0f;
        combatBlend = Mathf.MoveTowards(combatBlend, target, blendSpeed * Time.deltaTime);

        Color color = Color.Lerp(idleColor, combatColor, combatBlend);
        float width = Mathf.Lerp(idleWidth, combatWidth, combatBlend);
        line.startColor = color;
        line.endColor = color;
        line.startWidth = width;
        line.endWidth = width;
    }

    private void RebuildRing(float radius)
    {
        drawnRadius = radius;
        int count = Mathf.Max(8, segments);
        line.positionCount = count;
        for (int i = 0; i < count; i++)
        {
            float angle = (i / (float)count) * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
        }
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
