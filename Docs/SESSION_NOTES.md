# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-26)

**Fixes / polish**

- Recall clears Target Lock outline.
- Post-kill minion aggro chain.
- `PlayerHeartsHud` damage shake (only hearts that lost HP).
- Hit sparks spawn on Visual body center again (`HitSparkOnAttack` was using feet).

**Scheduling**

- First mini-boss → Phase 3 Area 1 (not Phase 2).

**Logged — Stage 1 dodge (GDD §3.3) — NOT BUILT YET**

- Space; ~2 tiles / ~0.2s dash; 0.2s i-frames (end before dash); 1.0s CD; last facing if still; through enemies; walls solid.
- Ignore dodge while hit-stop frozen (no queue).
- Feel: afterimages + slight body fade; no new anim.
- Split: `PlayerDodge` / `PlayerInputReader` / `PlayerDodgeFeel` / `PlayerMovement` yields.
- Telegraphs (later): red/yellow `!` above enemy, two-beat; yellow AOE floor = yellow; ranged parry-reflect = upgrade.

**Earlier today (still verified)**

- Player HP / defeat stub; hearts HUD; Rat/Stone combat kit.

**Deferred**

- Death / combat SFX; damage number popups.
- Real defeat → base / Essence drop.
- Build dodge (waiting on Max “go”); then telegraphs.
- First mini-boss + recruitment → Phase 3 Area 1.

## Next step

**Wait for Max to say go on dodge implementation.** Then telegraphs.
