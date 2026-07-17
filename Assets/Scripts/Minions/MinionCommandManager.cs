using UnityEngine;

// Orchestrator: turns raw command-input events into gameplay outcomes — telling minions
// where to go, or what to attack. Left-click always targets all active minions for now
// (Tab-narrowing to a single type comes later, once there's more than one minion type to
// choose between).
[RequireComponent(typeof(MinionCommandInputReader))]
public class MinionCommandManager : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private LayerMask enemyLayerMask;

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

        if (enemyLayerMask.value == 0)
        {
            Debug.LogWarning($"MinionCommandManager on '{name}' has no Enemy Layer Mask assigned — clicking " +
                "enemies will always be treated as a send-to-position command instead of an attack.", this);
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

        // An enemy's click-detection Trigger collider at this point means "attack it"
        // instead of "move here" — checked fresh every frame so dragging on/off an enemy
        // while still holding the click re-routes accordingly.
        Collider2D hit = Physics2D.OverlapPoint(worldPosition, enemyLayerMask);
        Health targetHealth = hit != null ? hit.GetComponent<Health>() : null;

        foreach (MinionController minion in FindObjectsByType<MinionController>(FindObjectsSortMode.None))
        {
            if (targetHealth != null)
            {
                minion.Attack(targetHealth);
            }
            else
            {
                minion.SendToPosition(worldPosition);
            }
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
