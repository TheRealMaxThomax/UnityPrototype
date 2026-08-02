using UnityEngine;

// Gameplay: trigger volume that contributes an elevation while an actor overlaps it.
// ActorElevation uses the highest elevation among zones currently overlapping the actor.
// Stairs: low tread = 0, high tread = 1 (overlap OK — leaving high drops back to 0 if still in low).
[RequireComponent(typeof(Collider2D))]
public class ElevationZone : MonoBehaviour
{
    [SerializeField] private int elevation = 0;

    public int Elevation => elevation;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger)
        {
            Debug.LogWarning(
                $"ElevationZone on '{name}' needs Is Trigger checked on its Collider2D — " +
                "otherwise it won't detect actors.",
                this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ActorElevation actor = ResolveActor(other);
        if (actor == null) return;

        actor.NotifyZoneEntered(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ActorElevation actor = ResolveActor(other);
        if (actor == null) return;

        actor.NotifyZoneExited(this);
    }

    private static ActorElevation ResolveActor(Collider2D other)
    {
        if (other.attachedRigidbody != null)
        {
            return other.attachedRigidbody.GetComponent<ActorElevation>();
        }

        return other.GetComponentInParent<ActorElevation>();
    }
}
