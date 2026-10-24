using UnityEngine;

// Feel-only: a gust event (overlapping streaks for a few seconds) then a long quiet gap.
// Exposes SampleWindLean for LongGrassFeel. Never writes gameplay.
public class AmbientGustFeel : MonoBehaviour
{
    private enum WindDirection { Right, Left, RandomEachGust }

    [SerializeField] private GameObject streakPrefab;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private WindDirection windDirection = WindDirection.RandomEachGust;
    [SerializeField] private float quietMin = 20f;
    [SerializeField] private float quietMax = 30f;
    [SerializeField] private float gustDurationMin = 5f;
    [SerializeField] private float gustDurationMax = 10f;
    [SerializeField] private float streakGapMin = 0.35f;
    [SerializeField] private float streakGapMax = 0.8f;
    [SerializeField] private float streakSpeed = 10f;
    [SerializeField] private float spawnPaddingWorldUnits = 8f;
    [SerializeField] private float verticalInsetWorldUnits = 1f;
    [SerializeField] private float grassShakeFrequency = 14f;
    [SerializeField] private float grassShakeAmount = 0.25f;

    private static AmbientGustFeel active;

    private float quietTimer;
    private float gustTimeLeft;
    private float streakSpawnTimer;
    private int directionSign;
    private float frontX;
    private float strength;
    private bool gusting;
    private bool warnedMissingPrefab;
    private bool warnedMissingCamera;

    private void Awake()
    {
        if (viewCamera == null)
        {
            viewCamera = GetComponentInParent<Camera>();
        }

        if (viewCamera == null)
        {
            viewCamera = Camera.main;
        }
    }

    private void OnEnable()
    {
        active = this;
        quietTimer = Random.Range(quietMin, quietMax);
        gusting = false;
        strength = 0f;
    }

    private void OnDisable()
    {
        if (active == this)
        {
            active = null;
        }

        gusting = false;
        strength = 0f;
    }

    private void Update()
    {
        if (streakPrefab == null || viewCamera == null)
        {
            if (streakPrefab == null && !warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning(
                    $"AmbientGustFeel on '{name}' has no Streak Prefab — drag Prefabs/Environment/Gust/AmbientGustStreak into that slot.",
                    this);
            }

            if (viewCamera == null && !warnedMissingCamera)
            {
                warnedMissingCamera = true;
                Debug.LogWarning(
                    $"AmbientGustFeel on '{name}' has no View Camera — assign Main Camera or parent this under the camera.",
                    this);
            }

            return;
        }

        if (!gusting)
        {
            quietTimer -= Time.deltaTime;
            if (quietTimer <= 0f)
            {
                BeginGust();
            }

            return;
        }

        gustTimeLeft -= Time.deltaTime;
        frontX += directionSign * streakSpeed * Time.deltaTime;
        strength = gustTimeLeft > 0.35f ? 1f : Mathf.Clamp01(gustTimeLeft / 0.35f);

        streakSpawnTimer -= Time.deltaTime;
        if (gustTimeLeft > 0f && streakSpawnTimer <= 0f)
        {
            SpawnStreak();
            streakSpawnTimer = Random.Range(streakGapMin, streakGapMax);
        }

        if (gustTimeLeft <= 0f && strength <= 0f)
        {
            gusting = false;
            quietTimer = Random.Range(quietMin, quietMax);
        }
    }

    // Signed lean in degrees for a tuft at worldPos. 0 if no gust or the front hasn't reached it yet.
    public static float SampleWindLean(Vector3 worldPos, float maxLeanAngle)
    {
        if (active == null || !active.gusting || active.strength <= 0f)
        {
            return 0f;
        }

        if (active.directionSign > 0 && worldPos.x > active.frontX)
        {
            return 0f;
        }

        if (active.directionSign < 0 && worldPos.x < active.frontX)
        {
            return 0f;
        }

        float shake = 1f + Mathf.Sin(Time.time * active.grassShakeFrequency + worldPos.x * 3f)
            * active.grassShakeAmount;
        return -active.directionSign * active.strength * shake * maxLeanAngle;
    }

    private void BeginGust()
    {
        bool blowLeft = windDirection == WindDirection.Left
            || (windDirection == WindDirection.RandomEachGust && Random.value < 0.5f);

        directionSign = blowLeft ? -1 : 1;
        gustTimeLeft = Random.Range(gustDurationMin, gustDurationMax);
        gusting = true;
        strength = 1f;
        streakSpawnTimer = 0f;

        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        float camX = viewCamera.transform.position.x;
        frontX = directionSign > 0
            ? camX - halfWidth - spawnPaddingWorldUnits
            : camX + halfWidth + spawnPaddingWorldUnits;
    }

    private void SpawnStreak()
    {
        float halfHeight = viewCamera.orthographicSize;
        float halfWidth = halfHeight * viewCamera.aspect;
        Vector3 camPos = viewCamera.transform.position;

        float minY = camPos.y - halfHeight + verticalInsetWorldUnits;
        float maxY = camPos.y + halfHeight - verticalInsetWorldUnits;
        float spawnY = Random.Range(minY, maxY);

        float spawnX = directionSign > 0
            ? camPos.x - halfWidth - spawnPaddingWorldUnits
            : camPos.x + halfWidth + spawnPaddingWorldUnits;

        Vector2 spawnPosition = PixelSnap.Snap(new Vector2(spawnX, spawnY));

        GameObject instance = Instantiate(streakPrefab, spawnPosition, Quaternion.identity);
        AmbientGustStreakFeel streakFeel = instance.GetComponent<AmbientGustStreakFeel>();
        if (streakFeel == null)
        {
            Debug.LogWarning(
                $"AmbientGustFeel spawned '{streakPrefab.name}' but it has no AmbientGustStreakFeel — add that script to the streak prefab.",
                this);
            Destroy(instance);
            return;
        }

        streakFeel.Launch(spawnPosition, directionSign, streakSpeed, viewCamera);
    }
}
