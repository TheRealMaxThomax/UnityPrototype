using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Feel-only: ground feedback for move orders. Reads MinionCommandManager.MoveCommandIssued, never writes
// gameplay truth.
//  - Move marker: ONE marker (an X sprite) that jumps to the latest destination, stays solid while the click is
//    held, then fades out. Click outside Reach = the marker sits on the rim point minions actually head to.
//  - Rim echo: a quick pop-and-fade pulse at the rim point, only when the click was cut off by Reach.
//    Throttled so holding the click outside Reach doesn't spam it.
// Both prefabs just need a SpriteRenderer (the same X prefab can fill both slots). The script drives the
// fade/pop, so no Animator or clip is needed.
// Body flash on a dropped target = MinionLeashFeel (separate; untouched).
public class MinionCommandFeel : MonoBehaviour
{
    [SerializeField] private MinionCommandManager manager;

    [Header("Move marker")]
    [Tooltip("Prefab with a SpriteRenderer (the X). One instance is created and reused.")]
    [SerializeField] private GameObject moveMarkerPrefab;
    [Tooltip("Seconds the marker stays fully visible after the latest command (a held click counts as a new command every frame).")]
    [SerializeField] private float markerHoldSeconds = 0.3f;
    [Tooltip("Seconds the marker then takes to fade out.")]
    [SerializeField] private float markerFadeSeconds = 0.4f;

    [Header("Rim echo (command cut off by Reach)")]
    [Tooltip("Prefab with a SpriteRenderer. Spawned at the rim point when the click was outside Reach. Can be the same prefab as the marker.")]
    [SerializeField] private GameObject rimEchoPrefab;
    [Tooltip("Seconds the echo takes to grow and fade.")]
    [SerializeField] private float echoDuration = 0.35f;
    [Tooltip("Scale the echo grows to (starts at 1).")]
    [SerializeField] private float echoEndScale = 1.8f;
    [Tooltip("Minimum seconds between echoes while the click stays held outside Reach.")]
    [SerializeField] private float echoRepeatInterval = 0.5f;
    [Tooltip("Colour the echo shifts toward as it fades (e.g. red for a denied click). Alpha is ignored — the fade drives it. White = no tint change.")]
    [SerializeField] private Color echoTint = Color.white;

    [Header("Sorting")]
    [Tooltip("Applied to marker + echo. AmbientFX = over everything (same layer as the reach ring) so they're never hidden. Empty = keep the prefab's own.")]
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [Tooltip("Keep above the reach ring line (-1) so the marker/echo draw on top of it.")]
    [SerializeField] private int sortingOrder = 0;

    private GameObject markerInstance;
    private SpriteRenderer[] markerRenderers;
    private Color[] markerBaseColors;
    private float lastCommandTime = float.NegativeInfinity;
    private float lastEchoTime = float.NegativeInfinity;
    private readonly List<GameObject> activeEchoes = new List<GameObject>();
    private bool warnedMissingMarker;
    private bool warnedMissingEcho;

    private void Awake()
    {
        if (manager == null) manager = GetComponent<MinionCommandManager>();
        if (manager == null) manager = FindFirstObjectByType<MinionCommandManager>();

        if (manager == null)
        {
            Debug.LogWarning($"MinionCommandFeel on '{name}' found no MinionCommandManager — put this on the same " +
                "GameObject (CommandCentre) or assign the Manager slot. No move marker / rim echo until it exists.", this);
            enabled = false;
            return;
        }

        WarnIfSortingLayerMissing();
    }

    // The layer name is a plain text field: a typo (wrong capitals, extra space) silently drops the sprites
    // onto the Default layer, which draws under the ground — so they look like they vanished.
    private void WarnIfSortingLayerMissing()
    {
        if (string.IsNullOrEmpty(sortingLayerName)) return;

        foreach (SortingLayer layer in SortingLayer.layers)
        {
            if (layer.name == sortingLayerName) return;
        }

        Debug.LogWarning($"MinionCommandFeel on '{name}': Sorting Layer Name '{sortingLayerName}' doesn't match any " +
            "sorting layer (names are case-sensitive — the reach ring uses 'AmbientFX'). The marker/echo will draw " +
            "on the Default layer, usually hidden under the ground.", this);
    }

    private void OnEnable()
    {
        if (manager != null) manager.MoveCommandIssued += HandleMoveCommand;
    }

    private void OnDisable()
    {
        if (manager != null) manager.MoveCommandIssued -= HandleMoveCommand;

        StopAllCoroutines();
        foreach (GameObject echo in activeEchoes)
        {
            if (echo != null) Destroy(echo);
        }

        activeEchoes.Clear();

        if (markerInstance != null) markerInstance.SetActive(false);
    }

    private void OnDestroy()
    {
        if (markerInstance != null) Destroy(markerInstance);
    }

    private void Update()
    {
        if (markerInstance == null || !markerInstance.activeSelf) return;

        float sinceCommand = Time.time - lastCommandTime;
        float alpha = 1f;
        if (sinceCommand > markerHoldSeconds)
        {
            alpha = markerFadeSeconds > 0f ? 1f - (sinceCommand - markerHoldSeconds) / markerFadeSeconds : 0f;
        }

        if (alpha <= 0f)
        {
            markerInstance.SetActive(false);
            return;
        }

        SetMarkerAlpha(alpha);
    }

    private void HandleMoveCommand(Vector2 destination, bool wasClamped)
    {
        ShowMarker(destination);

        if (wasClamped && Time.time - lastEchoTime >= echoRepeatInterval)
        {
            lastEchoTime = Time.time;
            PlayEcho(destination);
        }
    }

    private void ShowMarker(Vector2 destination)
    {
        if (moveMarkerPrefab == null)
        {
            if (!warnedMissingMarker)
            {
                warnedMissingMarker = true;
                Debug.LogWarning($"MinionCommandFeel on '{name}' has no Move Marker Prefab — assign the X prefab " +
                    "or move orders show no marker.", this);
            }

            return;
        }

        if (markerInstance == null)
        {
            markerInstance = Instantiate(moveMarkerPrefab);
            markerRenderers = markerInstance.GetComponentsInChildren<SpriteRenderer>(true);
            markerBaseColors = new Color[markerRenderers.Length];
            for (int i = 0; i < markerRenderers.Length; i++)
            {
                markerBaseColors[i] = markerRenderers[i].color;
            }

            ApplySorting(markerRenderers);
        }

        lastCommandTime = Time.time;
        markerInstance.transform.position = destination;
        // Re-applied every click so changing the sorting layer/order in the Inspector takes effect right away.
        ApplySorting(markerRenderers);
        markerInstance.SetActive(true);
        SetMarkerAlpha(1f);
    }

    private void SetMarkerAlpha(float alpha)
    {
        for (int i = 0; i < markerRenderers.Length; i++)
        {
            Color c = markerBaseColors[i];
            c.a *= alpha;
            markerRenderers[i].color = c;
        }
    }

    private void PlayEcho(Vector2 rimPoint)
    {
        if (rimEchoPrefab == null)
        {
            if (!warnedMissingEcho)
            {
                warnedMissingEcho = true;
                Debug.LogWarning($"MinionCommandFeel on '{name}' has no Rim Echo Prefab — assign the echo prefab " +
                    "(can be the same X prefab) or clicks outside Reach show no echo.", this);
            }

            return;
        }

        GameObject echo = Instantiate(rimEchoPrefab, rimPoint, Quaternion.identity);
        activeEchoes.Add(echo);
        StartCoroutine(EchoRoutine(echo));
    }

    private IEnumerator EchoRoutine(GameObject echo)
    {
        SpriteRenderer[] renderers = echo.GetComponentsInChildren<SpriteRenderer>(true);
        Color[] baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].color;
        }

        ApplySorting(renderers);

        Vector3 startScale = echo.transform.localScale;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, echoDuration);

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            echo.transform.localScale = startScale * Mathf.Lerp(1f, echoEndScale, t);

            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = Color.Lerp(baseColors[i], echoTint, t);
                c.a = baseColors[i].a * (1f - t);
                renderers[i].color = c;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        activeEchoes.Remove(echo);
        Destroy(echo);
    }

    private void ApplySorting(SpriteRenderer[] renderers)
    {
        if (string.IsNullOrEmpty(sortingLayerName)) return;

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder = sortingOrder;
        }
    }
}
