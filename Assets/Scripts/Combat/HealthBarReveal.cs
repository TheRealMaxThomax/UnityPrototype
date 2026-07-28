using System;

// Presentation-only: global hold-to-reveal flag for mini HP bars.
// PlayerInputReader writes IsHeld; FadeHealthBar reads it. No gameplay truth.
public static class HealthBarReveal
{
    public static bool IsHeld { get; private set; }

    public static event Action Changed;

    public static void SetHeld(bool held)
    {
        if (IsHeld == held) return;

        IsHeld = held;
        Changed?.Invoke();
    }
}
