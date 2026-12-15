using UnityEngine;

// Anything the Player can press E on (doors, the Essence Phial, later shrines / the orb shop / levers).
// CanInteract must be true exactly when pressing E right now would work — the white outline and the
// "E" key prompt (InteractableOutlineFeel / InteractPrompt) read it, so the hint and the real check
// can never disagree. Each interactable keeps its own rules (range, facing, locked...).
public interface IInteractable
{
    bool CanInteract { get; }
}

// Lets the feel scripts accept "any component on the interactable" in an Inspector slot.
// Dragging a whole GameObject into a Component slot gives its Transform, so this looks on the
// same GameObject for the real IInteractable instead of making Max pick the exact component.
public static class InteractableLookup
{
    public static IInteractable Find(Component slot)
    {
        if (slot == null) return null;
        if (slot is IInteractable direct) return direct;

        return slot.GetComponent<IInteractable>();
    }
}
