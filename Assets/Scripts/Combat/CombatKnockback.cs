using System.Collections;
using UnityEngine;

// Shared gameplay on the **attacker** (e.g. Stone): short scripted shove + optional knockup hop
// of a victim (not physics bowling). ApplyTo moves the victim's Rigidbody2D, writes their
// SpriteHopState parabola, and freezes their HitStopLock so AI doesn't steer against it.
// Victims need SpriteHopState (+ SpriteHopFeel + Visual child) for the air read — not this component.
public class CombatKnockback : MonoBehaviour
{
    [SerializeField] private float distance = 2.5f;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float knockupHeight = 1f;

    private Coroutine knockRoutine;
    private Rigidbody2D activeVictimRb;
    private SpriteHopState activeVictimHop;
    private KnockbackVictimLock activeVictimLock;

    private void OnDisable()
    {
        StopKnockAndClear();
    }

    // Shoves victim along direction using this component's distance / duration / knockupHeight.
    public void ApplyTo(Health victim, Vector2 direction)
    {
        ApplyTo(victim, direction, distance, duration, knockupHeight);
    }

    public void ApplyTo(Health victim, Vector2 direction, float shoveDistance, float shoveDuration, float hopHeight)
    {
        if (victim == null || victim.IsDead || shoveDistance <= 0f) return;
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
        shoveDuration = Mathf.Max(0.01f, shoveDuration);

        if (knockRoutine != null)
        {
            StopCoroutine(knockRoutine);
        }

        HitStopLock hitStopLock = victim.GetComponent<HitStopLock>();
        hitStopLock?.Freeze(shoveDuration);

        SpriteHopState victimHop = victim.GetComponent<SpriteHopState>();
        if (victimHop == null && hopHeight > 0f)
        {
            Debug.LogWarning(
                $"CombatKnockback on '{name}' shoved '{victim.name}' but that target has no SpriteHopState — " +
                "add SpriteHopState + SpriteHopFeel and a Visual child for knockup. Horizontal shove still applies.",
                victim);
        }

        KnockbackVictimLock knockbackLock = victim.GetComponent<KnockbackVictimLock>();
        if (knockbackLock == null)
        {
            knockbackLock = victim.gameObject.AddComponent<KnockbackVictimLock>();
        }

        knockRoutine = StartCoroutine(
            KnockRoutine(victimRb, victimHop, knockbackLock, direction, shoveDistance, shoveDuration, hopHeight));
    }

    private IEnumerator KnockRoutine(
        Rigidbody2D victimRb,
        SpriteHopState victimHop,
        KnockbackVictimLock victimLock,
        Vector2 direction,
        float shoveDistance,
        float shoveDuration,
        float hopHeight)
    {
        activeVictimRb = victimRb;
        activeVictimHop = victimHop;
        activeVictimLock = victimLock;
        victimLock?.Begin();
        Vector2 start = victimRb.position;
        Vector2 end = start + direction * shoveDistance;
        float elapsed = 0f;

        while (elapsed < shoveDuration)
        {
            if (victimRb == null)
            {
                break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / shoveDuration);
            float eased = 1f - (1f - t) * (1f - t);
            victimRb.linearVelocity = Vector2.zero;
            victimRb.MovePosition(Vector2.Lerp(start, end, eased));

            if (victimHop != null && hopHeight > 0f)
            {
                // Same parabola as Stone leap: 0 at start/end, peak mid-air.
                victimHop.SetHeight(hopHeight * 4f * t * (1f - t), hopHeight);
            }

            yield return null;
        }

        if (victimRb != null)
        {
            victimRb.MovePosition(end);
            victimRb.linearVelocity = Vector2.zero;
        }

        activeVictimHop?.Clear();
        victimLock?.End();
        activeVictimRb = null;
        activeVictimHop = null;
        activeVictimLock = null;
        knockRoutine = null;
    }

    private void StopKnockAndClear()
    {
        if (knockRoutine != null)
        {
            StopCoroutine(knockRoutine);
            knockRoutine = null;
        }

        activeVictimHop?.Clear();
        activeVictimHop = null;

        if (activeVictimRb != null)
        {
            activeVictimRb.linearVelocity = Vector2.zero;
            activeVictimRb = null;
        }

        activeVictimLock?.End();
        activeVictimLock = null;
    }
}
