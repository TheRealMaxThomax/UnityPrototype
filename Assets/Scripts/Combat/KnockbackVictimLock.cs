using UnityEngine;

// Marks a victim while CombatKnockback is moving their Rigidbody2D.
// Enemy defers rb.simulated = false until this clears so killing blows still shove.
public class KnockbackVictimLock : MonoBehaviour
{
    public bool IsActive { get; private set; }

    public void Begin()
    {
        IsActive = true;
    }

    public void End()
    {
        IsActive = false;
    }
}
