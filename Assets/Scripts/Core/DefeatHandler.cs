using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Orchestrator: unified soft-defeat when the player dies (GDD Section 7).
// Locks player + minion commands immediately; world keeps simulating until DefeatScreenFeel
// finishes fading to black, then freezes time. After a short hold on the "You Died" screen it drops all
// Held Essence as the one-and-only bloodstain at the death spot (EssenceState.DropBloodstain) and loads the
// hub. Each scene has its own fresh Player, so arriving in the hub = full health automatically.
// If the hub scene can't be loaded it falls back to the old stub (stay frozen) and keeps your Essence.
[RequireComponent(typeof(Health))]
public class DefeatHandler : MonoBehaviour
{
    [SerializeField] private DefeatScreenFeel defeatScreenFeel;
    [Header("Return to hub")]
    [Tooltip("Scene to wake up in after dying. Must be in File > Build Profiles > Scene List.")]
    [SerializeField] private string hubSceneName = "CastleHub";
    [Tooltip("Spawn Point Id (a SceneSpawnPoint in the hub) where the Player wakes up.")]
    [SerializeField] private string hubSpawnPointId = "HubEntrance";
    [Tooltip("Seconds the 'You Died' screen stays up (real time, ignores the freeze) before the hub loads.")]
    [SerializeField] private float holdSeconds = 1.5f;

    public bool IsControlLocked { get; private set; }
    public bool IsWorldFrozen { get; private set; }

    public event Action DefeatStarted;

    private Health health;
    private DamageFlash damageFlash;
    private bool defeatStarted;
    private Vector2 deathPosition;
    private string deathSceneName;
    private int deathElevation;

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

        // Remember where (and in which scene) the Player fell — the bloodstain goes here.
        deathPosition = transform.position;
        deathSceneName = SceneManager.GetActiveScene().name;

        // Which floor they fell on, so the phial sorts on the same Sorting Layer as the Player did.
        ActorElevation actorElevation = GetComponent<ActorElevation>();
        deathElevation = actorElevation != null ? actorElevation.CurrentElevation : 0;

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

        StartCoroutine(ReturnToHubRoutine());
    }

    private IEnumerator ReturnToHubRoutine()
    {
        // Real time: the world is frozen (timeScale 0), but this wait must still run.
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, holdSeconds));

        // Check BEFORE dropping anything, so a typo in the scene name never costs the player their Essence.
        if (!SceneTransition.CanLoad(hubSceneName))
        {
            Debug.LogWarning(
                $"DefeatHandler on '{name}' can't load hub scene '{hubSceneName}' — staying on the You Died " +
                "screen and keeping your Essence. Check Hub Scene Name and the Build Profiles scene list.",
                this);
            yield break;
        }

        if (string.IsNullOrEmpty(hubSpawnPointId))
        {
            Debug.LogWarning(
                $"DefeatHandler on '{name}' has no Hub Spawn Point Id — the Player will wake wherever they were " +
                "placed in the hub. Type the Spawn Point Id of a SceneSpawnPoint in the hub (e.g. HubEntrance).",
                this);
        }

        // All Held Essence becomes the bloodstain. Any older bloodstain is gone for good. Stored is never touched.
        int dropped = EssenceState.Held;
        EssenceState.DropBloodstain(deathSceneName, deathPosition, deathElevation);
        Debug.Log(
            $"DefeatHandler: dropped {dropped} Essence as a bloodstain in '{deathSceneName}' at {deathPosition} (elevation {deathElevation}). " +
            $"Stored stays {EssenceState.Stored}.",
            this);

        // Time is restored by OnDestroy when this Player unloads with the scene.
        SceneTransition.Load(hubSceneName, hubSpawnPointId);
    }
}
