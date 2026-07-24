using System.Collections;
using UnityEngine;

// Shared gameplay on the **attacker** (e.g. Stone): short scripted shove of a victim
// (not physics bowling). ApplyTo moves the victim's Rigidbody2D and freezes their
// HitStopLock for the shove so their AI doesn't steer against it. Victims do not need
// this component — only attackers that deal knockback.
public class CombatKnockback : MonoBehaviour
{
    private Coroutine knockRoutine;
    private Rigidbody2D activeVictimRb;

    private void OnDisable()
    {
        StopKnockAndClear();
    }

    // Shoves victim along direction by distance over duration (world units / seconds).
    public void ApplyTo(Health victim, Vector2 direction, float distance, float duration)
    {
        if (victim == null || victim.IsDead || distance <= 0f) return;
        if (direction.sqrMagnitude < 0.0001f) return;

        Rigidbody2D victimRb = victim.GetComponent<Rigidbody2D>();
        if (victimRb == null)
        {
            Debug.LogWarning(
                $"CombatKnockback on '{name}' can't shove '{victim.name}' — that target needs a Rigidbody2D.",
                victim);
            return;
        }

        direction.Normalize();
        duration = Mathf.Max(0.01f, duration);

        if (knockRoutine != null)
        {
            StopCoroutine(knockRoutine);
        }

        // Hold victim AI/anim for the full shove (extends any shorter impact hit-stop).
        HitStopLock victimLock = victim.GetComponent<HitStopLock>();
        victimLock?.Freeze(duration);

        knockRoutine = StartCoroutine(KnockRoutine(victimRb, direction, distance, duration));
    }

    private IEnumerator KnockRoutine(Rigidbody2D victimRb, Vector2 direction, float distance, float duration)
    {
        activeVictimRb = victimRb;
        Vector2 start = victimRb.position;
        Vector2 end = start + direction * distance;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (victimRb == null)
            {
                break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Ease-out so the shove reads hard at the start.
            float eased = 1f - (1f - t) * (1f - t);
            victimRb.linearVelocity = Vector2.zero;
            victimRb.MovePosition(Vector2.Lerp(start, end, eased));
            yield return null;
        }

        if (victimRb != null)
        {
            victimRb.MovePosition(end);
            victimRb.linearVelocity = Vector2.zero;
        }

        activeVictimRb = null;
        knockRoutine = null;
    }

    private void StopKnockAndClear()
    {
        if (knockRoutine != null)
        {
            StopCoroutine(knockRoutine);
            knockRoutine = null;
        }

        if (activeVictimRb != null)
        {
            activeVictimRb.linearVelocity = Vector2.zero;
            activeVictimRb = null;
        }
    }
}
