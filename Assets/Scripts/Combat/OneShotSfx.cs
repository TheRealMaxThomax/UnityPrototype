using UnityEngine;

// Feel-only: plays a one-shot clip when this FX object enables (e.g. death_puff spawn).
// Uses PlayClipAtPoint so the sound outlives a short-lived FX GameObject Destroy.
// Never writes gameplay truth.
public class OneShotSfx : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;

    private bool warnedMissingClip;

    private void OnEnable()
    {
        if (clip == null)
        {
            if (!warnedMissingClip)
            {
                warnedMissingClip = true;
                Debug.LogWarning(
                    $"OneShotSfx on '{name}' has no Clip — assign an AudioClip in the Inspector " +
                    "so this FX plays a sound when it spawns.",
                    this);
            }

            return;
        }

        AudioSource.PlayClipAtPoint(clip, transform.position, volume);
    }
}
