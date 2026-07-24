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
    [SerializeField] private InputActionReference targetLockToggleActionReference;
    [SerializeField] private InputActionReference minionSpecialActionReference;

    // Raised every frame Click is held, with the current cursor position — lets minions
    // continuously track the cursor while held, committing to wherever it's released.
    public event Action<Vector2> SendCommandRequested;
    public event Action RecallRequested;
    public event Action TargetLockToggleRequested;
    public event Action SpecialRequested;

    private InputAction clickAction;
    private InputAction rightClickAction;
    private InputAction pointAction;
    private InputAction targetLockToggleAction;
    private InputAction minionSpecialAction;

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

        if (targetLockToggleActionReference == null)
        {
            Debug.LogWarning($"MinionCommandInputReader on '{name}' has no Target Lock Toggle action assigned " +
                "— the toggle key will do nothing until it's wired in the Inspector.", this);
        }
        else
        {
            targetLockToggleAction = targetLockToggleActionReference.action;
        }

        if (minionSpecialActionReference == null)
        {
            Debug.LogWarning($"MinionCommandInputReader on '{name}' has no Minion Special action assigned " +
                "— F / special will do nothing until it's wired (InputSystem_Actions > Player > MinionSpecial).", this);
        }
        else
        {
            minionSpecialAction = minionSpecialActionReference.action;
        }
    }

    private void OnEnable()
    {
        clickAction?.Enable();
        rightClickAction?.Enable();
        pointAction?.Enable();
        targetLockToggleAction?.Enable();
        minionSpecialAction?.Enable();

        if (rightClickAction != null) rightClickAction.performed += OnRightClickPerformed;
        if (targetLockToggleAction != null) targetLockToggleAction.performed += OnTargetLockTogglePerformed;
        if (minionSpecialAction != null) minionSpecialAction.performed += OnSpecialPerformed;
    }

    private void OnDisable()
    {
        if (rightClickAction != null) rightClickAction.performed -= OnRightClickPerformed;
        if (targetLockToggleAction != null) targetLockToggleAction.performed -= OnTargetLockTogglePerformed;
        if (minionSpecialAction != null) minionSpecialAction.performed -= OnSpecialPerformed;

        clickAction?.Disable();
        rightClickAction?.Disable();
        pointAction?.Disable();
        targetLockToggleAction?.Disable();
        minionSpecialAction?.Disable();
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

    private void OnTargetLockTogglePerformed(InputAction.CallbackContext context)
    {
        TargetLockToggleRequested?.Invoke();
    }

    private void OnSpecialPerformed(InputAction.CallbackContext context)
    {
        SpecialRequested?.Invoke();
    }
}
