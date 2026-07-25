using UnityEngine;

// Feel-only: ground slam VFX at Stone's feet on special land. Orchestrator calls Play.
// Never writes gameplay. Assign stone_special_slam prefab (shockwave / dust).
public class StoneSlamDustFeel : MonoBehaviour
{
    [SerializeField] private GameObject slamDustPrefab;
    [SerializeField] private Vector3 spawnOffset;
    [SerializeField] private float destroyAfterSeconds = 0.4f;

    private bool warnedMissingPrefab;

    // Spawns at feet world position (Stone root / land pos).
    public void Play(Vector2 feetWorldPosition)
    {
        if (slamDustPrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"StoneSlamDustFeel on '{name}' has no Slam Dust Prefab — " +
                    "drag Prefabs/Combat/MinionSpecials/stone_special_slam into that slot.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = (Vector3)feetWorldPosition + spawnOffset;
        GameObject instance = Instantiate(slamDustPrefab, spawnPosition, Quaternion.identity);

        if (destroyAfterSeconds > 0f)
        {
            Destroy(instance, destroyAfterSeconds);
        }
    }
}
