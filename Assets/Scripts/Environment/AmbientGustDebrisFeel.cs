using UnityEngine;

// Feel-only: one grit / dry-grass bit slides with the gust, optional tumble frames, then fades out.
// Used by AmbientGustTumble (long life, off-screen) and AmbientGustTuftBit (short life).
[RequireComponent(typeof(SpriteRenderer))]
public class AmbientGustDebrisFeel : MonoBehaviour
{
    [SerializeField] private Sprite[] tumbleFrames;
    [SerializeField] private float framesPerSecond = 8f;
    [SerializeField] private float lifetime;
    [SerializeField] private float fadeOutDuration = 0.25f;

    private SpriteRenderer spriteRenderer;
    private Camera viewCamera;
    private Color baseColor;
    private int directionSign;
    private float speedX;
    private float speedY;
    private Vector3 logicalPosition;
    private float age;
    private float frameTimer;
    private int frameIndex;
    private bool launched;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void Launch(Vector2 worldPosition, int directionSign, float speedX, float speedY, Camera viewCamera)
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseColor = spriteRenderer.color;
        }

        this.directionSign = directionSign < 0 ? -1 : 1;
        this.speedX = speedX;
        this.speedY = speedY;
        this.viewCamera = viewCamera;
        age = 0f;
        frameTimer = 0f;

        spriteRenderer.flipX = this.directionSign < 0;
        spriteRenderer.color = baseColor;

        if (tumbleFrames != null && tumbleFrames.Length > 0)
        {
            frameIndex = Random.Range(0, tumbleFrames.Length);
            spriteRenderer.sprite = tumbleFrames[frameIndex];
        }

        logicalPosition = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
        transform.position = PixelSnap.Snap(logicalPosition);
        launched = true;
    }

    private void Update()
    {
        if (!launched)
        {
            return;
        }

        age += Time.deltaTime;

        logicalPosition.x += directionSign * speedX * Time.deltaTime;
        logicalPosition.y += speedY * Time.deltaTime;
        transform.position = PixelSnap.Snap(logicalPosition);

        AdvanceTumbleFrame();
        ApplyFade();

        if (lifetime > 0f && age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        if (viewCamera != null && IsFullyPastView())
        {
            Destroy(gameObject);
        }
    }

    private void AdvanceTumbleFrame()
    {
        if (tumbleFrames == null || tumbleFrames.Length < 2 || framesPerSecond <= 0f)
        {
            return;
        }

        frameTimer += Time.deltaTime;
        float frameDuration = 1f / framesPerSecond;
        if (frameTimer < frameDuration)
        {
            return;
        }

        frameTimer -= frameDuration;
        frameIndex = (frameIndex + 1) % tumbleFrames.Length;
        spriteRenderer.sprite = tumbleFrames[frameIndex];
    }

    private void ApplyFade()
    {
        if (lifetime <= 0f || fadeOutDuration <= 0f)
        {
            return;
        }

        float fadeStart = lifetime - fadeOutDuration;
        if (age < fadeStart)
        {
            spriteRenderer.color = baseColor;
            return;
        }

        float t = Mathf.InverseLerp(lifetime, fadeStart, age);
        Color faded = baseColor;
        faded.a = baseColor.a * t;
        spriteRenderer.color = faded;
    }

    private bool IsFullyPastView()
    {
        Bounds bounds = spriteRenderer.bounds;
        float halfHeight = viewCamera.orthographicSize;
        float halfWidth = halfHeight * viewCamera.aspect;
        Vector3 camPos = viewCamera.transform.position;
        float viewMinX = camPos.x - halfWidth;
        float viewMaxX = camPos.x + halfWidth;

        if (directionSign > 0)
        {
            return bounds.min.x > viewMaxX;
        }

        return bounds.max.x < viewMinX;
    }
}
