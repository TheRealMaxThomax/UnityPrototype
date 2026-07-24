using UnityEngine;

// Feel-only: decaying random camera offset for hit feedback. Does not move the camera itself —
// CameraFollow reads Offset each LateUpdate and adds it after follow/clamp. Overlapping Play()
// calls restart the timer.
public class CameraShake : MonoBehaviour
{
    [SerializeField] private float intensity = 0.12f;
    [SerializeField] private float duration = 0.12f;

    public Vector3 Offset { get; private set; }

    private float remaining;

    public void Play()
    {
        if (duration <= 0f || intensity <= 0f)
        {
            Offset = Vector3.zero;
            remaining = 0f;
            return;
        }

        remaining = duration;
    }

    private void Update()
    {
        if (remaining <= 0f)
        {
            Offset = Vector3.zero;
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            Offset = Vector3.zero;
            return;
        }

        float strength = intensity * (remaining / duration);
        Offset = new Vector3(
            (Random.value * 2f - 1f) * strength,
            (Random.value * 2f - 1f) * strength,
            0f);
    }
}
