using UnityEngine;

// Feel-only: a gust event (overlapping streaks for a few seconds) then a long quiet gap.
// Exposes SampleWindLean for LongGrassFeel. Never writes gameplay.
public class AmbientGustFeel : MonoBehaviour
{
    private enum WindDirection { Right, Left, RandomEachGust }

    [SerializeField] private GameObject streakPrefab;
    [SerializeField] private GameObject tumblePrefab;
    [SerializeField] private GameObject tuftBitPrefab;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private WindDirection windDirection = WindDirection.RandomEachGust;
    [SerializeField] private float quietMin = 20f;
    [SerializeField] private float quietMax = 30f;
    [SerializeField] private float gustDurationMin = 5f;
    [SerializeField] private float gustDurationMax = 10f;
    [SerializeField] private float streakGapMin = 0.35f;
    [SerializeField] private float streakGapMax = 0.8f;
    [SerializeField] private float streakSpeed = 10f;
    [SerializeField] private float tumbleSpeed = 8f;
    [SerializeField] private float tumbleGapMin = 1.2f;
    [SerializeField] private float tumbleGapMax = 2.2f;
    [SerializeField] private int tuftBitCountMin = 2;
    [SerializeField] private int tuftBitCountMax = 4;
    [SerializeField] private float tuftBitSpeedMin = 5f;
    [SerializeField] private float tuftBitSpeedMax = 8f;
    [SerializeField] private float spawnPaddingWorldUnits = 8f;
    [SerializeField] private float verticalInsetWorldUnits = 1f;
    [SerializeField] private float grassShakeFrequency = 14f;
    [SerializeField] private float grassShakeAmount = 0.25f;
    [SerializeField] private AudioClip windSfx;
    [SerializeField] [Range(0f, 1f)] private float windSfxVolume = 0.35f;
    [SerializeField] private float windSfxFadeIn = 2f;
    [SerializeField] private float windSfxFadeOut = 2f;
    [SerializeField] private float windSfxStartOffsetMax = 3f;

    private static AmbientGustFeel active;

    private float quietTimer;
    private float gustTimeLeft;
    private float gustTimeTotal;
    private float streakSpawnTimer;
    private float tumbleSpawnTimer;
    private int directionSign;
    private float frontX;
    private float trailX;
    private bool trailing;
    private float strength;
    private bool gusting;
    private AudioSource windSource;
    private float windElapsed;
    private bool warnedMissingPrefab;
    private bool warnedMissingCamera;
    private bool warnedMissingTuftBit;
    private bool warnedMissingWindSource;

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

        windSource = GetComponent<AudioSource>();
        if (windSource == null)
        {
            if (!warnedMissingWindSource)
            {
                warnedMissingWindSource = true;
                Debug.LogWarning(
                    $"AmbientGustFeel on '{name}' needs an AudioSource — Add Component → Audio Source " +
                    "(Play On Awake off, Loop off). Then drag Assets/Audio/SFX/Environment/wind into Wind Sfx.",
                    this);
            }
        }
        else
        {
            windSource.playOnAwake = false;
            windSource.loop = false;
            windSource.spatialBlend = 0f;
        }
    }

    private void OnEnable()
    {
        active = this;
        quietTimer = Random.Range(quietMin, quietMax);
        gusting = false;
        trailing = false;
        strength = 0f;
    }

    private void OnDisable()
    {
        if (active == this)
        {
            active = null;
        }

        gusting = false;
        trailing = false;
        strength = 0f;
        StopWindSfx();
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
        ApplyWindSfxVolume();

        // Near the end a trailing edge sweeps in from the side the wind came from, so the grass
        // relaxes as a wave (same direction + speed as the front) instead of all at once.
        // Capped at 60% of the gust so a wide (zoomed-out) view can't start the sweep at once and leave no wind at all;
        // in that case the gust just runs a little long until the sweep has crossed the view.
        if (!trailing && gustTimeLeft <= Mathf.Min(SweepDuration(), gustTimeTotal * 0.6f))
        {
            BeginTrailingEdge();
        }

        if (trailing)
        {
            trailX += directionSign * streakSpeed * Time.deltaTime;
        }

        streakSpawnTimer -= Time.deltaTime;
        tumbleSpawnTimer -= Time.deltaTime;
        if (gustTimeLeft > 0f && streakSpawnTimer <= 0f)
        {
            SpawnStreak();
            streakSpawnTimer = Random.Range(streakGapMin, streakGapMax);
        }

        if (gustTimeLeft > 0f && tumblePrefab != null && tumbleSpawnTimer <= 0f)
        {
            SpawnTumble();
            tumbleSpawnTimer = Random.Range(tumbleGapMin, tumbleGapMax);
        }

        if (trailing && TrailingEdgePassedView())
        {
            gusting = false;
            trailing = false;
            strength = 0f;
            StopWindSfx();
            quietTimer = Random.Range(quietMin, quietMax);
        }
    }

    // How long the trailing edge needs to cross the whole view (plus padding both sides) at the front's speed.
    private float SweepDuration()
    {
        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        return 2f * (halfWidth + spawnPaddingWorldUnits) / Mathf.Max(0.01f, streakSpeed);
    }

    // Trailing edge starts off-screen on the entry side, exactly where the front began.
    private void BeginTrailingEdge()
    {
        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        float camX = viewCamera.transform.position.x;
        trailX = directionSign > 0
            ? camX - halfWidth - spawnPaddingWorldUnits
            : camX + halfWidth + spawnPaddingWorldUnits;
        trailing = true;
    }

    private bool TrailingEdgePassedView()
    {
        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        float camX = viewCamera.transform.position.x;
        return directionSign > 0
            ? trailX > camX + halfWidth + spawnPaddingWorldUnits
            : trailX < camX - halfWidth - spawnPaddingWorldUnits;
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

        // Behind the trailing edge the wind has already passed — this tuft relaxes (LongGrassFeel eases it back).
        if (active.trailing)
        {
            if (active.directionSign > 0 && worldPos.x < active.trailX)
            {
                return 0f;
            }

            if (active.directionSign < 0 && worldPos.x > active.trailX)
            {
                return 0f;
            }
        }

        float shake = 1f + Mathf.Sin(Time.time * active.grassShakeFrequency + worldPos.x * 3f)
            * active.grassShakeAmount;
        return -active.directionSign * active.strength * shake * maxLeanAngle;
    }

    // Called by LongGrassFeel the first frame a tuft is reached by the gust front.
    public static void KickTuftBits(Vector3 tuftWorldPos)
    {
        if (active == null)
        {
            return;
        }

        active.SpawnTuftBits(tuftWorldPos);
    }

    private void BeginGust()
    {
        bool blowLeft = windDirection == WindDirection.Left
            || (windDirection == WindDirection.RandomEachGust && Random.value < 0.5f);

        directionSign = blowLeft ? -1 : 1;
        gustTimeLeft = Random.Range(gustDurationMin, gustDurationMax);
        gustTimeTotal = gustTimeLeft;
        gusting = true;
        trailing = false;
        strength = 1f;
        streakSpawnTimer = 0f;
        tumbleSpawnTimer = Random.Range(tumbleGapMin, tumbleGapMax) * 0.4f;

        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        float camX = viewCamera.transform.position.x;
        frontX = directionSign > 0
            ? camX - halfWidth - spawnPaddingWorldUnits
            : camX + halfWidth + spawnPaddingWorldUnits;

        PlayWindSfx();
    }

    private void PlayWindSfx()
    {
        if (windSource == null || windSfx == null)
        {
            return;
        }

        windSource.clip = windSfx;
        windSource.time = Random.Range(0f, windSfxStartOffsetMax);
        windSource.volume = 0f;
        windElapsed = 0f;
        windSource.Play();
    }

    private void ApplyWindSfxVolume()
    {
        if (windSource == null || !windSource.isPlaying)
        {
            return;
        }

        windElapsed += Time.deltaTime;

        float fadeIn = windSfxFadeIn > 0f
            ? Mathf.Clamp01(windElapsed / windSfxFadeIn)
            : 1f;
        float fadeOut = windSfxFadeOut > 0f
            ? Mathf.Clamp01(gustTimeLeft / windSfxFadeOut)
            : 1f;
        windSource.volume = windSfxVolume * fadeIn * fadeOut;
    }

    private void StopWindSfx()
    {
        if (windSource == null)
        {
            return;
        }

        windSource.Stop();
        windSource.volume = windSfxVolume;
        windElapsed = 0f;
    }

    private void SpawnStreak()
    {
        Vector2 spawnPosition = RandomEdgeSpawn();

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

    private void SpawnTumble()
    {
        Vector2 spawnPosition = RandomEdgeSpawn();
        LaunchDebris(tumblePrefab, spawnPosition, tumbleSpeed, Random.Range(-0.4f, 0.4f), viewCamera);
    }

    private void SpawnTuftBits(Vector3 tuftWorldPos)
    {
        if (tuftBitPrefab == null)
        {
            if (!warnedMissingTuftBit)
            {
                warnedMissingTuftBit = true;
                Debug.LogWarning(
                    $"AmbientGustFeel on '{name}' has no Tuft Bit Prefab — drag Prefabs/Environment/Gust/AmbientGustTuftBit into that slot.",
                    this);
            }

            return;
        }

        int count = Random.Range(tuftBitCountMin, tuftBitCountMax + 1);
        for (int i = 0; i < count; i++)
        {
            Vector2 spawnPosition = new Vector2(
                tuftWorldPos.x + Random.Range(-0.2f, 0.2f),
                tuftWorldPos.y + Random.Range(0.1f, 0.45f));
            float speedX = Random.Range(tuftBitSpeedMin, tuftBitSpeedMax);
            float speedY = Random.Range(0.4f, 1.6f);
            LaunchDebris(tuftBitPrefab, PixelSnap.Snap(spawnPosition), speedX, speedY, viewCamera);
        }
    }

    private Vector2 RandomEdgeSpawn()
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

        return PixelSnap.Snap(new Vector2(spawnX, spawnY));
    }

    private void LaunchDebris(GameObject prefab, Vector2 spawnPosition, float speedX, float speedY, Camera cam)
    {
        GameObject instance = Instantiate(prefab, spawnPosition, Quaternion.identity);
        AmbientGustDebrisFeel debrisFeel = instance.GetComponent<AmbientGustDebrisFeel>();
        if (debrisFeel == null)
        {
            Debug.LogWarning(
                $"AmbientGustFeel spawned '{prefab.name}' but it has no AmbientGustDebrisFeel — add that script to the debris prefab.",
                this);
            Destroy(instance);
            return;
        }

        debrisFeel.Launch(spawnPosition, directionSign, speedX, speedY, cam);
    }
}
