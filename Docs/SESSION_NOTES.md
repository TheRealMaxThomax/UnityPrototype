# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Story: `GAME_LORE.md`. Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-24)

- **Big design shift (2026-10-30, lean not locked):** the "Summoner's Staff / another realm / Earth-has-no-magic" premise is **superseded** by **five rings + five cores** in a native dark-fantasy world (see `GAME_LORE.md` rewrite + GDD §11 "New direction"). Lots of new leaned systems: persistent Fiblets (names/hats/ranks/Essence-tail), castle rooms + residents, player tools + upgrades (Echo Dodge / Mirror Parry / Spirit Sever), tap-vs-hold right-click, music band, excursion weather. **Guard Zone dropped.** This is the current direction; details still shifting. Story branch `cursor/lore-working-premise-2f81` = backup only (old premise).
- **Lore bible:** `GAME_LORE.md` (GDD §8).
- **Player palette:** wraith muted `#594680` + hero `#884dff` (`COLOUR_PALETTE.md`). Sage cloth retired. Wraith Idle/Walk in.
- **Camera:** Crop None + notches (default **416×256**; In 320×192; Out 640×352). Grid Snapping **None**. GDD §12.
- **Map art focus:** **Area 1 outside the main castle entrance** — not interior hub. Remaining: **outer castle walls**, then hub interior.
- **Stone exterior atmosphere (art direction 2026-10-20):** draw static clutter first (rubble under walls, path weeds, dead saplings). **Long grass:** prefab + `LongGrassFeel` (wobble on overlap). Banners done. **Motes (2026-10-22):** **done** — `AmbientMotes` base + `AmbientMotes_Stone_Far/_Near/_Core` variants (`Prefabs/Environment/Motes/`; faded → peak, sparse → busy; big motes `motes_3`/`_4`). **Gust — shipped (Max happy 2026-10-24):** 5–10 s event (streaks + tumble debris + tuft-kick bits + long-grass wave) then 20–30 s quiet. `wind.wav` on `AmbientGust` AudioSource; **Wind Sfx Fade Out** ~2 s (eased). Banners / little grass tiles stay on their loop. Later/optional: ground fog, crow, foot dust, mixer. Skip always-on walk-trails + always-on wind grit stacked on motes.
- **Elevation v2 — shipped.** Same-height combat/aggro; Target Lock cross-height chase (no damage until matched). Scene arrival elev + **pathfinding** — next gameplay want, not started.
- **Stone slam combat pass — shipped (playtested).** Leap tracks moving targets; `slamHitRange` whiff; lethal = knockback then damage (`KnockbackVictimLock`, `Enemy` defers RB until shove ends). GDD §4.2.
- **Reach / leash v1 — code written 2026-11-02, NOT yet playtested.** `MinionCommandCircle` (Player) + clamp + leash/sprint-back in `MinionController` + `StoneSpecial` gate + `ReachRingFeel` / `ReachCursorFeel` / `MinionLeashFeel`. Needs Editor wiring (see `COMPONENT_CHECKLIST.md`). Decisions: sprint-back → **player** (not rim); out-of-Reach debounce is same-target only; Target Lock can't lock out-of-Reach enemies; **cursor code written 2026-11-02** (`ReachCursorFeel` is a **hardware cursor** via `Cursor.SetCursor` — `cursor_basic_0` base / `_1` purple hover, no Canvas/Image, no pixel-perfect snapping; needs Editor wiring + `cursor_basic` imported read/write as Texture2D, not playtested); Unleash / Reach upgrade steps / minion-only gates **deferred**. Open tuning: enemy at the rim can leave the minion outside Reach (it then sprints back) — playtest.

- **Reach ring art pass (2026-11-03, code written, needs Editor wiring + art):** `ReachRingFeel` now drives **SpriteRenderers** (LineRenderer dropped). Radius steps **5 → 6 → 7 → 8 → 9** (start 5 on purpose); one hand-drawn ring sprite per step (canvas = radius × 32 px, 16 PPU, Pivot Center) + one soft glow sprite (scaled). Idle = faded white; combat = `#884dff` + glow, smooth blend. **Ring is wired + showing (Max, 2026-11-03).** Glow trigger = minion `Attacking` OR enemy `Chase`/`Attacking`; not yet playtested. **Ring sorting — final (2026-11-03):** ring + glow on `AmbientFX` (Order -1), over everything incl. actors. No sorting layer can sit over cliffs but under actors (`Foreground` is above `Characters`), and `Shadows` got hidden by the cliffs — so this is the accepted tradeoff. Max is OK with it as-is. (If it ever bugs: Sprite Mask holes per minion/enemy — not built.) No new Sorting Layers needed; elevation-swap code removed. Fiblet-only-reach idea **shelved** (out of scope). **Next:** tune colours/blend, playtest trigger + sorting on both floors. **Then (own milestone):** rim-contact flash = rotated wedge sprite centred on the minion's contact angle (aliasing OK for now). **Future system (not started):** URP 2D Lights + Bloom for torches / Essence glow — separate from the ring (ring glow stays drawn art so the line stays crisp).
- **Tilemap / env:** custom-over-time; `GroundShadows` / `ForegroundShadows`; diagonal cliffs — `MAP_DESIGN.md` §3.

---

## Next session (checklist)

1. **Castle hub scene:** new `Assets/Scenes/CastleHub.unity` (don’t Save-As `SampleScene`). Walkable interior first; death→hub / Essence after it exists.
2. **Pathfinding:** NavMeshPlus (or stair steering) for cross-height Target Lock / minion routing.
3. **Art:** outer castle walls (cool grey row 5); then hub interior paint; pack swaps.
4. Set Main Camera Reference Resolution to **416 × 256** if it isn’t already.

---

## Deferred (unchanged unless noted)

- Minion special charge text `4/10`
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders + **zoom notches UI**; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
- Unity API deprecation warnings cleanup (`FindObjectsByType`, etc.)
