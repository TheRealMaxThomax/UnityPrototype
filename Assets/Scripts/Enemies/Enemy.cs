using System.Collections;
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
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>(true))
        {
            col.enabled = false;
        }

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

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null) return;

        KnockbackVictimLock knockLock = GetComponent<KnockbackVictimLock>();
        if (knockLock != null && knockLock.IsActive)
        {
            StartCoroutine(DisableRigidbodyAfterKnockback(rb, knockLock));
        }
        else
        {
            DisableRigidbody(rb);
        }
    }

    private IEnumerator DisableRigidbodyAfterKnockback(Rigidbody2D rb, KnockbackVictimLock knockLock)
    {
        while (knockLock != null && knockLock.IsActive)
        {
            yield return null;
        }

        if (rb != null)
        {
            DisableRigidbody(rb);
        }
    }

    private static void DisableRigidbody(Rigidbody2D rb)
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }
}
