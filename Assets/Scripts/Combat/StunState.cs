using UnityEngine;

// Shared gameplay on victims that can be stunned. Apply refreshes duration (no intensity stack).
// Orchestrators (EnemyCombat, etc.) read IsStunned and skip move/attack. No VFX here — stars later.
public class StunState : MonoBehaviour
{
    private float stunnedUntil;

    public bool IsStunned => Time.time < stunnedUntil;

    private void OnDisable()
    {
        stunnedUntil = 0f;
    }

    // Extends/refreshes so a second special on the same target restarts the window.
    public void Apply(float duration)
    {
        if (duration <= 0f) return;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);
    }
}
