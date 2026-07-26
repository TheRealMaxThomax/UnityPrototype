using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Feel-only: Zelda/Minecraft-style hearts for the player's Health. Half-heart = 1 HP
// (Section 5.1). Spawns Image children under Heart Container; never writes Health.
// Forces top-left layout on Play so a center pivot can't shove hearts off-screen.
// On Damaged, only hearts that lost HP tilt/shake briefly.
public class PlayerHeartsHud : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private RectTransform heartContainer;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private float heartSize = 16f;
    [Tooltip("Extra gap between hearts (can be 0 or negative to sit tighter).")]
    [SerializeField] private float heartSpacing = 0f;
    [SerializeField] private Vector2 screenPadding = new Vector2(8f, -8f);
    [Tooltip("How far damaged hearts tilt (degrees). Positive = tip to the right first.")]
    [SerializeField] private float damageShakeDegrees = 18f;
    [SerializeField] private float damageShakeDuration = 0.35f;
    [SerializeField] private int damageShakeOscillations = 4;

    private readonly List<Image> heartImages = new List<Image>();
    private readonly List<Coroutine> heartShakeRoutines = new List<Coroutine>();
    private RectTransform selfRect;

    private void Awake()
    {
        selfRect = GetComponent<RectTransform>();

        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }

        if (playerHealth == null)
        {
            Debug.LogWarning(
                $"PlayerHeartsHud on '{name}' has no Player Health — assign the Player's Health " +
                "component, or tag the Player GameObject as Player.",
                this);
        }

        if (heartContainer == null)
        {
            Debug.LogWarning(
                $"PlayerHeartsHud on '{name}' needs Heart Container (RectTransform) assigned.",
                this);
        }

        if (fullHeart == null || halfHeart == null || emptyHeart == null)
        {
            Debug.LogWarning(
                $"PlayerHeartsHud on '{name}' needs Full / Half / Empty heart sprites assigned " +
                "(slice Assets/Art/Sprites/General/hearts.png).",
                this);
        }

        ApplySafeLayout();
    }

    private void OnEnable()
    {
        if (playerHealth == null) return;
        playerHealth.HealthChanged += HandleHealthChanged;
        playerHealth.Damaged += HandleDamaged;
    }

    private void Start()
    {
        // After all Awakes — Health.CurrentHealth is 0 until its Awake runs, which made
        // OnEnable rebuild show empty hearts until the first hit.
        ApplySafeLayout();
        if (playerHealth != null)
        {
            Rebuild(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }
    }

    private void OnDisable()
    {
        if (playerHealth == null) return;
        playerHealth.HealthChanged -= HandleHealthChanged;
        playerHealth.Damaged -= HandleDamaged;
        StopAllHeartShakes();
    }

    private void HandleHealthChanged(float current, float max)
    {
        Rebuild(current, max);
    }

    // Health fires HealthChanged then Damaged — Rebuild has already updated sprites.
    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        if (amount <= 0f || playerHealth == null) return;

        float after = playerHealth.CurrentHealth;
        float before = after + amount;
        int heartCount = Mathf.Max(0, Mathf.CeilToInt(playerHealth.MaxHealth / 2f));

        for (int i = 0; i < heartCount && i < heartImages.Count; i++)
        {
            float heartMin = i * 2f;
            float beforeInHeart = Mathf.Clamp(before - heartMin, 0f, 2f);
            float afterInHeart = Mathf.Clamp(after - heartMin, 0f, 2f);
            if (afterInHeart < beforeInHeart - 0.001f)
            {
                PlayDamageShake(i);
            }
        }
    }

    private void ApplySafeLayout()
    {
        if (selfRect != null)
        {
            // Top-left of screen, pivot top-left (not center — center was hiding hearts).
            selfRect.anchorMin = new Vector2(0f, 1f);
            selfRect.anchorMax = new Vector2(0f, 1f);
            selfRect.pivot = new Vector2(0f, 1f);
            selfRect.anchoredPosition = screenPadding;
            selfRect.sizeDelta = new Vector2(120f, 24f);
            selfRect.localScale = Vector3.one;
        }

        if (heartContainer != null)
        {
            heartContainer.anchorMin = new Vector2(0f, 1f);
            heartContainer.anchorMax = new Vector2(0f, 1f);
            heartContainer.pivot = new Vector2(0f, 1f);
            heartContainer.anchoredPosition = Vector2.zero;
            heartContainer.sizeDelta = new Vector2(120f, 24f);
            heartContainer.localScale = Vector3.one;
            heartContainer.localRotation = Quaternion.identity;
        }
    }

    private void Rebuild(float current, float max)
    {
        if (heartContainer == null || fullHeart == null || halfHeart == null || emptyHeart == null)
        {
            return;
        }

        int heartCount = Mathf.Max(0, Mathf.CeilToInt(max / 2f));
        EnsureHeartCount(heartCount);

        float hp = Mathf.Max(0f, current);
        for (int i = 0; i < heartCount; i++)
        {
            float heartHp = hp - (i * 2f);
            Image image = heartImages[i];
            image.color = Color.white;

            if (heartHp >= 2f)
            {
                image.sprite = fullHeart;
            }
            else if (heartHp >= 1f)
            {
                image.sprite = halfHeart;
            }
            else
            {
                image.sprite = emptyHeart;
            }
        }
    }

    private void EnsureHeartCount(int heartCount)
    {
        while (heartImages.Count < heartCount)
        {
            int index = heartImages.Count;
            GameObject heartGo = new GameObject($"Heart_{index}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            heartGo.layer = gameObject.layer;
            heartGo.transform.SetParent(heartContainer, false);

            Image image = heartGo.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            image.color = Color.white;
            heartImages.Add(image);
            heartShakeRoutines.Add(null);
            LayoutHeart(image.rectTransform, index);
        }

        for (int i = 0; i < heartImages.Count; i++)
        {
            heartImages[i].gameObject.SetActive(i < heartCount);
            if (i < heartCount)
            {
                LayoutHeart(heartImages[i].rectTransform, i);
            }
        }
    }

    // Center pivot so damage tilt rotates around the heart, not its top-left corner.
    private void LayoutHeart(RectTransform rt, int index)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(heartSize, heartSize);
        rt.anchoredPosition = new Vector2(
            index * (heartSize + heartSpacing) + heartSize * 0.5f,
            -heartSize * 0.5f);
        rt.localScale = Vector3.one;
        // Don't zero rotation while a prior shake is mid-flight — Damaged restarts it
        // after Rebuild on the same hit.
        if (!IsHeartShaking(index))
        {
            rt.localRotation = Quaternion.identity;
        }
    }

    private bool IsHeartShaking(int index)
    {
        return index >= 0 && index < heartShakeRoutines.Count && heartShakeRoutines[index] != null;
    }

    private void PlayDamageShake(int index)
    {
        if (index < 0 || index >= heartImages.Count) return;

        if (index >= heartShakeRoutines.Count)
        {
            while (heartShakeRoutines.Count <= index)
            {
                heartShakeRoutines.Add(null);
            }
        }

        if (heartShakeRoutines[index] != null)
        {
            StopCoroutine(heartShakeRoutines[index]);
            heartShakeRoutines[index] = null;
            heartImages[index].rectTransform.localRotation = Quaternion.identity;
        }

        heartShakeRoutines[index] = StartCoroutine(DamageShakeRoutine(index));
    }

    private IEnumerator DamageShakeRoutine(int index)
    {
        RectTransform rt = heartImages[index].rectTransform;
        float duration = Mathf.Max(0.01f, damageShakeDuration);
        int oscillations = Mathf.Max(1, damageShakeOscillations);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float decay = 1f - t;
            // t=0 → +damageShakeDegrees (tilt right), then oscillate while dying out.
            float angle = damageShakeDegrees * decay *
                Mathf.Sin((t * oscillations * Mathf.PI) + (Mathf.PI * 0.5f));
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        rt.localRotation = Quaternion.identity;
        heartShakeRoutines[index] = null;
    }

    private void StopAllHeartShakes()
    {
        for (int i = 0; i < heartShakeRoutines.Count; i++)
        {
            if (heartShakeRoutines[i] != null)
            {
                StopCoroutine(heartShakeRoutines[i]);
                heartShakeRoutines[i] = null;
            }

            if (i < heartImages.Count)
            {
                heartImages[i].rectTransform.localRotation = Quaternion.identity;
            }
        }
    }
}
