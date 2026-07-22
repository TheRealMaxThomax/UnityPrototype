using UnityEngine;

// Orchestrator for a regular enemy actor: reacts to death only.
// Movement + chase/telegraph/strike live on EnemyCombat. Presentation
// (death VFX/SFX) will read Health.Died from its own script later.
[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    private void HandleDied()
    {
        Destroy(gameObject);
    }
}
