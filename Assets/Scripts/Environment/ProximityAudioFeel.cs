using UnityEngine;

// Feel-only: a looping ambient sound that gets louder as the Player walks closer and fades to
// silence further away (brazier fire crackle, essence orb hum). Reads the Player's position;
// never writes gameplay truth.
// The AudioSource is kept 2D (spatialBlend 0) on purpose: this is a top-down game, so we do our own
// clean "closer = louder" fade instead of Unity's 3D panning. The volume glides (never pops).
// When fully faded out the source is stopped (saves audio voices); when you come back in range it
// restarts from a random spot in the clip, so several braziers never play in lock-step and the
// loop seam never lands in the same place twice.
// Mount on the same object as an AudioSource (Play On Awake off). Brazier prefab root / EssenceAltar parent.
[RequireComponent(typeof(AudioSource))]
public class ProximityAudioFeel : MonoBehaviour
{
    [Header("Sound")]
    [Tooltip("The looping clip (e.g. the fire loop for a brazier, the hum loop for the essence orb).")]
    [SerializeField] private AudioClip loopClip;
    [Tooltip("Volume when the Player is standing close (inside Full Volume Distance).")]
    [SerializeField] [Range(0f, 1f)] private float maxVolume = 0.5f;

    [Header("Distance (world units, 16 px = 1 unit)")]
    [Tooltip("Inside this distance the sound is at full Max Volume.")]
    [SerializeField] private float fullVolumeDistance = 1.5f;
    [Tooltip("At or beyond this distance the sound is silent. In between it fades smoothly.")]
    [SerializeField] private float silentDistance = 8f;

    [Header("Feel")]
    [Tooltip("How quickly the volume glides toward its new level. Higher = snappier, lower = softer.")]
    [SerializeField] private float smoothing = 6f;

    // Below this (and heading to silence) the source is stopped.
    private const float SilentCutoff = 0.001f;
    private const float PlayerSearchInterval = 1f;

    private AudioSource source;
    private Transform player;
    private float currentFactor;
    private float playerSearchTimer;
    private bool warnedNoClip;
    private bool warnedNoPlayer;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.clip = loopClip;

        if (loopClip == null)
        {
            WarnNoClip();
        }
    }

    private void OnEnable()
    {
        currentFactor = 0f;
    }

    private void OnDisable()
    {
        // Never leave an orphaned loop running.
        currentFactor = 0f;
        if (source != null)
        {
            source.Stop();
        }
    }

    private void Update()
    {
        if (loopClip == null)
        {
            WarnNoClip();
            return;
        }

        float targetFactor = GetTargetFactor();
        float blend = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        currentFactor = Mathf.Lerp(currentFactor, targetFactor, blend);

        if (targetFactor <= 0f && currentFactor < SilentCutoff)
        {
            currentFactor = 0f;
            if (source.isPlaying)
            {
                source.Stop();
            }

            return;
        }

        if (!source.isPlaying)
        {
            StartLoop();
        }

        source.volume = maxVolume * currentFactor;
    }

    // 1 = Player right here, 0 = out of earshot. Smoothstep so the fade has soft ends.
    private float GetTargetFactor()
    {
        if (!TryGetPlayer())
        {
            return 0f;
        }

        float silent = Mathf.Max(silentDistance, fullVolumeDistance + 0.01f);
        float distance = Vector2.Distance(transform.position, player.position);
        float t = Mathf.InverseLerp(silent, fullVolumeDistance, distance);
        return t * t * (3f - 2f * t);
    }

    private bool TryGetPlayer()
    {
        if (player != null)
        {
            return true;
        }

        // Not found yet (or the Player was destroyed): look again once a second instead of every frame.
        playerSearchTimer -= Time.unscaledDeltaTime;
        if (playerSearchTimer > 0f)
        {
            return false;
        }

        playerSearchTimer = PlayerSearchInterval;
        PlayerInputReader reader = FindFirstObjectByType<PlayerInputReader>();
        if (reader != null)
        {
            player = reader.transform;
            return true;
        }

        if (!warnedNoPlayer)
        {
            warnedNoPlayer = true;
            Debug.LogWarning(
                $"ProximityAudioFeel on '{name}' found no Player (PlayerInputReader) in the scene — the sound stays silent.",
                this);
        }

        return false;
    }

    private void StartLoop()
    {
        source.clip = loopClip;
        source.time = Random.Range(0f, loopClip.length * 0.99f);
        source.volume = 0f;
        source.Play();
    }

    private void WarnNoClip()
    {
        if (warnedNoClip) return;

        warnedNoClip = true;
        Debug.LogWarning(
            $"ProximityAudioFeel on '{name}' has no Loop Clip — drag the looping sound from Assets/Audio/SFX/Environment into that slot.",
            this);
    }

    // Select the object to see the two rings: green = full volume inside, yellow = silent outside.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, fullVolumeDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(silentDistance, fullVolumeDistance));
    }
}
