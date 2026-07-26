using System;
using UnityEngine;

// Orchestrator: unified soft-defeat when the player dies (night-overwhelm hooks in later).
// Locks player + minion commands immediately; world keeps simulating until DefeatScreenFeel
// finishes fading to black, then freezes time. No respawn / Essence drop in this stub.
[RequireComponent(typeof(Health))]
public class DefeatHandler : MonoBehaviour
{
    [SerializeField] private DefeatScreenFeel defeatScreenFeel;

    public bool IsControlLocked { get; private set; }
    public bool IsWorldFrozen { get; private set; }

    public event Action DefeatStarted;

    private Health health;
    private DamageFlash damageFlash;
    private bool defeatStarted;

    private void Awake()
    {
        health = GetComponent<Health>();
        damageFlash = GetComponent<DamageFlash>();

        if (defeatScreenFeel == null)
        {
            defeatScreenFeel = FindFirstObjectByType<DefeatScreenFeel>();
        }

        if (defeatScreenFeel == null)
        {
            Debug.LogWarning(
                $"DefeatHandler on '{name}' found no DefeatScreenFeel — assign one, or add a " +
                "HUD overlay with DefeatScreenFeel. Without it, death locks control then freezes " +
                "immediately (no fade / You Died text).",
                this);
        }
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    private void OnDestroy()
    {
        if (IsWorldFrozen)
        {
            Time.timeScale = 1f;
        }
    }

    private void HandleDied()
    {
        if (defeatStarted) return;
        defeatStarted = true;
        IsControlLocked = true;

        if (damageFlash != null)
        {
            damageFlash.HoldFlash();
        }

        DefeatStarted?.Invoke();

        if (defeatScreenFeel != null)
        {
            defeatScreenFeel.Play(NotifyFadeComplete);
        }
        else
        {
            NotifyFadeComplete();
        }
    }

    private void NotifyFadeComplete()
    {
        if (IsWorldFrozen) return;
        IsWorldFrozen = true;
        Time.timeScale = 0f;
    }
}
