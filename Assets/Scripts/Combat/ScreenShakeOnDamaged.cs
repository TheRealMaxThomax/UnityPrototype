using UnityEngine;

// Feel-only: shakes the camera when this actor's Health.Damaged fires.
// Mount on Player (player-hit feedback only for now). Never writes gameplay truth.
[RequireComponent(typeof(Health))]
public class ScreenShakeOnDamaged : MonoBehaviour
{
    [SerializeField] private CameraShake cameraShake;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (cameraShake == null && Camera.main != null)
        {
            cameraShake = Camera.main.GetComponent<CameraShake>();
        }

        if (cameraShake == null)
        {
            Debug.LogWarning(
                $"ScreenShakeOnDamaged on '{name}' found no CameraShake — add CameraShake to Main Camera " +
                "or assign the Camera Shake slot in the Inspector.",
                this);
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += HandleDamaged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= HandleDamaged;
        }
    }

    private void HandleDamaged(float amount, Vector2? hitSourceWorldPosition)
    {
        if (cameraShake == null) return;
        cameraShake.Play();
    }
}
