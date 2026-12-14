using UnityEngine;

// Orchestrator: in the hub, Held Essence banks itself into Stored — no button. Scene-local: put ONE of these in
// CastleHub only, so nothing banks while the player is out in the field.
//   - On hub entry: moves Held -> Stored, up to the storage cap.
//   - Whenever EssenceState changes while in the hub (Essence spent, a capacity level raised, ...): tries again,
//     so leftover Held drains in the moment there is room. If the orb is full, Held simply stays on the player.
// Listening to EssenceState.Changed means no future way of freeing room (spend, capacity upgrade) can forget
// to trigger the drain. The banking maths lives in EssenceState.DepositAll; this only decides WHEN.
// Feel (orb glow, HUD, sound) listens to EssenceState.Deposited — nothing visual lives here.
public class EssenceAutoDeposit : MonoBehaviour
{
    [Tooltip("Writes a Console line whenever Essence is banked (or blocked by a full orb). Test aid — turn off later.")]
    [SerializeField] private bool logDeposit = true;

    private void OnEnable()
    {
        EssenceState.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        EssenceState.Changed -= HandleChanged;
    }

    // Start (not OnEnable) so the hub scene is fully up before the first deposit.
    private void Start()
    {
        int moved = EssenceState.DepositAll();
        if (!logDeposit) return;

        if (moved > 0)
        {
            Debug.Log(
                $"EssenceAutoDeposit: banked {moved} on hub entry. " +
                $"Held {EssenceState.Held}/{EssenceState.CarryCap}, Stored {EssenceState.Stored}/{EssenceState.StorageCap}.",
                this);
        }
        else if (EssenceState.Held > 0)
        {
            Debug.Log(
                $"EssenceAutoDeposit: orb is full ({EssenceState.Stored}/{EssenceState.StorageCap}) — " +
                $"{EssenceState.Held} Essence stays on the player until there is room.",
                this);
        }
    }

    // Safe against looping: DepositAll fires Changed only when it moves something, and the second pass finds
    // nothing left to move.
    private void HandleChanged()
    {
        int moved = EssenceState.DepositAll();
        if (moved > 0 && logDeposit)
        {
            Debug.Log(
                $"EssenceAutoDeposit: room opened, banked {moved}. " +
                $"Held {EssenceState.Held}/{EssenceState.CarryCap}, Stored {EssenceState.Stored}/{EssenceState.StorageCap}.",
                this);
        }
    }

    // Right-click the component header in Play Mode to test the "capacity raised -> Held drains in" path before
    // the real capacity shop exists.
    [ContextMenu("Test: raise Storage level by 1")]
    private void TestRaiseStorageLevel()
    {
        EssenceState.SetStorageLevel(EssenceState.StorageLevel + 1);
        Debug.Log($"EssenceAutoDeposit test: Storage level {EssenceState.StorageLevel}, cap {EssenceState.StorageCap}.", this);
    }

    [ContextMenu("Test: print Essence state")]
    private void TestPrintState()
    {
        Debug.Log(
            $"Essence — Held {EssenceState.Held}/{EssenceState.CarryCap}, Stored {EssenceState.Stored}/{EssenceState.StorageCap}, " +
            $"Bloodstain {EssenceState.BloodstainAmount}.",
            this);
    }
}
