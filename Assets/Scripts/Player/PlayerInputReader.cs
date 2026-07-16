using UnityEngine;
using UnityEngine.InputSystem;

// Input layer: only reads raw input and exposes it. Never writes gameplay outcomes.
// Named "Reader" (not "PlayerInput") to avoid colliding with Unity's built-in
// UnityEngine.InputSystem.PlayerInput component.
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference moveActionReference;

    public Vector2 MoveInput { get; private set; }

    private InputAction moveAction;

    private void Awake()
    {
        if (moveActionReference == null)
        {
            Debug.LogWarning($"PlayerInputReader on '{name}' has no Move action assigned — drag the 'Move' action " +
                "(InputSystem_Actions > Player > Move) into the Move Action Reference slot in the Inspector.", this);
            return;
        }

        moveAction = moveActionReference.action;
    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void Update()
    {
        MoveInput = moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
    }
}
