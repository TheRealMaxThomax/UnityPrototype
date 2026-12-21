using System;
using UnityEngine;

// Gameplay truth for the Essence economy (GDD Section 6 / 7). A plain static holder, so it survives
// scene loads (same idea as SceneTransition / HealthBarReveal) and needs no GameObject or Editor wiring.
// RUNTIME-ONLY for now: everything resets when the game is quit. A real save file comes later (GDD Section 12 SaveSystem).
//
//   Held   = Essence carried on the current run. Capped by CarryCap. Dropped on death (bloodstain — Slice C).
//   Stored = Essence banked at the hub. Safe from death. Capped by StorageCap. (Deposit at the orb — Slice D.)
//
// Presentation (HUD, +N toast, VFX, SFX) only READS this and listens to the events — it never writes here.
public static class EssenceState
{
    // PLACEHOLDER numbers — GDD Section 11 says exact Essence amounts are tuned in playtests, so these are
    // only here to make the system testable. Index = upgrade level (level 0 = start).
    // Upgrades themselves (raising the level, paying the cost at the orb) are Slice E.
    private static readonly int[] CarryCapByLevel = { 50, 100, 200, 350, 500 };
    private static readonly int[] StorageCapByLevel = { 200, 500, 1000, 2000, 4000 };

    public static int Held { get; private set; }
    public static int Stored { get; private set; }
    public static int CarryLevel { get; private set; }
    public static int StorageLevel { get; private set; }

    public static int CarryCap => CarryCapByLevel[Mathf.Clamp(CarryLevel, 0, CarryCapByLevel.Length - 1)];
    public static int StorageCap => StorageCapByLevel[Mathf.Clamp(StorageLevel, 0, StorageCapByLevel.Length - 1)];
    public static int MaxCarryLevel => CarryCapByLevel.Length - 1;
    public static int MaxStorageLevel => StorageCapByLevel.Length - 1;

    // The bloodstain: Essence dropped where the player last died. ONE at a time (Souls-style) — dropping a new
    // one replaces the old one for good. The record lives here (not in the scene) so it survives the scene
    // change to the hub; EssenceBloodstainSpawner re-creates the world object when its scene loads.
    public static int BloodstainAmount { get; private set; }
    public static string BloodstainScene { get; private set; }
    public static Vector2 BloodstainPosition { get; private set; }
    // Elevation the player was on when they died (0 = low ground, 1 = up the stairs). Only used so the phial
    // can sort on the same Sorting Layer as the player did (EssenceBloodstainSortFeel).
    public static int BloodstainElevation { get; private set; }
    public static bool HasBloodstain => BloodstainAmount > 0;
    // Goes up every time a NEW bloodstain is dropped. A world object remembers the id it was spawned for, so an
    // old one can tell it was replaced (a partial reclaim keeps the same id).
    public static int BloodstainId { get; private set; }

    // Raised after ANY change to Held / Stored / levels (HUD refresh).
    public static event Action Changed;
    // Raised with the amount that was actually added to Held (after the carry cap), for "+N" popups.
    public static event Action<int> HeldGained;
    // Raised when the bloodstain is dropped, replaced, shrunk, or removed.
    public static event Action BloodstainChanged;
    // Raised with the amount moved from Held into Stored (only when something actually moved). For the orb glow / HUD later.
    public static event Action<int> Deposited;

    // Clears leftovers when Play Mode starts (stays correct even with domain reload turned off).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Held = 0;
        Stored = 0;
        CarryLevel = 0;
        StorageLevel = 0;
        BloodstainAmount = 0;
        BloodstainScene = null;
        BloodstainPosition = Vector2.zero;
        BloodstainElevation = 0;
        Changed = null;
        HeldGained = null;
        BloodstainChanged = null;
        Deposited = null;
    }

    // Capacity upgrades. They are bought with a RARE find item, never with Essence (GDD Section 6.1), and the
    // shop that sells them is a later slice — it will call these. Raising a level fires Changed, which is what
    // EssenceAutoDeposit (hub) listens to, so new storage room drains Held in automatically.
    public static void SetCarryLevel(int level)
    {
        int clamped = Mathf.Clamp(level, 0, MaxCarryLevel);
        if (clamped == CarryLevel) return;

        CarryLevel = clamped;
        Changed?.Invoke();
    }

    public static void SetStorageLevel(int level)
    {
        int clamped = Mathf.Clamp(level, 0, MaxStorageLevel);
        if (clamped == StorageLevel) return;

        StorageLevel = clamped;
        Changed?.Invoke();
    }

    // Adds Essence to Held, up to the carry cap. Returns how much was actually added (0 if full).
    // Anything over the cap is simply not gained (open design question — GDD Section 11).
    public static int TryAddHeld(int amount)
    {
        if (amount <= 0) return 0;

        int room = Mathf.Max(0, CarryCap - Held);
        int added = Mathf.Min(amount, room);
        if (added <= 0) return 0;

        Held += added;
        HeldGained?.Invoke(added);
        Changed?.Invoke();
        return added;
    }

    // Moves Held into Stored, up to the storage cap. Whatever doesn't fit stays Held (nothing is thrown away).
    // Returns how much was banked.
    public static int DepositAll()
    {
        int room = Mathf.Max(0, StorageCap - Stored);
        int moved = Mathf.Min(Held, room);
        if (moved <= 0) return 0;

        Held -= moved;
        Stored += moved;
        Changed?.Invoke();
        Deposited?.Invoke(moved);
        return moved;
    }

    // Empties Held and returns what it was. Used when the player dies (the amount goes into the bloodstain).
    public static int TakeAllHeld()
    {
        int taken = Held;
        if (taken <= 0) return 0;

        Held = 0;
        Changed?.Invoke();
        return taken;
    }

    // Player defeat: ALL Held Essence goes into a new bloodstain at this scene + position, and Held becomes 0.
    // Any earlier bloodstain is gone for good (even if Held was 0 — dying with nothing still wipes the old one).
    // Stored Essence is never touched.
    public static void DropBloodstain(string sceneName, Vector2 position, int elevation = 0)
    {
        bool hadOld = HasBloodstain;
        int amount = TakeAllHeld();

        BloodstainId++;
        BloodstainAmount = amount;
        BloodstainScene = sceneName;
        BloodstainPosition = position;
        BloodstainElevation = Mathf.Max(0, elevation);

        if (amount > 0 || hadOld)
        {
            BloodstainChanged?.Invoke();
        }
    }

    // Moves bloodstain Essence back into Held, up to the carry cap. Whatever doesn't fit stays in the bloodstain
    // (nothing is thrown away). Returns how much was reclaimed.
    public static int TryReclaimBloodstain()
    {
        if (!HasBloodstain) return 0;

        int room = Mathf.Max(0, CarryCap - Held);
        int moved = Mathf.Min(BloodstainAmount, room);
        if (moved <= 0) return 0;

        BloodstainAmount -= moved;
        TryAddHeld(moved);
        BloodstainChanged?.Invoke();
        return moved;
    }
}
