using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Feel-only: Zelda/Minecraft-style hearts for the player's Health. Half-heart = 1 HP
// (Section 5.1). Spawns Image children under Heart Container; never writes Health.
// Forces top-left layout on Play so a center pivot can't shove hearts off-screen.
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

    private readonly List<Image> heartImages = new List<Image>();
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
    }

    private void HandleHealthChanged(float current, float max)
    {
        Rebuild(current, max);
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

            RectTransform rt = heartGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(heartSize, heartSize);
            rt.anchoredPosition = new Vector2(index * (heartSize + heartSpacing), 0f);
            rt.localScale = Vector3.one;

            Image image = heartGo.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            image.color = Color.white;
            heartImages.Add(image);
        }

        for (int i = 0; i < heartImages.Count; i++)
        {
            heartImages[i].gameObject.SetActive(i < heartCount);
            if (i < heartCount)
            {
                RectTransform rt = heartImages[i].rectTransform;
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.sizeDelta = new Vector2(heartSize, heartSize);
                rt.anchoredPosition = new Vector2(i * (heartSize + heartSpacing), 0f);
                rt.localScale = Vector3.one;
            }
        }
    }
}
