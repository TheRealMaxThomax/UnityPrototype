using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Input layer: reads raw click/point input and raises events. Never decides gameplay outcomes
// (doesn't know what a minion is, doesn't move anything).
public class MinionCommandInputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference clickActionReference;
    [SerializeField] private InputActionReference rightClickActionReference;
    [SerializeField] private InputActionReference pointActionReference;

    // Raised every frame Click is held, with the current cursor position — lets minions
    // continuously track the cursor while held, committing to wherever it's released.
    public event Action<Vector2> SendCommandRequested;
    public event Action RecallRequested;

    private InputAction clickAction;
    private InputAction rightClickAction;
    private InputAction pointAction;

    private void Awake()
    {
        if (clickActionReference == null || rightClickActionReference == null || pointActionReference == null)
        {
            Debug.LogWarning($"MinionCommandInputReader on '{name}' is missing one or more action references " +
                "(Click / Right Click / Point) — drag them in from InputSystem_Actions > Player in the Inspector.", this);
            return;
        }

        clickAction = clickActionReference.action;
        rightClickAction = rightClickActionReference.action;
        pointAction = pointActionReference.action;
    }

    private void OnEnable()
    {
        clickAction?.Enable();
        rightClickAction?.Enable();
        pointAction?.Enable();

        if (rightClickAction != null) rightClickAction.performed += OnRightClickPerformed;
    }

    private void OnDisable()
    {
        if (rightClickAction != null) rightClickAction.performed -= OnRightClickPerformed;

        clickAction?.Disable();
        rightClickAction?.Disable();
        pointAction?.Disable();
    }

    private void Update()
    {
        if (clickAction != null && pointAction != null && clickAction.IsPressed())
        {
            SendCommandRequested?.Invoke(pointAction.ReadValue<Vector2>());
        }
    }

    private void OnRightClickPerformed(InputAction.CallbackContext context)
    {
        RecallRequested?.Invoke();
    }
}
