using UnityEngine;
using UnityEngine.Rendering;

// Feel-only: static props (long grass, etc.) that never change elevation at runtime but are painted on elev 0 vs 1.
// Y-sort only works within the same Sorting Layer; plateau props must use Characters_High like the player upstairs.
[RequireComponent(typeof(SpriteRenderer))]
public class PropElevationSortFeel : MonoBehaviour
{
    [Tooltip("0 = low plateau (Characters). 1 = high plateau (Characters_High). Must match where you painted this prop.")]
    [SerializeField] private int sortingElevation;

    [SerializeField] private string[] sortingLayersByElevation = { "Characters", "Characters_High" };

    [Tooltip("Optional; auto-finds SpriteRenderer on this object if empty.")]
    [SerializeField] private SpriteRenderer targetRenderer;

    private void Awake()
    {
        Apply();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            Apply();
        }
    }

    private void Apply()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetRenderer == null || sortingLayersByElevation == null || sortingLayersByElevation.Length == 0)
        {
            return;
        }

        int index = Mathf.Clamp(sortingElevation, 0, sortingLayersByElevation.Length - 1);
        string layerName = sortingLayersByElevation[index];
        if (string.IsNullOrWhiteSpace(layerName))
        {
            return;
        }

        if (!SortingLayerExists(layerName))
        {
            Debug.LogWarning(
                $"PropElevationSortFeel on '{name}' can't find Sorting Layer '{layerName}' (elevation {sortingElevation}).",
                this);
            return;
        }

        targetRenderer.sortingLayerID = SortingLayer.NameToID(layerName);
    }

    private static bool SortingLayerExists(string layerName)
    {
        foreach (SortingLayer layer in SortingLayer.layers)
        {
            if (layer.name == layerName) return true;
        }

        return false;
    }
}
