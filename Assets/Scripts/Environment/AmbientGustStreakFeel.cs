using UnityEngine;

// Feel-only: one windgust sprite slides across the view on the pixel grid, then self-destructs.
// AmbientGustFeel spawns and calls Launch. Never writes gameplay.
[RequireComponent(typeof(SpriteRenderer))]
public class AmbientGustStreakFeel : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Camera viewCamera;
    private int directionSign;
    private float speedWorldUnitsPerSecond;
    private Vector3 logicalPosition;
    private bool launched;

    public void Launch(Vector2 worldPosition, int directionSign, float speedWorldUnitsPerSecond, Camera viewCamera)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        this.directionSign = directionSign < 0 ? -1 : 1;
        this.speedWorldUnitsPerSecond = speedWorldUnitsPerSecond;
        this.viewCamera = viewCamera;

        spriteRenderer.flipX = this.directionSign < 0;
        logicalPosition = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
        transform.position = PixelSnap.Snap(logicalPosition);
        launched = true;
    }

    private void Update()
    {
        if (!launched || viewCamera == null)
        {
            return;
        }

        logicalPosition.x += directionSign * speedWorldUnitsPerSecond * Time.deltaTime;
        transform.position = PixelSnap.Snap(logicalPosition);

        if (IsFullyPastView())
        {
            Destroy(gameObject);
        }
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
