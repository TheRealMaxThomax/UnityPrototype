using UnityEngine;

// Feel-only: plays a one-shot hit SFX when this actor's Health.Damaged fires.
// Mount beside DamageFlash on Rat / Stone / Player (and future damageables).
// Uses PlayClipAtPoint so the sound isn't tied to an AudioSource on the actor.
// Never writes gameplay truth.
[RequireComponent(typeof(Health))]
public class SfxOnDamaged : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;

    private Health health;
    private bool warnedMissingClip;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (clip == null)
        {
            Debug.LogWarning(
                $"SfxOnDamaged on '{name}' has no Clip — assign an AudioClip in the Inspector " +
                "so hits play a sound with the damage flash.",
                this);
            warnedMissingClip = true;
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
        if (clip == null)
        {
            if (!warnedMissingClip)
            {
                warnedMissingClip = true;
                Debug.LogWarning(
                    $"SfxOnDamaged on '{name}' has no Clip — assign an AudioClip in the Inspector " +
                    "so hits play a sound with the damage flash.",
                    this);
            }

            return;
        }

        AudioSource.PlayClipAtPoint(clip, transform.position, volume);
    }
}
