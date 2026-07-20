using UnityEngine;

// Feel-only: spawns a shared hit-spark / slash FX prefab at the victim's sprite-slice center
// when Health.Damaged fires. Picks left vs right Animator state from hit-source X
// (enemy further right of attacker → right slash). Never writes gameplay truth.
[RequireComponent(typeof(Health))]
public class HitSparkOnDamage : MonoBehaviour
{
    [SerializeField] private GameObject hitSparkPrefab;
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Vector3 spawnOffset;
    [SerializeField] private float destroyAfterSeconds = 0.35f;
    [SerializeField] private string rightStateName = "basic_hit_spark_right";
    [SerializeField] private string leftStateName = "basic_hit_spark_left";

    private Health health;
    private bool warnedMissingPrefab;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetRenderer == null)
        {
            Debug.LogWarning(
                $"HitSparkOnDamage on '{name}' has no SpriteRenderer — add one on this GameObject " +
                "or assign Target Renderer in the Inspector (needed for sprite-center spawn).",
                this);
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += HandleDamaged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= HandleDamaged;
        }
    }

    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        if (hitSparkPrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"HitSparkOnDamage on '{name}' has no Hit Spark Prefab assigned — " +
                    "drag the shared HitSpark prefab into that slot.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = ResolveSpawnPosition();
        GameObject instance = Instantiate(hitSparkPrefab, spawnPosition, Quaternion.identity);

        Animator animator = instance.GetComponent<Animator>();
        if (animator != null)
        {
            bool faceRight = ShouldFaceRight(hitSourceWorldPosition);
            string stateName = faceRight ? rightStateName : leftStateName;
            animator.Play(stateName, 0, 0f);
        }

        if (destroyAfterSeconds > 0f)
        {
            Destroy(instance, destroyAfterSeconds);
        }
    }

    private bool ShouldFaceRight(Vector2? hitSourceWorldPosition)
    {
        if (!hitSourceWorldPosition.HasValue)
        {
            return true;
        }

        // Enemy further to the attacker's right → right slash.
        return transform.position.x >= hitSourceWorldPosition.Value.x;
    }

    private Vector3 ResolveSpawnPosition()
    {
        if (targetRenderer != null)
        {
            return targetRenderer.bounds.center + spawnOffset;
        }

        return transform.position + spawnOffset;
    }
}
