using UnityEngine;

// Feel-only: one looping music track for a scene. Plays on start, always 2D (no positional fade —
// music is a bed, not a point source), at a fixed quiet volume. Each scene owns its own instance, so
// the track is naturally replaced when the scene changes (Stone loads Stone's track, Hub its own).
// Never writes gameplay truth. Mount on an empty GameObject (or any scene object) with an AudioSource.
[RequireComponent(typeof(AudioSource))]
public class AmbientMusic : MonoBehaviour
{
    [Header("Music")]
    [Tooltip("The looping music track for this scene (e.g. 'Stone Area Ambient').")]
    [SerializeField] private AudioClip clip;

    [Header("Feel")]
    [Tooltip("How loud the music is. Keep it LOW — it sits under wind, SFX and combat. Start ~0.25.")]
    [SerializeField] [Range(0f, 1f)] private float volume = 0.25f;
    [Tooltip("Seconds to fade in on scene start, so the track doesn't pop. 0 = instant.")]
    [SerializeField] private float fadeInSeconds = 1f;

    private AudioSource source;
    private float fadeFactor;
    private bool warnedNoClip;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.spatialBlend = 0f; // 2D: no positional panning, music is everywhere.
        source.playOnAwake = false;
        source.volume = 0f;

        if (clip == null)
        {
            WarnNoClip();
        }
    }

    private void Start()
    {
        if (clip == null) return;

        fadeFactor = fadeInSeconds > 0f ? 0f : 1f;
        source.volume = volume * fadeFactor;
        source.Play();
    }

    private void Update()
    {
        if (!source.isPlaying) return;

        // Unscaled time so the fade-in still finishes if the game is paused / frozen on defeat.
        if (fadeFactor < 1f)
        {
            fadeFactor = Mathf.MoveTowards(fadeFactor, 1f, Time.unscaledDeltaTime / fadeInSeconds);
        }

        // Read volume every frame so tuning it in the Inspector during Play Mode works.
        source.volume = volume * fadeFactor;
    }

    private void OnDisable()
    {
        // Scene load destroys us; stop the loop cleanly rather than leaving an orphan.
        if (source != null)
        {
            source.Stop();
        }
    }

    private void WarnNoClip()
    {
        if (warnedNoClip) return;

        warnedNoClip = true;
        Debug.LogWarning(
            $"AmbientMusic on '{name}' has no Clip — drag the scene's music track from Assets/Audio/Music into that slot.",
            this);
    }
}
