using UnityEngine;
using UnityEngine.Rendering;

// Feel-only: reads ActorElevation and switches Sorting Layer so low actors tuck behind
// Foreground cliff faces and high actors draw over them. Never writes elevation truth.
// Body and blob shadow use separate layer lists (Shadows sits under Characters; Shadows_High
// sits under Characters_High / above Foreground).
[RequireComponent(typeof(ActorElevation))]
public class ElevationSortFeel : MonoBehaviour
{
    [Tooltip("Sorting layer name per elevation index (0 = low). v1: Characters, Characters_High.")]
    [SerializeField] private string[] sortingLayersByElevation = { "Characters", "Characters_High" };

    [Tooltip("Shadow sorting layer per elevation. v1: Shadows, Shadows_High.")]
    [SerializeField] private string[] shadowSortingLayersByElevation = { "Shadows", "Shadows_High" };

    [Tooltip("Body SpriteRenderer (Visual child). Auto-finds if empty — skips Shadow.")]
    [SerializeField] private SpriteRenderer bodyRenderer;

    [Tooltip("Blob shadow SpriteRenderer. Auto-finds Shadow / BlobShadow child if empty.")]
    [SerializeField] private SpriteRenderer shadowRenderer;

    [Tooltip("Optional Sorting Group (SortAnchor). When set, body layer is applied here so children follow.")]
    [SerializeField] private SortingGroup sortingGroup;

    private ActorElevation actorElevation;

    private void Awake()
    {
        actorElevation = GetComponent<ActorElevation>();
        ResolveRenderers();

        if (bodyRenderer == null && sortingGroup == null)
        {
            Debug.LogWarning(
                $"ElevationSortFeel on '{name}' has no body SpriteRenderer or Sorting Group — " +
                "assign Body Renderer (Visual) or add a SortAnchor Sorting Group.",
                this);
        }
    }

    private void OnEnable()
    {
        if (actorElevation != null)
        {
            actorElevation.ElevationChanged += HandleElevationChanged;
            ApplySorting(actorElevation.CurrentElevation);
        }
    }

    private void OnDisable()
    {
        if (actorElevation != null)
        {
            actorElevation.ElevationChanged -= HandleElevationChanged;
        }
    }

    private void HandleElevationChanged(int elevation)
    {
        ApplySorting(elevation);
    }

    private void ApplySorting(int elevation)
    {
        ApplyLayerList(sortingLayersByElevation, elevation, applyBody: true, applyShadow: false);
        ApplyLayerList(shadowSortingLayersByElevation, elevation, applyBody: false, applyShadow: true);
    }

    private void ApplyLayerList(string[] layersByElevation, int elevation, bool applyBody, bool applyShadow)
    {
        if (layersByElevation == null || layersByElevation.Length == 0) return;

        int index = Mathf.Clamp(elevation, 0, layersByElevation.Length - 1);
        string layerName = layersByElevation[index];
        if (string.IsNullOrWhiteSpace(layerName)) return;

        if (!SortingLayerExists(layerName))
        {
            Debug.LogWarning(
                $"ElevationSortFeel on '{name}' can't find Sorting Layer '{layerName}' " +
                $"(elevation {elevation}) — add it in Tags and Layers.",
                this);
            return;
        }

        int layerId = SortingLayer.NameToID(layerName);

        if (applyBody)
        {
            if (sortingGroup != null)
            {
                sortingGroup.sortingLayerID = layerId;
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.sortingLayerID = layerId;
            }
        }

        if (applyShadow && shadowRenderer != null)
        {
            shadowRenderer.sortingLayerID = layerId;
        }
    }

    private void ResolveRenderers()
    {
        if (sortingGroup == null)
        {
            sortingGroup = GetComponentInChildren<SortingGroup>(true);
        }

        if (bodyRenderer != null && IsShadowObject(bodyRenderer.gameObject))
        {
            Debug.LogWarning(
                $"ElevationSortFeel on '{name}' had Body Renderer pointing at a shadow — rebinding to Visual.",
                this);
            bodyRenderer = null;
        }

        if (bodyRenderer == null)
        {
            bodyRenderer = GetComponent<SpriteRenderer>();
            if (bodyRenderer != null && IsShadowObject(bodyRenderer.gameObject))
            {
                bodyRenderer = null;
            }
        }

        if (bodyRenderer == null)
        {
            foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (IsShadowObject(renderer.gameObject)) continue;
                bodyRenderer = renderer;
                break;
            }
        }

        if (shadowRenderer != null && !IsShadowObject(shadowRenderer.gameObject))
        {
            Debug.LogWarning(
                $"ElevationSortFeel on '{name}' had Shadow Renderer pointing at a non-shadow — clearing.",
                this);
            shadowRenderer = null;
        }

        if (shadowRenderer == null)
        {
            foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (!IsShadowObject(renderer.gameObject)) continue;
                shadowRenderer = renderer;
                break;
            }
        }
    }

    private static bool SortingLayerExists(string layerName)
    {
        foreach (SortingLayer layer in SortingLayer.layers)
        {
            if (layer.name == layerName) return true;
        }

        return false;
    }

    private static bool IsShadowObject(GameObject go)
    {
        return go != null && (go.name == "Shadow" || go.name == "BlobShadow");
    }
}
