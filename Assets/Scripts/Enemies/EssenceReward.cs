using System;
using UnityEngine;

// Gameplay truth: how much Essence this enemy gives when it dies (Elden Ring style — credited instantly,
// no pickup to walk over). Set Essence Value per prefab in the Inspector (Rat small, elites more, bosses most;
// 0 = drops nothing). Any kill counts, whether the player or a minion lands the final blow.
// Kept separate from Enemy (one script, one job). Feel scripts (VFX / SFX / HUD "+N") listen to Rewarded.
[RequireComponent(typeof(Health))]
public class EssenceReward : MonoBehaviour
{
    [Tooltip("Essence given when this enemy dies. 0 = nothing. Tuned per enemy prefab.")]
    [SerializeField] private int essenceValue = 1;
    [Tooltip("Writes a Console line on each reward so you can test before the HUD exists. Turn off later.")]
    [SerializeField] private bool logReward = true;

    public int EssenceValue => essenceValue;

    // Raised once on death with the amount actually added to the player's Held (can be less than
    // Essence Value if the carry cap is nearly full). Not raised if nothing was added.
    public event Action<int> Rewarded;

    private Health health;
    private bool rewarded;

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
        if (rewarded) return;
        rewarded = true;

        int added = EssenceState.TryAddHeld(essenceValue);

        if (logReward)
        {
            Debug.Log(
                $"EssenceReward on '{name}': value {essenceValue}, gained {added}. " +
                $"Held {EssenceState.Held}/{EssenceState.CarryCap}, Stored {EssenceState.Stored}/{EssenceState.StorageCap}.",
                this);
        }

        if (added > 0)
        {
            Rewarded?.Invoke(added);
        }
    }
}
