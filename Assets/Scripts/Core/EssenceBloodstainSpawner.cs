using UnityEngine;
using UnityEngine.SceneManagement;

// Orchestrator: puts the bloodstain object into the world. On scene start, if the bloodstain record in
// EssenceState belongs to THIS scene, spawn the Bloodstain Prefab at the recorded spot.
// Lives on the Player (next to DefeatHandler) so one edit on the Player prefab covers every scene.
// The record itself is written by DefeatHandler -> EssenceState.DropBloodstain when the player dies.
public class EssenceBloodstainSpawner : MonoBehaviour
{
    [Tooltip("Prefab with EssenceBloodstain on its root (+ a SpriteRenderer). Placeholder art is fine for now.")]
    [SerializeField] private EssenceBloodstain bloodstainPrefab;

    private void Start()
    {
        if (!EssenceState.HasBloodstain) return;
        if (EssenceState.BloodstainScene != SceneManager.GetActiveScene().name) return;

        if (bloodstainPrefab == null)
        {
            Debug.LogWarning(
                $"EssenceBloodstainSpawner on '{name}' has no Bloodstain Prefab — drag the bloodstain prefab into " +
                $"the slot. {EssenceState.BloodstainAmount} Essence is waiting in this scene but can't be reclaimed " +
                "until the object can spawn.",
                this);
            return;
        }

        Vector2 position = EssenceState.BloodstainPosition;
        Instantiate(bloodstainPrefab, new Vector3(position.x, position.y, 0f), Quaternion.identity);
    }
}
