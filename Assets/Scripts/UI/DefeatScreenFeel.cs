using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Feel-only: FromSoft-style darken + "You Died" sprite on player defeat. Does not write
// gameplay truth — DefeatHandler locks control and freezes the world after Play finishes.
public class DefeatScreenFeel : MonoBehaviour
{
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private Image youDiedImage;
    [SerializeField] private float fadeDuration = 2.5f;
    [Tooltip("0 = text starts with the fade; 1 = only appears when fully black.")]
    [SerializeField] [Range(0f, 1f)] private float textAppearNormalized = 0.35f;

    private Coroutine playRoutine;

    private void Awake()
    {
        if (fadeOverlay == null)
        {
            Debug.LogWarning(
                $"DefeatScreenFeel on '{name}' needs Fade Overlay (full-screen black Image) assigned.",
                this);
        }
        else
        {
            SetImageAlpha(fadeOverlay, 0f);
            fadeOverlay.raycastTarget = false;
            fadeOverlay.gameObject.SetActive(true);
        }

        if (youDiedImage == null)
        {
            Debug.LogWarning(
                $"DefeatScreenFeel on '{name}' needs You Died Image assigned " +
                "(UI Image using Assets/Art/UI/YouDied_sprite).",
                this);
        }
        else
        {
            SetImageAlpha(youDiedImage, 0f);
            youDiedImage.raycastTarget = false;
            youDiedImage.preserveAspect = true;
            youDiedImage.gameObject.SetActive(true);
        }
    }

    public void Play(Action onComplete)
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
        }

        playRoutine = StartCoroutine(PlayRoutine(onComplete));
    }

    private IEnumerator PlayRoutine(Action onComplete)
    {
        float duration = Mathf.Max(0.01f, fadeDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            SetImageAlpha(fadeOverlay, t);

            float textT = textAppearNormalized >= 1f
                ? (t >= 1f ? 1f : 0f)
                : Mathf.InverseLerp(textAppearNormalized, 1f, t);
            SetImageAlpha(youDiedImage, Mathf.Clamp01(textT));

            yield return null;
        }

        SetImageAlpha(fadeOverlay, 1f);
        SetImageAlpha(youDiedImage, 1f);
        playRoutine = null;
        onComplete?.Invoke();
    }

    private static void SetImageAlpha(Image image, float alpha)
    {
        if (image == null) return;
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }
}
