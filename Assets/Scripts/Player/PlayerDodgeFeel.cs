using System.Collections;
using UnityEngine;

// Feel-only: afterimages + slight body fade + optional dodge SFX while PlayerDodge is active.
// Never writes dodge gameplay truth.
[RequireComponent(typeof(PlayerDodge))]
public class PlayerDodgeFeel : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] [Range(0.1f, 1f)] private float bodyFadeAlpha = 0.55f;
    [SerializeField] private float afterimageInterval = 0.04f;
    [SerializeField] private float afterimageLifetime = 0.18f;
    [SerializeField] [Range(0.05f, 1f)] private float afterimageStartAlpha = 0.45f;
    [Header("SFX")]
    [SerializeField] private AudioClip dodgeSfx;
    [SerializeField] [Range(0f, 1f)] private float dodgeSfxVolume = 1f;

    private PlayerDodge playerDodge;
    private Color bodyOriginalColor = Color.white;
    private Coroutine afterimageRoutine;
    private bool fadingBody;
    private bool warnedMissingDodgeSfx;

    private void Awake()
    {
        playerDodge = GetComponent<PlayerDodge>();
        ResolveBodyRenderer();

        if (bodyRenderer == null)
        {
            Debug.LogWarning(
                $"PlayerDodgeFeel on '{name}' has no body SpriteRenderer — assign Body Renderer " +
                "or ensure a Visual child (not Shadow) exists for dodge fade/afterimages.",
                this);
        }
        else
        {
            bodyOriginalColor = bodyRenderer.color;
        }

        if (dodgeSfx == null)
        {
            warnedMissingDodgeSfx = true;
            Debug.LogWarning(
                $"PlayerDodgeFeel on '{name}' has no Dodge Sfx — assign player_dash " +
                "(Assets/Audio/SFX/Combat/) so dodge plays a whoosh.",
                this);
        }
    }

    private void OnEnable()
    {
        if (playerDodge == null) return;
        playerDodge.DodgeStarted += HandleDodgeStarted;
        playerDodge.DodgeEnded += HandleDodgeEnded;
    }

    private void OnDisable()
    {
        if (playerDodge != null)
        {
            playerDodge.DodgeStarted -= HandleDodgeStarted;
            playerDodge.DodgeEnded -= HandleDodgeEnded;
        }

        StopAfterimages();
        RestoreBodyColor();
    }

    private void HandleDodgeStarted()
    {
        PlayDodgeSfx();
        ApplyBodyFade();
        StopAfterimages();
        afterimageRoutine = StartCoroutine(AfterimageLoop());
    }

    private void PlayDodgeSfx()
    {
        if (dodgeSfx == null)
        {
            if (!warnedMissingDodgeSfx)
            {
                warnedMissingDodgeSfx = true;
                Debug.LogWarning(
                    $"PlayerDodgeFeel on '{name}' has no Dodge Sfx — assign player_dash " +
                    "(Assets/Audio/SFX/Combat/) so dodge plays a whoosh.",
                    this);
            }

            return;
        }

        AudioSource.PlayClipAtPoint(dodgeSfx, transform.position, dodgeSfxVolume);
    }

    private void HandleDodgeEnded()
    {
        StopAfterimages();
        RestoreBodyColor();
    }

    private void ApplyBodyFade()
    {
        if (bodyRenderer == null) return;
        fadingBody = true;
        Color c = bodyOriginalColor;
        c.a = bodyFadeAlpha;
        bodyRenderer.color = c;
    }

    private void RestoreBodyColor()
    {
        if (bodyRenderer == null || !fadingBody) return;
        bodyRenderer.color = bodyOriginalColor;
        fadingBody = false;
    }

    private void StopAfterimages()
    {
        if (afterimageRoutine != null)
        {
            StopCoroutine(afterimageRoutine);
            afterimageRoutine = null;
        }
    }

    private IEnumerator AfterimageLoop()
    {
        float interval = Mathf.Max(0.01f, afterimageInterval);
        SpawnAfterimage();

        while (playerDodge != null && playerDodge.IsDodging)
        {
            yield return new WaitForSeconds(interval);
            if (playerDodge != null && playerDodge.IsDodging)
            {
                SpawnAfterimage();
            }
        }

        afterimageRoutine = null;
    }

    private void SpawnAfterimage()
    {
        if (bodyRenderer == null || bodyRenderer.sprite == null) return;

        GameObject ghost = new GameObject("DodgeAfterimage");
        Transform bodyTransform = bodyRenderer.transform;
        ghost.transform.SetPositionAndRotation(bodyTransform.position, bodyTransform.rotation);
        ghost.transform.localScale = bodyTransform.lossyScale;

        SpriteRenderer ghostRenderer = ghost.AddComponent<SpriteRenderer>();
        ghostRenderer.sprite = bodyRenderer.sprite;
        ghostRenderer.flipX = bodyRenderer.flipX;
        ghostRenderer.flipY = bodyRenderer.flipY;
        ghostRenderer.sortingLayerID = bodyRenderer.sortingLayerID;
        ghostRenderer.sortingOrder = Mathf.Max(0, bodyRenderer.sortingOrder - 1);
        Color c = bodyOriginalColor;
        c.a = afterimageStartAlpha;
        ghostRenderer.color = c;

        StartCoroutine(FadeAndDestroyAfterimage(ghost, ghostRenderer));
    }

    private IEnumerator FadeAndDestroyAfterimage(GameObject ghost, SpriteRenderer ghostRenderer)
    {
        float duration = Mathf.Max(0.01f, afterimageLifetime);
        float elapsed = 0f;

        while (ghost != null && ghostRenderer != null && elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Color c = ghostRenderer.color;
            c.a = Mathf.Lerp(afterimageStartAlpha, 0f, t);
            ghostRenderer.color = c;
            yield return null;
        }

        if (ghost != null)
        {
            Destroy(ghost);
        }
    }

    private void ResolveBodyRenderer()
    {
        if (bodyRenderer != null && IsNonBodyObject(bodyRenderer.gameObject))
        {
            bodyRenderer = null;
        }

        if (bodyRenderer != null) return;

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (IsNonBodyObject(renderer.gameObject)) continue;
            bodyRenderer = renderer;
            return;
        }
    }

    private static bool IsNonBodyObject(GameObject go)
    {
        if (go == null) return true;
        string n = go.name;
        return n == "Shadow" || n == "BlobShadow" || n == "StunStars";
    }
}
