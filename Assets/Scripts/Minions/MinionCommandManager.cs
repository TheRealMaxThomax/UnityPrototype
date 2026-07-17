using UnityEngine;

// Orchestrator: turns raw command-input events into gameplay outcomes — telling minions
// where to go. Left-click always targets all active minions for now (Tab-narrowing to a
// single type comes later, once there's more than one minion type to choose between).
[RequireComponent(typeof(MinionCommandInputReader))]
public class MinionCommandManager : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    private MinionCommandInputReader inputReader;

    private void Awake()
    {
        inputReader = GetComponent<MinionCommandInputReader>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning($"MinionCommandManager on '{name}' couldn't find a camera — assign one in the " +
                "Target Camera slot, or make sure a Camera is tagged MainCamera.", this);
        }
    }

    private void OnEnable()
    {
        inputReader.SendCommandRequested += HandleSendCommand;
        inputReader.RecallRequested += HandleRecall;
    }

    private void OnDisable()
    {
        inputReader.SendCommandRequested -= HandleSendCommand;
        inputReader.RecallRequested -= HandleRecall;
    }

    private void HandleSendCommand(Vector2 screenPosition)
    {
        if (targetCamera == null) return;

        Vector2 worldPosition = targetCamera.ScreenToWorldPoint(screenPosition);
        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            minion.SendToPosition(worldPosition);
        }
    }

    private void HandleRecall()
    {
        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            minion.Recall();
        }
    }
}
