using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Feel-only timing wrapper for scene doors: fade to black -> load the scene while the screen is black
// (hides the load hitch) -> the new scene's SceneFade starts black and fades back in.
// Reuses the HUD's existing full-screen black Image (the same one DefeatScreenFeel uses) — no new overlay.
// Uses unscaled time so it still runs if Time.timeScale is 0. Writes no gameplay truth.
public class SceneFade : MonoBehaviour
{
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private float fadeInDuration = 0.5f;

    // The first frame after a scene load can be very long (the hitch itself). Capping each step stops that one
    // frame from eating the whole fade-in.
    private const float MaxStep = 0.05f;

    public bool IsTransitioning { get; private set; }

    private void Awake()
    {
        if (fadeOverlay == null)
        {
            Debug.LogWarning(
                $"SceneFade on '{name}' needs Fade Overlay assigned — drag the HUD's full-screen black Image " +
                "(the same one DefeatScreenFeel uses) into that slot. Scene doors will cut instantly until then.",
                this);
        }
    }

    // Start (not Awake) so this runs AFTER DefeatScreenFeel.Awake has set the shared overlay to clear.
    private void Start()
    {
        if (!SceneTransition.ConsumeFadeIn() || fadeOverlay == null)
        {
            return;
        }

        SetAlpha(1f);
        StartCoroutine(FadeRoutine(1f, 0f, fadeInDuration, null));
    }

    // Fades to black, then loads. Safe to call repeatedly (extra calls during a transition are ignored).
    public void TransitionTo(string sceneName, string spawnPointId)
    {
        if (IsTransitioning) return;

        // Check first, so a bad scene name doesn't fade the screen to black and leave it there.
        if (!SceneTransition.CanLoad(sceneName)) return;

        if (fadeOverlay == null)
        {
            SceneTransition.Load(sceneName, spawnPointId);
            return;
        }

        IsTransitioning = true;
        StartCoroutine(FadeRoutine(0f, 1f, fadeOutDuration, () => SceneTransition.Load(sceneName, spawnPointId)));
    }

    private IEnumerator FadeRoutine(float from, float to, float duration, System.Action onComplete)
    {
        float length = Mathf.Max(0.01f, duration);
        float elapsed = 0f;

        // Start from the alpha we were told to (so a fade-out begun mid-fade-in still looks right).
        SetAlpha(from);

        while (elapsed < length)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            SetAlpha(Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / length)));
            yield return null;
        }

        SetAlpha(to);
        onComplete?.Invoke();
    }

    private void SetAlpha(float alpha)
    {
        Color c = fadeOverlay.color;
        c.a = alpha;
        fadeOverlay.color = c;
    }
}
