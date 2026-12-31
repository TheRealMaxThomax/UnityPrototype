using UnityEngine;

// Feel-only: plays a one-shot pickup sound the moment E is accepted on the Essence Phial (bloodstain).
// EssenceBloodstain calls Play() directly (no event); never writes gameplay truth.
// Mount on the same object as the EssenceBloodstain (the phial prefab root).
// Logs a Console warning at startup (Awake) if no sound is assigned — a reminder to Max to wire a clip later.
[RequireComponent(typeof(EssenceBloodstain))]
public class EssenceBloodstainPickupSfx : MonoBehaviour
{
    [Tooltip("The pickup sound (assign later; the Console will warn you until then).")]
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.8f;

    private void Awake()
    {
        // Reminder at startup: warn right away (not just on reclaim) so it's impossible to miss while testing.
        if (pickupSfx == null)
        {
            Debug.LogWarning(
                $"EssenceBloodstainPickupSfx on '{name}' has no Pickup Sfx assigned — drag the phial pickup sound " +
                "into the Pickup Sfx slot (Assets/Audio/SFX/...) to play a sound when Essence is reclaimed.",
                this);
        }
    }

    // Called DIRECTLY by EssenceBloodstain the instant an E press is accepted (before the Essence moves and
    // before the phial can destroy itself) — no event subscription in between that could miss it.
    public void Play()
    {
        if (pickupSfx == null)
        {
            Debug.LogWarning($"EssenceBloodstainPickupSfx on '{name}': E pressed but no Pickup Sfx is assigned.", this);
            return;
        }

        // Flat 2D sound from its own temporary object, so it keeps playing after the phial destroys itself.
        GameObject host = new GameObject("PhialPickupSfx_" + pickupSfx.name);
        host.transform.position = transform.position;

        AudioSource source = host.AddComponent<AudioSource>();
        source.clip = pickupSfx;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.loop = false;
        source.ignoreListenerPause = true;
        source.Play();

        Destroy(host, pickupSfx.length + 0.25f);

        Debug.Log(
            $"EssenceBloodstainPickupSfx: playing '{pickupSfx.name}' (volume {volume}, " +
            $"AudioListener.volume {AudioListener.volume}, isPlaying {source.isPlaying}).",
            this);
    }
}
