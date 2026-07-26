using UnityEngine;

// Feel-only: attacker-side hit FX. Assign which spark prefab this actor uses
// (BasicHitSpark on Stone, a bite prefab on Rat, etc.). Orchestrators call Play
// after a successful hit — never listens to Health.Damaged on the victim.
public class HitSparkOnAttack : MonoBehaviour
{
    [SerializeField] private GameObject hitSparkPrefab;
    [SerializeField] private Vector3 spawnOffset;
    [SerializeField] private float destroyAfterSeconds = 0.25f;
    [Tooltip("If true and both state names are set, picks left/right from attacker vs victim X.")]
    [SerializeField] private bool useDirectionalStates = true;
    [SerializeField] private string rightStateName = "basic_hit_spark_right";
    [SerializeField] private string leftStateName = "basic_hit_spark_left";

    private bool warnedMissingPrefab;

    // Spawns this attacker's chosen spark at the victim's sprite-slice center.
    public void Play(Health victim, Vector2 attackerWorldPosition)
    {
        if (victim == null) return;

        if (hitSparkPrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"HitSparkOnAttack on '{name}' has no Hit Spark Prefab assigned — " +
                    "drag BasicHitSpark (or a bite/other spark prefab) into that slot.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = ResolveSpawnPosition(victim) + spawnOffset;
        GameObject instance = Instantiate(hitSparkPrefab, spawnPosition, Quaternion.identity);

        Animator animator = instance.GetComponent<Animator>();
        if (animator != null && useDirectionalStates
            && !string.IsNullOrEmpty(rightStateName)
            && !string.IsNullOrEmpty(leftStateName))
        {
            bool faceRight = victim.transform.position.x >= attackerWorldPosition.x;
            string stateName = faceRight ? rightStateName : leftStateName;
            animator.Play(stateName, 0, 0f);
        }

        if (destroyAfterSeconds > 0f)
        {
            Destroy(instance, destroyAfterSeconds);
        }
    }

    // Body art usually lives on a Visual child (feet pivot on the root). Root-only
    // GetComponent misses that and used to spawn at the feet.
    private static Vector3 ResolveSpawnPosition(Health victim)
    {
        SpriteRenderer body = FindBodyRenderer(victim);
        if (body != null)
        {
            return body.bounds.center;
        }

        return victim.transform.position;
    }

    private static SpriteRenderer FindBodyRenderer(Health victim)
    {
        SpriteRenderer onRoot = victim.GetComponent<SpriteRenderer>();
        if (onRoot != null && !IsNonBodyObject(onRoot.gameObject))
        {
            return onRoot;
        }

        foreach (SpriteRenderer renderer in victim.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (IsNonBodyObject(renderer.gameObject)) continue;
            return renderer;
        }

        return null;
    }

    private static bool IsNonBodyObject(GameObject go)
    {
        if (go == null) return true;
        string n = go.name;
        return n == "Shadow" || n == "BlobShadow" || n == "StunStars";
    }
}
