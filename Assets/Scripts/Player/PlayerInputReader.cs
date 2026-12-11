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
    [SerializeField] private InputActionReference revealHealthBarsActionReference;
    [SerializeField] private InputActionReference interactActionReference;

    public Vector2 MoveInput { get; private set; }

    public bool IsRevealingHealthBars { get; private set; }

    public event Action DodgeRequested;
    public event Action InteractRequested;

    private InputAction moveAction;
    private InputAction dodgeAction;
    private InputAction revealHealthBarsAction;
    private InputAction interactAction;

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

        if (revealHealthBarsActionReference == null)
        {
            Debug.LogWarning($"PlayerInputReader on '{name}' has no Reveal Health Bars action assigned — drag the " +
                "'RevealHealthBars' action (InputSystem_Actions > Player > RevealHealthBars, Left Shift) into the " +
                "Reveal Health Bars Action Reference slot. Hold-to-reveal HP bars won't work until wired.", this);
        }
        else
        {
            revealHealthBarsAction = revealHealthBarsActionReference.action;
        }

        if (interactActionReference == null)
        {
            Debug.LogWarning($"PlayerInputReader on '{name}' has no Interact action assigned — drag the 'Interact' action " +
                "(InputSystem_Actions > Player > Interact, E) into the Interact Action Reference slot. " +
                "Doors that need E won't work until wired.", this);
        }
        else
        {
            interactAction = interactActionReference.action;
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        dodgeAction?.Enable();
        revealHealthBarsAction?.Enable();
        interactAction?.Enable();
        if (dodgeAction != null)
        {
            dodgeAction.performed += OnDodgePerformed;
        }

        if (interactAction != null)
        {
            interactAction.performed += OnInteractPerformed;
        }
    }

    private void OnDisable()
    {
        if (dodgeAction != null)
        {
            dodgeAction.performed -= OnDodgePerformed;
        }

        if (interactAction != null)
        {
            interactAction.performed -= OnInteractPerformed;
        }

        moveAction?.Disable();
        dodgeAction?.Disable();
        revealHealthBarsAction?.Disable();
        interactAction?.Disable();

        IsRevealingHealthBars = false;
        HealthBarReveal.SetHeld(false);
    }

    private void Update()
    {
        MoveInput = moveAction?.ReadValue<Vector2>() ?? Vector2.zero;

        bool revealing = revealHealthBarsAction != null && revealHealthBarsAction.IsPressed();
        IsRevealingHealthBars = revealing;
        HealthBarReveal.SetHeld(revealing);
    }

    private void OnDodgePerformed(InputAction.CallbackContext context)
    {
        DodgeRequested?.Invoke();
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        InteractRequested?.Invoke();
    }
}
