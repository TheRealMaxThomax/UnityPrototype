using UnityEngine;

// Orchestrator: the Reach circle (leash). Owns the radius as gameplay truth and answers
// "is this point inside Reach?" / "where is the nearest allowed point?" for everyone else.
// Centre = this transform's position (mount on the Player; Player pivot = feet).
// Horizontal only — elevation stays with ElevationRules (GDD §11 Command Circle rule 9).
// Passive: no input layer, no feel plumbing (ReachRingFeel / ReachCursorFeel read this).
public class MinionCommandCircle : MonoBehaviour
{
    [Tooltip("Reach radius in world units (1 tile = 1 unit). Placeholder — tune in playtest. " +
             "The future Reach upgrade will grow this.")]
    [SerializeField] private float radius = 6f;

    [Tooltip("Command destinations are clamped this far INSIDE the rim, so a minion that stops " +
             "a little short/long of its spot doesn't end up technically outside Reach. " +
             "Keep this larger than the minions' Command Stop Distance.")]
    [SerializeField] private float rimInset = 0.5f;

    public float Radius => radius;
    public Vector2 Center => transform.position;

    public bool IsWithinReach(Vector2 worldPosition)
    {
        return (worldPosition - Center).sqrMagnitude <= radius * radius;
    }

    // Click beyond the rim becomes the point on the rim along player -> click.
    // Inside Reach: returned unchanged.
    public Vector2 ClampToReach(Vector2 worldPosition)
    {
        if (IsWithinReach(worldPosition)) return worldPosition;

        Vector2 center = Center;
        Vector2 direction = (worldPosition - center).normalized;
        float clampedRadius = Mathf.Max(0f, radius - rimInset);
        return center + direction * clampedRadius;
    }
}
