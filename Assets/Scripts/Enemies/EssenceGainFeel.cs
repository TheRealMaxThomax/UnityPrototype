using UnityEngine;

// Feel-only: the enemy-death Essence VFX (Elden Ring style — white motes that rise and fade from the
// corpse the moment the kill is credited). Listens to EssenceReward.Rewarded; never writes gameplay truth.
// Mount on the same object as EssenceReward (each enemy prefab).
//
// The burst is a Particle System prefab (Max builds it in the Editor — see COMPONENT_CHECKLIST.md).
// It is spawned DETACHED (no parent) so it keeps playing after the corpse is Destroyed, and destroyed
// after its own lifetime. The particle system itself owns the look (upward velocity, fade, short life);
// this script only decides WHERE and WHEN to spawn it.
[RequireComponent(typeof(EssenceReward))]
public class EssenceGainFeel : MonoBehaviour
{
    [Tooltip("One-shot Particle System prefab spawned at the corpse on kill (white motes rising + fading).")]
    [SerializeField] private GameObject gainBurstPrefab;
    [Tooltip("World-space offset from the corpse's body center (e.g. raise it to the chest).")]
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;
    [Tooltip("How long the spawned burst lives before it is Destroyed (0 = let the prefab decide).")]
    [SerializeField] private float destroyAfterSeconds = 2f;

    private EssenceReward reward;
    private SpriteRenderer bodyRenderer;
    private bool warnedMissingPrefab;

    private void Awake()
    {
        reward = GetComponent<EssenceReward>();
        bodyRenderer = FindBodyRenderer();
    }

    private void OnEnable()
    {
        if (reward != null)
        {
            reward.Rewarded += HandleRewarded;
        }
    }

    private void OnDisable()
    {
        if (reward != null)
        {
            reward.Rewarded -= HandleRewarded;
        }
    }

    private void HandleRewarded(int amount)
    {
        if (gainBurstPrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"EssenceGainFeel on '{name}' has no Gain Burst Prefab — create a one-shot white-mote " +
                    "Particle System prefab and assign it so kills play the Essence VFX.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = ResolveSpawnPosition() + spawnOffset;
        GameObject instance = Instantiate(gainBurstPrefab, spawnPosition, Quaternion.identity);
        if (destroyAfterSeconds > 0f)
        {
            Destroy(instance, destroyAfterSeconds);
        }
    }

    private Vector3 ResolveSpawnPosition()
    {
        if (bodyRenderer != null)
        {
            return bodyRenderer.bounds.center;
        }

        return transform.position;
    }

    private SpriteRenderer FindBodyRenderer()
    {
        // Prefer a child "Visual" body sprite (the standard layout), skipping shadows.
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer == null) continue;
            string n = renderer.gameObject.name;
            if (n == "Shadow" || n == "BlobShadow") continue;
            return renderer;
        }

        return GetComponent<SpriteRenderer>();
    }
}
