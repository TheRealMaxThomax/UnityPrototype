using UnityEngine;
using UnityEngine.SceneManagement;

// Static helper: loads the next scene and remembers WHICH SceneSpawnPoint the player should appear at.
// Fresh player each scene for now (no health / minion carry-over yet) — when persistent state is built,
// this is the place that grows. ScenePortal calls Load; SceneSpawnPoint reads IsArrivingAt in the new scene.
public static class SceneTransition
{
    private static string pendingSpawnPointId;
    private static bool fadeInPending;

    // Clears leftovers when Play Mode starts (stays correct even with domain reload turned off).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        pendingSpawnPointId = null;
        fadeInPending = false;
    }

    // True if the scene can be loaded; otherwise logs why. SceneFade checks this BEFORE fading to black
    // so a typo never leaves the screen stuck on black.
    public static bool CanLoad(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("SceneTransition: no scene name — set Target Scene Name on the ScenePortal.");
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning(
                $"SceneTransition can't load '{sceneName}' — check the spelling, and make sure the scene is listed in " +
                "File > Build Profiles > Scene List (both CastleHub and StoneArea1 must be added).");
            return false;
        }

        return true;
    }

    public static void Load(string sceneName, string spawnPointId)
    {
        if (!CanLoad(sceneName))
        {
            return;
        }

        pendingSpawnPointId = spawnPointId;
        fadeInPending = true;
        SceneManager.LoadScene(sceneName);
    }

    // The new scene's SceneFade calls this once: true = we arrived through a portal, so start black and fade in.
    // False when you press Play straight in a scene (no fade, no black flash).
    public static bool ConsumeFadeIn()
    {
        bool pending = fadeInPending;
        fadeInPending = false;
        return pending;
    }

    public static bool IsArrivingAt(string spawnPointId)
    {
        return !string.IsNullOrEmpty(pendingSpawnPointId) && pendingSpawnPointId == spawnPointId;
    }

    public static void ClearArrival()
    {
        pendingSpawnPointId = null;
    }
}
