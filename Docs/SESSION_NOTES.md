# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-26)

**Fixes / AI**

- Recall clears Target Lock outline (`MinionCommandManager.HandleRecall` → `ClearLockedTarget`).
- Post-kill chain: on target death, `MinionController` engages nearest living enemy in `aggroRange`, else `Following`.

**Earlier today (still verified)**

- Player HP / defeat stub playable; C# defaults synced to Rat/Stone prefab tunables.
- Hearts HUD, shared Health, Player invuln, defeat fade/freeze, Player `DeathFeel`.

**Deferred**

- Death / combat SFX; damage number popups.
- Real defeat → base / Essence drop.
- Dodge; telegraphs; mini-boss; recruitment (Phase 3).

## Next step

Phase 2 leftover: **dodge** or **telegraphs** / mini-boss — pick when you start again.
