using UnityEngine;
using UnityEngine.Rendering;

// Feel-only: puts the Essence Phial on the same Sorting Layer the Player was on when they died, so the phial
// Y-sorts against the Player on that floor. Without this the phial always sits on "Characters", so when the
// Player is upstairs (body on "Characters_High", which draws above "Characters") they always cover it.
// Reads EssenceState.BloodstainElevation once when the phial spawns; never writes gameplay truth.
// Same layer lists as PropElevationSortFeel / ElevationSortFeel (index = elevation).
// It drives the Sorting Group on the phial's SortAnchor child (an empty object at the phial's feet holding
// Visual + Shadow), so the whole phial sorts by its FEET while the art keeps its Center pivot.
// Mount on the phial prefab root (beside EssenceBloodstain). The "E" prompt is NOT touched (it stays on AmbientFX).
public class EssenceBloodstainSortFeel : MonoBehaviour
{
    [Tooltip("Sorting Layer per elevation index (0 = low). Same list as the Player: Characters, Characters_High.")]
    [SerializeField] private string[] sortingLayersByElevation = { "Characters", "Characters_High" };

    [Tooltip("The Sorting Group on the SortAnchor child. Empty = finds the first Sorting Group under this object.")]
    [SerializeField] private SortingGroup sortingGroup;

    private void Awake()
    {
        if (sortingGroup == null)
        {
            sortingGroup = GetComponentInChildren<SortingGroup>(true);
        }

        if (sortingGroup == null)
        {
            Debug.LogWarning(
                $"EssenceBloodstainSortFeel on '{name}' found no Sorting Group — add a SortAnchor child at the " +
                "phial's feet with a Sorting Group, and put Visual under it (see COMPONENT_CHECKLIST.md). " +
                "Until then the phial keeps its prefab sorting.",
                this);
            return;
        }

        ApplyElevation(EssenceState.BloodstainElevation);
    }

    private void ApplyElevation(int elevation)
    {
        if (sortingLayersByElevation == null || sortingLayersByElevation.Length == 0) return;

        int index = Mathf.Clamp(elevation, 0, sortingLayersByElevation.Length - 1);
        string layerName = sortingLayersByElevation[index];
        if (string.IsNullOrWhiteSpace(layerName)) return;

        int layerId = SortingLayer.NameToID(layerName);
        if (!SortingLayer.IsValid(layerId))
        {
            Debug.LogWarning(
                $"EssenceBloodstainSortFeel on '{name}' can't find Sorting Layer '{layerName}' " +
                $"(elevation {elevation}) — add it in Tags and Layers.",
                this);
            return;
        }

        // Body and shadow are both inside the group, so they follow it (the shadow keeps its Order -1 inside).
        sortingGroup.sortingLayerID = layerId;
    }
}
