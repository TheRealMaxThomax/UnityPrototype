using UnityEngine;

// Feel-only: spawns a floating damage digit when Health.Damaged fires.
// Mount beside DamageFlash on Rat / Stone / Player. Prefab: damage_number.
// Never writes gameplay truth.
[RequireComponent(typeof(Health))]
public class DamageNumberFeel : MonoBehaviour
{
    [SerializeField] private GameObject damageNumberPrefab;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.35f, 0f);
    [Tooltip("Random sideways nudge so stacked hits don't fully overlap.")]
    [SerializeField] private float randomOffsetX = 0.2f;

    private Health health;
    private bool warnedMissingPrefab;

    private void Awake()
    {
        health = GetComponent<Health>();
        ResolveBodyRenderer();

        if (damageNumberPrefab == null)
        {
            warnedMissingPrefab = true;
            Debug.LogWarning(
                $"DamageNumberFeel on '{name}' has no Damage Number Prefab — create " +
                "Prefabs/Combat/damage_number and assign it so hits show floating digits.",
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
        if (amount <= 0f) return;

        if (damageNumberPrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"DamageNumberFeel on '{name}' has no Damage Number Prefab — create " +
                    "Prefabs/Combat/damage_number and assign it so hits show floating digits.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = ResolveSpawnPosition() + spawnOffset;
        if (randomOffsetX > 0f)
        {
            // Nudge in whole pixels so randomness doesn't land between texels.
            float maxPixels = randomOffsetX / PixelSnap.PixelSize;
            int pixelOffset = Random.Range(
                Mathf.FloorToInt(-maxPixels),
                Mathf.FloorToInt(maxPixels) + 1);
            spawnPosition.x += pixelOffset * PixelSnap.PixelSize;
        }

        spawnPosition = PixelSnap.Snap(spawnPosition);

        GameObject instance = Instantiate(damageNumberPrefab, spawnPosition, Quaternion.identity);
        DamageNumberPopup popup = instance.GetComponent<DamageNumberPopup>();
        if (popup == null)
        {
            Debug.LogWarning(
                $"Damage number prefab '{damageNumberPrefab.name}' needs a DamageNumberPopup " +
                "script — add it on the prefab root.",
                this);
            Destroy(instance);
            return;
        }

        int elevation = 0;
        ActorElevation actorElevation = GetComponent<ActorElevation>();
        if (actorElevation != null)
        {
            elevation = actorElevation.CurrentElevation;
        }

        popup.Play(amount, elevation);
    }

    private Vector3 ResolveSpawnPosition()
    {
        if (bodyRenderer != null)
        {
            return bodyRenderer.bounds.center;
        }

        return transform.position;
    }

    private void ResolveBodyRenderer()
    {
        if (bodyRenderer != null && IsNonBody(bodyRenderer.gameObject))
        {
            bodyRenderer = null;
        }

        if (bodyRenderer != null) return;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (IsNonBody(renderer.gameObject)) continue;
            bodyRenderer = renderer;
            return;
        }
    }

    private static bool IsNonBody(GameObject go)
    {
        if (go == null) return true;
        string n = go.name;
        return n == "Shadow" || n == "BlobShadow" || n == "StunStars";
    }
}
