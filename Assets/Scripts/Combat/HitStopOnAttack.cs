using UnityEngine;

// Feel-only: local hit-stop on attacker + victim only (never timeScale / whole game).
// After a successful hit, orchestrators call Play(victim) — freezes both actors' HitStopLock.
// Sparks and other world actors keep playing so swarm combat doesn't stutter globally.
public class HitStopOnAttack : MonoBehaviour
{
    [SerializeField] private float duration = 0.05f;

    private HitStopLock selfLock;
    private bool warnedMissingSelfLock;

    private void Awake()
    {
        selfLock = GetComponent<HitStopLock>();
    }

    public void Play(Health victim)
    {
        if (duration <= 0f || victim == null) return;

        if (selfLock == null)
        {
            if (!warnedMissingSelfLock)
            {
                warnedMissingSelfLock = true;
                Debug.LogWarning(
                    $"HitStopOnAttack on '{name}' needs a HitStopLock on this GameObject — " +
                    "add HitStopLock so this attacker can freeze on hit.",
                    this);
            }
        }
        else
        {
            selfLock.Freeze(duration);
        }

        HitStopLock victimLock = victim.GetComponent<HitStopLock>();
        if (victimLock != null)
        {
            victimLock.Freeze(duration);
        }
    }
}
