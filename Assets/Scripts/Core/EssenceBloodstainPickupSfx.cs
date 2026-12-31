using UnityEngine;

// Feel-only: plays a one-shot pickup sound the moment the Essence Phial (bloodstain) is reclaimed
// (E pressed and Essence returned to Held). Listens to EssenceBloodstain.Reclaimed; never writes gameplay truth.
// Mount on the same object as the EssenceBloodstain (the phial prefab root).
// Logs a Console warning at startup (Awake) if no sound is assigned — a reminder to Max to wire a clip later.
[RequireComponent(typeof(EssenceBloodstain))]
public class EssenceBloodstainPickupSfx : MonoBehaviour
{
    [Tooltip("The pickup sound (assign later; the Console will warn you until then).")]
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.8f;

    private EssenceBloodstain bloodstain;

    private void Awake()
    {
        bloodstain = GetComponent<EssenceBloodstain>();

        // Reminder at startup: warn right away (not just on reclaim) so it's impossible to miss while testing.
        if (pickupSfx == null)
        {
            Debug.LogWarning(
                $"EssenceBloodstainPickupSfx on '{name}' has no Pickup Sfx assigned — drag the phial pickup sound " +
                "into the Pickup Sfx slot (Assets/Audio/SFX/...) to play a sound when Essence is reclaimed.",
                this);
        }
    }

    private void OnEnable()
    {
        if (bloodstain != null)
        {
            bloodstain.Reclaimed += HandleReclaimed;
        }
    }

    private void OnDisable()
    {
        if (bloodstain != null)
        {
            bloodstain.Reclaimed -= HandleReclaimed;
        }
    }

    private void HandleReclaimed(int amount)
    {
        if (pickupSfx == null) return;

        // Plays as a flat 2D sound from a small temporary AudioSource (same approach as ScenePortalSfxFeel).
        // PlayClipAtPoint is fully 3D, and the camera sits ~10 units from the phial, so it came out far too quiet.
        // The host is its own object, so it keeps playing after the phial destroys itself on reclaim.
        GameObject host = new GameObject("PhialPickupSfx_" + pickupSfx.name);
        host.transform.position = transform.position;

        AudioSource source = host.AddComponent<AudioSource>();
        source.clip = pickupSfx;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.loop = false;
        source.Play();

        Destroy(host, pickupSfx.length + 0.1f);
    }
}
