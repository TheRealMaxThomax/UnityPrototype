using System.Collections;
using UnityEngine;

// Feel-only: shared death read for regular enemies + minions + player (not bosses).
// Sequence: hold killing-blow DamageFlash tint → squash → fade from flash colour to clear.
// Optional death_puff prefab spawns at body center on Died (detached; survives corpse Destroy).
// Never writes gameplay truth. Each actor's own death sound = the Death Sfx slot (bfxr one-shot) —
// independent of the puff, so the puff can be removed (Rat) without losing the sound.
[RequireComponent(typeof(Health))]
public class DeathFeel : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [Header("Timing")]
    // Defaults match Rat/Stone prefabs; Player overrides to longer (2s / 2s).
    [SerializeField] private float squashDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.5f;
    [Header("Squash")]
    [SerializeField] private float squashScaleX = 1.15f;
    [SerializeField] private float squashScaleY = 0.55f;
    [Header("Puff FX")]
    [SerializeField] private GameObject deathPuffPrefab;
    [SerializeField] private Vector3 puffSpawnOffset;
    [SerializeField] private float puffDestroyAfterSeconds = 0.5f;
    [Header("Death Sfx")]
    [Tooltip("This actor's own death sound (bfxr one-shot). Plays once when Health.Died fires. Independent of the puff.")]
    [SerializeField] private AudioClip deathSfx;
    [SerializeField] [Range(0f, 1f)] private float deathSfxVolume = 0.8f;

    // Orchestrators (Enemy / Minion) use this for delayed Destroy.
    public float SequenceDuration =>
        Mathf.Max(0f, squashDuration) + Mathf.Max(0f, fadeDuration);

    private Health health;
    private DamageFlash damageFlash;
    private Vector3 visualRestScale = Vector3.one;
    private SpriteRenderer[] fadeRenderers;
    private Color[] fadeStartColors;
    private Coroutine deathRoutine;
    private bool dying;
    private bool warnedMissingPuff;
    private bool warnedMissingDeathSfx;

    private void Awake()
    {
        health = GetComponent<Health>();
        damageFlash = GetComponent<DamageFlash>();
        ResolveVisualAndRenderers();

        if (visual != null)
        {
            visualRestScale = visual.localScale;
        }

        if (bodyRenderer == null)
        {
            Debug.LogWarning(
                $"DeathFeel on '{name}' has no body SpriteRenderer — assign Body Renderer / Visual " +
                "(non-Shadow) so death squash/fade can play.",
                this);
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Died += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Died -= HandleDied;
        }

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
            deathRoutine = null;
        }
    }

    private void HandleDied()
    {
        if (dying) return;
        dying = true;

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
        }

        deathRoutine = StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        SilenceConflictingFeel();
        HideAccessoryUi();

        // Lock the kill tint so DamageFlash doesn't restore mid-squash/fade.
        if (damageFlash != null)
        {
            damageFlash.HoldFlash();
        }

        CaptureFadeStartColors();
        PlayDeathSfx();
        SpawnDeathPuff();

        Vector3 squash = new Vector3(
            visualRestScale.x * squashScaleX,
            visualRestScale.y * squashScaleY,
            visualRestScale.z);

        float squashTime = Mathf.Max(0f, squashDuration);
        if (visual != null && squashTime > 0f)
        {
            float elapsed = 0f;
            while (elapsed < squashTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / squashTime);
                float ease = t * t;
                visual.localScale = Vector3.Lerp(visualRestScale, squash, ease);
                yield return null;
            }

            visual.localScale = squash;
        }
        else if (visual != null)
        {
            visual.localScale = squash;
        }

        float fadeTime = Mathf.Max(0f, fadeDuration);
        if (fadeRenderers != null && fadeRenderers.Length > 0 && fadeTime > 0f)
        {
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeTime);
                float alpha = 1f - t;
                for (int i = 0; i < fadeRenderers.Length; i++)
                {
                    if (fadeRenderers[i] == null) continue;
                    Color c = fadeStartColors[i];
                    c.a = fadeStartColors[i].a * alpha;
                    fadeRenderers[i].color = c;
                }

                yield return null;
            }

            for (int i = 0; i < fadeRenderers.Length; i++)
            {
                if (fadeRenderers[i] == null) continue;
                Color c = fadeStartColors[i];
                c.a = 0f;
                fadeRenderers[i].color = c;
            }
        }

        deathRoutine = null;
    }

    private void CaptureFadeStartColors()
    {
        if (fadeRenderers == null) return;

        fadeStartColors = new Color[fadeRenderers.Length];
        for (int i = 0; i < fadeRenderers.Length; i++)
        {
            SpriteRenderer renderer = fadeRenderers[i];
            if (renderer == null)
            {
                fadeStartColors[i] = Color.white;
                continue;
            }

            // Body fades from the held flash tint; shadow keeps its normal colour.
            if (bodyRenderer != null && renderer == bodyRenderer && damageFlash != null)
            {
                fadeStartColors[i] = damageFlash.FlashColor;
            }
            else
            {
                fadeStartColors[i] = renderer.color;
            }
        }
    }

    private void PlayDeathSfx()
    {
        if (deathSfx == null)
        {
            if (!warnedMissingDeathSfx)
            {
                warnedMissingDeathSfx = true;
                Debug.LogWarning(
                    $"DeathFeel on '{name}' has no Death Sfx — drag this actor's death sound " +
                    "(Assets/Audio/SFX/...) into the Death Sfx slot so its death makes a sound.",
                    this);
            }

            return;
        }

        // PlayClipAtPoint outlives the corpse Destroy; played at the body so it sits where the actor died.
        AudioSource.PlayClipAtPoint(deathSfx, ResolvePuffSpawnPosition(), deathSfxVolume);
    }

    private void SpawnDeathPuff()
    {
        if (deathPuffPrefab == null)
        {
            if (!warnedMissingPuff)
            {
                warnedMissingPuff = true;
                Debug.LogWarning(
                    $"DeathFeel on '{name}' has no Death Puff Prefab — create " +
                    "Prefabs/Combat/death_puff and assign it so kills play the puff.",
                    this);
            }

            return;
        }

        Vector3 spawnPosition = ResolvePuffSpawnPosition() + puffSpawnOffset;
        GameObject instance = Instantiate(deathPuffPrefab, spawnPosition, Quaternion.identity);
        if (puffDestroyAfterSeconds > 0f)
        {
            Destroy(instance, puffDestroyAfterSeconds);
        }
    }

    private Vector3 ResolvePuffSpawnPosition()
    {
        if (bodyRenderer != null)
        {
            return bodyRenderer.bounds.center;
        }

        return transform.position;
    }

    private void SilenceConflictingFeel()
    {
        // Other feel scripts write Visual scale/position in LateUpdate — turn them off so
        // squash/fade owns the corpse for the despawn window.
        SetBehaviourEnabled<StoneLeapFeel>(false);
        SetBehaviourEnabled<SpriteHopFeel>(false);
        SetBehaviourEnabled<HopShadowFeel>(false);
        SetBehaviourEnabled<AttackLunge>(false);
        SetBehaviourEnabled<MinionSpecialReadyFeel>(false);
        SetBehaviourEnabled<StunStarsFeel>(false);
        SetBehaviourEnabled<MinionAnimator>(false);
        SetBehaviourEnabled<EnemyAnimator>(false);
    }

    private void SetBehaviourEnabled<T>(bool enabled) where T : Behaviour
    {
        T behaviour = GetComponent<T>();
        if (behaviour != null)
        {
            behaviour.enabled = enabled;
        }
    }

    private void HideAccessoryUi()
    {
        FadeHealthBar bar = GetComponentInChildren<FadeHealthBar>(true);
        if (bar != null)
        {
            bar.gameObject.SetActive(false);
        }

        Transform stars = transform.Find("Visual/StunStars");
        if (stars == null)
        {
            stars = transform.Find("StunStars");
        }

        if (stars != null)
        {
            stars.gameObject.SetActive(false);
        }
    }

    private void ResolveVisualAndRenderers()
    {
        if (bodyRenderer != null && IsShadowOrStars(bodyRenderer.gameObject))
        {
            bodyRenderer = null;
        }

        if (visual == null && bodyRenderer != null)
        {
            visual = bodyRenderer.transform;
        }

        if (bodyRenderer == null)
        {
            bodyRenderer = FindBodyRenderer();
        }

        if (visual == null && bodyRenderer != null)
        {
            visual = bodyRenderer.transform;
        }

        // Fade body + ground shadow together so the blob doesn't linger after the corpse.
        var list = new System.Collections.Generic.List<SpriteRenderer>();
        if (bodyRenderer != null)
        {
            list.Add(bodyRenderer);
        }

        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer == null || list.Contains(renderer)) continue;
            if (renderer.gameObject.name == "Shadow" || renderer.gameObject.name == "BlobShadow")
            {
                list.Add(renderer);
            }
        }

        fadeRenderers = list.ToArray();
    }

    private SpriteRenderer FindBodyRenderer()
    {
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.transform == transform) continue;
            if (IsShadowOrStars(renderer.gameObject)) continue;
            return renderer;
        }

        return GetComponent<SpriteRenderer>();
    }

    private static bool IsShadowOrStars(GameObject go)
    {
        if (go == null) return false;
        string n = go.name;
        return n == "Shadow" || n == "BlobShadow" || n == "StunStars";
    }
}
