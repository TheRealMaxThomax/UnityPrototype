using UnityEngine;

// Orchestrator for a regular enemy actor: reacts to death only.
// Movement + chase/telegraph/strike live on EnemyCombat. Presentation reads Health.Died
// via DeathFeel (flash → squash → fade).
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
        DisableCombatBody();

        DeathFeel deathFeel = GetComponent<DeathFeel>();
        float delay = deathFeel != null ? deathFeel.SequenceDuration : 0f;
        if (delay > 0f)
        {
            Destroy(gameObject, delay);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void DisableCombatBody()
    {
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>(true))
        {
            col.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }
}
