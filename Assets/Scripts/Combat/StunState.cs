using System;
using UnityEngine;

// Shared gameplay on victims that can be stunned. Apply refreshes duration (no intensity stack).
// Orchestrators (EnemyCombat, etc.) read IsStunned and skip move/attack.
// Feel (StunStarsFeel) listens to StunnedChanged — never writes stun here.
public class StunState : MonoBehaviour
{
    private float stunnedUntil;
    private bool wasStunned;

    public bool IsStunned => Time.time < stunnedUntil;

    // true = became stunned, false = stun ended.
    public event Action<bool> StunnedChanged;

    private void OnDisable()
    {
        stunnedUntil = 0f;
        NotifyIfChanged();
    }

    private void Update()
    {
        NotifyIfChanged();
    }

    // Extends/refreshes so a second special on the same target restarts the window.
    public void Apply(float duration)
    {
        if (duration <= 0f) return;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);
        NotifyIfChanged();
    }

    private void NotifyIfChanged()
    {
        bool now = IsStunned;
        if (now == wasStunned) return;
        wasStunned = now;
        StunnedChanged?.Invoke(now);
    }
}
