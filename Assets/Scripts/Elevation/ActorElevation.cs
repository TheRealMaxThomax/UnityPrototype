using System;
using System.Collections.Generic;
using UnityEngine;

// Orchestrator: discrete elevation truth for one actor (0 = low ground, 1 = up stairs, …).
// Zones / spawn write here. Switches this GameObject's physics layer so CliffLow / CliffHigh
// can both stay enabled (per-actor; v2-ready). Sorting lives on ElevationSortFeel.
// While inside one or more ElevationZones, elev = highest among those zones (fixes stair backtrack).
public class ActorElevation : MonoBehaviour
{
    [SerializeField] private int initialElevation = 0;

    [Tooltip("Physics layer name per elevation index (0 = low). Player v1: Player, PlayerHigh.")]
    [SerializeField] private string[] physicsLayersByElevation = { "Player", "PlayerHigh" };

    public int CurrentElevation { get; private set; }

    public event Action<int> ElevationChanged;

    // Per-zone overlap counts (actor may have more than one collider).
    private readonly Dictionary<ElevationZone, int> overlappingZones = new Dictionary<ElevationZone, int>();

    private void Awake()
    {
        CurrentElevation = Mathf.Max(0, initialElevation);
        ApplyPhysicsLayer(CurrentElevation);
    }

    private void Start()
    {
        // Feel scripts subscribe in OnEnable — push once so sorting matches spawn elev.
        ElevationChanged?.Invoke(CurrentElevation);
    }

    // Forced writers (spawn, later teleporters). Zones use NotifyZoneEntered/Exited instead.
    public void SetElevation(int elevation)
    {
        ApplyElevation(Mathf.Max(0, elevation));
    }

    public void NotifyZoneEntered(ElevationZone zone)
    {
        if (zone == null) return;

        overlappingZones.TryGetValue(zone, out int count);
        overlappingZones[zone] = count + 1;
        ResolveFromOverlappingZones();
    }

    public void NotifyZoneExited(ElevationZone zone)
    {
        if (zone == null) return;
        if (!overlappingZones.TryGetValue(zone, out int count)) return;

        count--;
        if (count <= 0)
        {
            overlappingZones.Remove(zone);
        }
        else
        {
            overlappingZones[zone] = count;
        }

        ResolveFromOverlappingZones();
    }

    private void ResolveFromOverlappingZones()
    {
        if (overlappingZones.Count == 0)
        {
            // Left every zone — keep last elevation (e.g. finished climbing onto the lip).
            return;
        }

        int highest = 0;
        foreach (ElevationZone zone in overlappingZones.Keys)
        {
            if (zone != null && zone.Elevation > highest)
            {
                highest = zone.Elevation;
            }
        }

        ApplyElevation(highest);
    }

    private void ApplyElevation(int elevation)
    {
        if (elevation == CurrentElevation) return;

        CurrentElevation = elevation;
        ApplyPhysicsLayer(CurrentElevation);
        ElevationChanged?.Invoke(CurrentElevation);
    }

    private void ApplyPhysicsLayer(int elevation)
    {
        if (physicsLayersByElevation == null || physicsLayersByElevation.Length == 0)
        {
            Debug.LogWarning(
                $"ActorElevation on '{name}' has no Physics Layers By Elevation — cliff collision won't follow height.",
                this);
            return;
        }

        int index = Mathf.Min(elevation, physicsLayersByElevation.Length - 1);
        string layerName = physicsLayersByElevation[index];
        if (string.IsNullOrWhiteSpace(layerName))
        {
            Debug.LogWarning(
                $"ActorElevation on '{name}' has a blank physics layer for elevation {elevation}.",
                this);
            return;
        }

        int layer = LayerMask.NameToLayer(layerName);
        if (layer < 0)
        {
            Debug.LogWarning(
                $"ActorElevation on '{name}' can't find physics layer '{layerName}' " +
                $"(elevation {elevation}) — add it in Project Settings → Tags and Layers.",
                this);
            return;
        }

        gameObject.layer = layer;
    }
}
