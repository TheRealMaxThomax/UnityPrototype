using UnityEngine;

// Presentation-only: follows the player and clamps to the room's bounds so a wider screen
// (Crop Frame = None on the Pixel Perfect Camera reveals more world on wide aspect ratios)
// never shows space outside the painted room. Reads Target's position only, never writes
// gameplay truth — passive single-file exception (no input layer, and this script IS the
// feel/presentation layer, so there's nothing further to plumb into).
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 boundsMin;
    [SerializeField] private Vector2 boundsMax;

    private Camera cam;
    private CameraShake cameraShake;
    private bool warnedNoBounds;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cameraShake = GetComponent<CameraShake>();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning($"CameraFollow on '{name}' has no Target assigned — drag the Player into " +
                "the Target slot in the Inspector.", this);
            return;
        }

        Vector3 desired = new Vector3(target.position.x, target.position.y, transform.position.z);
        Vector3 shakeOffset = cameraShake != null ? cameraShake.Offset : Vector3.zero;

        // Bounds left at their default (both zero) means "not set up yet" — follow without
        // clamping rather than snapping the camera to the origin.
        if (boundsMin == boundsMax)
        {
            if (!warnedNoBounds)
            {
                Debug.LogWarning($"CameraFollow on '{name}' has no room bounds set (Bounds Min/Max are " +
                    $"both {boundsMin}) — following with no clamping. Set Bounds Min/Max once the room " +
                    "is painted.", this);
                warnedNoBounds = true;
            }

            transform.position = desired + shakeOffset;
            return;
        }

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float clampedX = ClampAxis(desired.x, boundsMin.x, boundsMax.x, halfWidth);
        float clampedY = ClampAxis(desired.y, boundsMin.y, boundsMax.y, halfHeight);

        transform.position = new Vector3(clampedX, clampedY, desired.z) + shakeOffset;
    }

    // Clamps the camera's center along one axis so its view never extends past [min, max].
    // If the room is narrower than the camera's current view, centers on the room instead of
    // clamping to a range that no longer makes sense.
    private static float ClampAxis(float desired, float min, float max, float halfExtent)
    {
        float roomSize = max - min;
        if (roomSize < halfExtent * 2f)
        {
            return (min + max) * 0.5f;
        }

        return Mathf.Clamp(desired, min + halfExtent, max - halfExtent);
    }
}
