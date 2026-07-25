using System;
using UnityEngine;

// Gameplay: per-minion special charge from basic hits. IsReady when full; Consume on special start.
// Feel (ready outline) reads IsReady / ReadyChanged — never writes charge here.
public class MinionSpecialCharge : MonoBehaviour
{
    [SerializeField] private int hitsToFull = 10;

    private int currentHits;

    public int CurrentHits => currentHits;
    public int HitsToFull => Mathf.Max(1, hitsToFull);
    public bool IsReady => currentHits >= HitsToFull;
    public float Fill01 => Mathf.Clamp01((float)currentHits / HitsToFull);

    // Fires when readiness flips (empty↔full), not on every hit.
    public event Action ReadyChanged;

    public void RegisterHit()
    {
        if (IsReady) return;

        currentHits = Mathf.Min(currentHits + 1, HitsToFull);
        if (IsReady)
        {
            ReadyChanged?.Invoke();
        }
    }

    public void Consume()
    {
        if (currentHits == 0) return;

        bool wasReady = IsReady;
        currentHits = 0;
        if (wasReady)
        {
            ReadyChanged?.Invoke();
        }
    }
}
