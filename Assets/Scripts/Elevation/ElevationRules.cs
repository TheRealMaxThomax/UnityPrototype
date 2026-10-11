using System.Collections.Generic;
using UnityEngine;

// Shared elevation queries for combat/aggro (v2). Gameplay orchestrators use this; feel scripts read ActorElevation directly.
public static class ElevationRules
{
    private static readonly HashSet<GameObject> WarnedMissingElevation = new HashSet<GameObject>();

    public static int GetElevation(GameObject go)
    {
        if (go == null) return 0;

        ActorElevation actorElevation = go.GetComponent<ActorElevation>();
        if (actorElevation == null)
        {
            actorElevation = go.GetComponentInParent<ActorElevation>();
        }

        if (actorElevation == null)
        {
            actorElevation = go.GetComponentInChildren<ActorElevation>();
        }

        if (actorElevation != null)
        {
            return actorElevation.CurrentElevation;
        }

        WarnMissingElevationOnce(go);
        return 0;
    }

    public static int GetElevation(Component component)
    {
        return component == null ? 0 : GetElevation(component.gameObject);
    }

    public static bool SameElevation(GameObject a, GameObject b)
    {
        return GetElevation(a) == GetElevation(b);
    }

    public static bool SameElevation(Component a, Component b)
    {
        if (a == null || b == null) return false;
        return GetElevation(a) == GetElevation(b);
    }

    private static void WarnMissingElevationOnce(GameObject go)
    {
        if (WarnedMissingElevation.Contains(go)) return;

        WarnedMissingElevation.Add(go);
        Debug.LogWarning(
            $"ElevationRules: '{go.name}' has no ActorElevation — treating as elevation 0 for combat. " +
            "Add ActorElevation on fighters that use height.",
            go);
    }
}
