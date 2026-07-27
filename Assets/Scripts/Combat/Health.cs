using System;
using UnityEngine;

// Shared gameplay-truth component for any actor (player, minion, enemy, boss): plain
// numeric current/max HP plus damage/heal methods. Presentation (hearts, bars, damage
// flashes) reads HealthChanged / Damaged / Died — display conventions never live here (Section 5.1).
// Optional invulnerabilityDuration (0 = off) grants a brief post-hit window that ignores
// further damage — used on Player (~0.5s); leave 0 on minions/enemies.
// Combat amounts are whole numbers only: half-up round (≥.5 up, <.5 down) before apply.
public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 10f;
    [Tooltip("Seconds of invulnerability after a hit that applies damage. 0 = none.")]
    [SerializeField] private float invulnerabilityDuration = 0f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0f;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    public event Action<float, float> HealthChanged; // (current, max)
    // amount applied, optional world-space hit source (attacker position) for feel facing
    public event Action<float, Vector2?> Damaged;
    public event Action Died;

    private float invulnerableUntil;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, RoundCombatAmount(maxHealth));
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        TakeDamage(amount, null);
    }

    public void TakeDamage(float amount, Vector2 hitSourceWorldPosition)
    {
        TakeDamage(amount, (Vector2?)hitSourceWorldPosition);
    }

    private void TakeDamage(float amount, Vector2? hitSourceWorldPosition)
    {
        if (IsDead || amount <= 0f || IsInvulnerable) return;

        float whole = RoundCombatAmount(amount);
        if (whole <= 0f) return;

        float before = CurrentHealth;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - whole);
        float applied = before - CurrentHealth;

        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        if (applied > 0f)
        {
            Damaged?.Invoke(applied, hitSourceWorldPosition);
            if (invulnerabilityDuration > 0f)
            {
                invulnerableUntil = Time.time + invulnerabilityDuration;
            }
        }

        if (CurrentHealth <= 0f)
        {
            Died?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        float whole = RoundCombatAmount(amount);
        if (whole <= 0f) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + whole);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    // Extends invulnerability to at least now + duration (dodge i-frames, etc.).
    // Does not shorten an existing longer window (e.g. post-hit 0.5s).
    public void GrantInvulnerability(float duration)
    {
        if (duration <= 0f) return;
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + duration);
    }

    // Half-up for positive combat amounts: 1.4 → 1, 1.5 → 2. No fractional HP in combat.
    public static float RoundCombatAmount(float amount)
    {
        if (amount <= 0f) return 0f;
        return Mathf.Floor(amount + 0.5f);
    }
}
