using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Input layer: only reads raw input and exposes it. Never writes gameplay outcomes.
// Named "Reader" (not "PlayerInput") to avoid colliding with Unity's built-in
// UnityEngine.InputSystem.PlayerInput component.
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference moveActionReference;
    [SerializeField] private InputActionReference dodgeActionReference;

    public Vector2 MoveInput { get; private set; }

    public event Action DodgeRequested;

    private InputAction moveAction;
    private InputAction dodgeAction;

    private void Awake()
    {
        if (moveActionReference == null)
        {
            Debug.LogWarning($"PlayerInputReader on '{name}' has no Move action assigned — drag the 'Move' action " +
                "(InputSystem_Actions > Player > Move) into the Move Action Reference slot in the Inspector.", this);
        }
        else
        {
            moveAction = moveActionReference.action;
        }

        if (dodgeActionReference == null)
        {
            Debug.LogWarning($"PlayerInputReader on '{name}' has no Dodge action assigned — drag the 'Dodge' action " +
                "(InputSystem_Actions > Player > Dodge, Space) into the Dodge Action Reference slot. " +
                "Movement still works; Space dodge won't.", this);
        }
        else
        {
            dodgeAction = dodgeActionReference.action;
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        dodgeAction?.Enable();
        if (dodgeAction != null)
        {
            dodgeAction.performed += OnDodgePerformed;
        }
    }

    private void OnDisable()
    {
        if (dodgeAction != null)
        {
            dodgeAction.performed -= OnDodgePerformed;
        }

        moveAction?.Disable();
        dodgeAction?.Disable();
    }

    private void Update()
    {
        MoveInput = moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
    }

    private void OnDodgePerformed(InputAction.CallbackContext context)
    {
        DodgeRequested?.Invoke();
    }
}
