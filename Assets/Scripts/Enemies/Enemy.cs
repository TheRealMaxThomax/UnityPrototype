using UnityEngine;

// Orchestrator for a regular enemy actor. Phase 1: no movement, no attacking back —
// just reacts to death. Gameplay truth only; presentation (death VFX/SFX) will read
// Health.Died from its own script later rather than living here.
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
