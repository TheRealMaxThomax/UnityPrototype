# Session Notes

Day-to-day continuity — where we left off, immediate next step. Keep this file **short**.
Durable how-to lives in `MAP_DESIGN.md` / GDD / canon — not here.
**Not** for design locks (`GameDesignDocument.md` §11). Story: `GAME_LORE.md`. Map how-to: `MAP_DESIGN.md`. Names: `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md`.

---

## Where things stand (2026-10-24)

- **★ New scope direction — reduced v1 ship target (2026-11-30, locked):** after a month away, decided to ship a **small, finished game first** and stop chasing the full metroidvania as the must-do. **v1 = 1 hub + 1 area (Stone land) + 1 minion type (Stone) + the goat boss (meet it → it flees → rematch stronger → kill it), Stone core found midway to unlock upgrades, ~2–3 hrs, no story content.** Everything else (Fire knight + Fire minions, Areas 2–5, more types, parry, residents, etc.) stays **parked, not deleted** — see the new **GDD §0 "Current Plan"** for the full write-up. The rest of the GDD + `GAME_LORE.md` are unchanged and kept as the long-term/sequel reference. *Key takeaway: scope was never the real problem — the goal is to ship something polished under a year, then optionally grow it.*
- **Big design shift (2026-10-30, lean not locked):** the "Summoner's Staff / another realm / Earth-has-no-magic" premise is **superseded** by **five rings + five cores** in a native dark-fantasy world (see `GAME_LORE.md` rewrite + GDD §11 "New direction"). Lots of new leaned systems: persistent Fiblets (names/hats/ranks/Essence-tail), castle rooms + residents, player tools + upgrades (Echo Dodge / Mirror Parry / Spirit Sever), tap-vs-hold right-click, music band, excursion weather. **Guard Zone dropped.** This is the current direction; details still shifting. Story branch `cursor/lore-working-premise-2f81` = backup only (old premise).
- **Lore bible:** `GAME_LORE.md` (GDD §8).
- **Player palette:** cool-grey body + white essence accents (`COLOUR_PALETTE.md`). Purple scheme removed 2026-12-11. Wraith Idle/Walk in.
- **Camera:** Crop None + notches (default **416×256**; In 320×192; Out 640×352). Grid Snapping **None**. GDD §12.
- **Map art focus:** **Area 1 outside the main castle entrance** — not interior hub. **Outer castle walls done (2026-12-11)** — cool grey-blue stone + cool-grey ground (`COLOUR_PALETTE.md`). Remaining: hub interior.
- **Stone exterior atmosphere (art direction 2026-10-20):** draw static clutter first (rubble under walls, path weeds, dead saplings). **Long grass:** prefab + `LongGrassFeel` (wobble on overlap). Banners done. **Motes (2026-10-22):** **done** — `AmbientMotes` base + `AmbientMotes_Stone_Far/_Near/_Core` variants (`Prefabs/Environment/Motes/`; faded → peak, sparse → busy; big motes `motes_3`/`_4`). **Gust — shipped (Max happy 2026-10-24):** 5–10 s event (streaks + tumble debris + tuft-kick bits + long-grass wave) then 20–30 s quiet. `wind.wav` on `AmbientGust` AudioSource; **Wind Sfx Fade Out** ~2 s (eased). Banners / little grass tiles stay on their loop. Later/optional: ground fog, crow, foot dust, mixer. Skip always-on walk-trails + always-on wind grit stacked on motes.
- **Elevation v2 — shipped.** Same-height combat/aggro; Target Lock cross-height chase (no damage until matched). Scene arrival elev + **pathfinding** — next gameplay want, not started.
- **Stone slam combat pass — shipped (playtested).** Leap tracks moving targets; `slamHitRange` whiff; lethal = knockback then damage (`KnockbackVictimLock`, `Enemy` defers RB until shove ends). GDD §4.2.
- **Reach / leash — shipped + playtested 2026-11-03 (Max happy).** `MinionCommandCircle` (Player) + clamp + leash/sprint-back in `MinionController` + `ReachRingFeel` / `ReachCursorFeel` / `MinionCommandFeel` / `MinionLeashFeel`. **One leash timer** (`leashGraceSeconds` = 1) governs everything in + out of combat — the separate attack grace / target-drop / retarget-debounce were removed. **Sprint wind-up:** `sprintWindUpSeconds` (0.2) stand-still + **startled hop** + white **`!`** (rides the Visual/hop) before the minion sprints back. **Move marker** (X at clamped dest) + **rim echo** (tintable pulse, `AmbientFX`), both feel-only. **Ring** hides when the cursor is inside Reach out of combat; combat keeps white glow. Nothing new left for leash itself.

- **Reach ring art pass (2026-11-03, code written, needs Editor wiring + art):** `ReachRingFeel` now drives **SpriteRenderers** (LineRenderer dropped). Radius steps **5 → 6 → 7 → 8 → 9** (start 5 on purpose); one hand-drawn ring sprite per step (canvas = radius × 32 px, 16 PPU, Pivot Center) + one soft glow sprite (scaled). Idle = faded white; combat = white + glow, smooth blend (colour moved off `#884dff` in the 2026-12-11 purple-removal pass). **Ring is wired + showing (Max, 2026-11-03).** Glow trigger = minion `Attacking` OR enemy `Chase`/`Attacking`; not yet playtested. **Ring sorting — final (2026-11-03):** ring + glow on `AmbientFX` (Order -1), over everything incl. actors. No sorting layer can sit over cliffs but under actors (`Foreground` is above `Characters`), and `Shadows` got hidden by the cliffs — so this is the accepted tradeoff. Max is OK with it as-is. (If it ever bugs: Sprite Mask holes per minion/enemy — not built.) No new Sorting Layers needed; elevation-swap code removed. Fiblet-only-reach idea **shelved** (out of scope). **Next:** tune colours/blend, playtest trigger + sorting on both floors. *(Rim-contact wedge idea superseded by the rim echo + move marker — done 2026-11-03.)* **Future system (not started):** URP 2D Lights + Bloom for torches / Essence glow — separate from the ring (ring glow stays drawn art so the line stays crisp).
- **Tilemap / env:** custom-over-time; `GroundShadows` / `ForegroundShadows`; diagonal cliffs — `MAP_DESIGN.md` §3.

---

## Scene doors (2026-12-11 — code written, needs Editor wiring + playtest)

`StoneArea1` castle gates → `CastleHub`: face the gate, press **E** (`ScenePortal`, Interact). `CastleHub` exit → `StoneArea1`: just walk in (WalkIn). `SceneSpawnPoint` places the Player with a fixed facing. Fresh Player each scene — **later:** carry HP, Essence, minions (count/types/HP/charge) across scenes (hook = `SceneTransition`). Core playtested OK (Max, 2026-12-11). **Fade:** `SceneFade` written (0.5 s out / 0.5 s in, hides the load hitch) — needs Editor wiring (drag the HUD black Image into it, both scenes) + playtest. Fade playtested OK (Max, 2026-12-11). **"Press E" prompt:** first version (m5x7 text) worked but Max didn't like the look → **redone 2026-12-11** as a hand-drawn `E_Interact` key sprite (`InteractPrompt`, pixel-snapped bob) + a white breathing outline on the gate (`InteractableOutlineFeel` on `Castle_Door`, reuses `MinionReadyOutline`). Both show only while `ScenePortal.CanInteract` — **need Editor wiring + playtest.** **Convention agreed:** interactables are their own SpriteRenderer GameObjects, not painted tiles. Playtested OK (Max, 2026-12-11). **Reach ring flash fix (2026-12-11, 2nd attempt — needs a playtest):** the 1st attempt (snap on first `Update`) didn't work. Likely cause: on door arrival the Player is moved in `SceneSpawnPoint.Start` but the camera only follows in `LateUpdate`, so the first `Update`'s cursor→world check uses the old camera and wrongly says "outside Reach". `ReachRingFeel` now starts fully transparent in `Awake`, waits 2 frames (`warmupFramesLeft`), then eases in only if the cursor is really outside Reach. Side effect: the ring also fades in over ~0.2 s on a fresh scene instead of appearing instantly. **Later:** persistent state across scenes; maybe swap `Minecraft.ttf` into a TMP font asset if text is ever needed.

## Next session (checklist)

0. **Scene architecture (do before painting the hub):** build the `SceneCore` prefab and realign `SampleScene` / `CastleHub` / template — step-by-step in `Docs/SCENE_ARCHITECTURE.md`. `CastleHub` is currently missing the elevation objects + `ReachCursor` (audited 2026-12-06).
1. **Castle hub scene:** `Assets/Scenes/CastleHub.unity` — walkable interior next; death→hub / Essence after it exists. *(Essence altar is done — v1, see below.)*
2. **Pathfinding:** NavMeshPlus (or stair steering) for cross-height Target Lock / minion routing.
3. **Art:** outer castle walls (cool grey row 5); then hub interior paint; pack swaps.
4. Set Main Camera Reference Resolution to **416 × 256** if it isn’t already.

## Essence altar (v1 — done, 2026-12-07)

Scene-local `EssenceAltar` in `CastleHub`: Y-sorted via `SortAnchor` (Sorting Group at feet) holding `AltarBase` (lit + collider) → `GlassSphere` (unlit) → `Halo` (unlit, alpha-pulses) → `Essence` (unlit, 12-frame `Essence_spin` loop), plus `EssenceLight` (Light2D point) and standalone `AltarMotes` (subtle white motes) + ground shadow. `EssenceFlickerFeel` syncs light / glass / halo flicker to the essence frame changes. Names + wiring recorded in `NAMING_CANON.md` / `COMPONENT_CHECKLIST.md` / `SCENE_ARCHITECTURE.md`. **Open nit (not blocking):** confirm motes don’t draw over the player (they’re on Particle System order, not the `Characters` Y-sort).

**Floating-orb pass (2026-12-09, code written, needs Editor wiring):** altar becomes a floating orb over a raised stone dais (white-grey grass inside; glows pure white on upgrade-spend later — not built, wait for the Essence/spend system). `EssenceBobFeel` written (bob + `AntiShadow` floor light pool that shrinks/brightens when the orb is low). **Wired + working (Max, 2026-12-10).** Bob position now snaps to the pixel grid (`PixelSnap`). **Still open:** dais collision (rim blocks / small centre collider / walkable — any is fine, decide after playtest).

**Brazier (2026-12-10):** art done (`flame_brazier` stand + `brazier_flames` 6-frame sheet + `Brazier_flame.anim` / `Flame.controller`). `BrazierFlickerFeel` written (fire-style light flicker). **Next (Editor):** build `Brazier` prefab (lit stand, unlit `Flame`, warm Point Light 2D, script), place a few, tune the light below `EssenceLight`. Found + fixed: `Grid` was not at `0,0,0` (caused the half-pixel offset on GameObjects).

**Animation-speed language (agreed 2026-12-10, art direction):** three tiers. (1) **Chunky/slow** — grass, banners, static world props (one low-fps *family*, exact integers don't need to match). (2) **Warm/lively** — torches/fire/water: more frames + medium fps, livelier than grass but less special than the essence. (3) **Smooth/otherworldly** — the essence orb and pure magic; these may each vary in speed. Rule for all: **position snaps to the 1/16 grid for feel/FX; scale, alpha and colour fades stay smooth.** Hub interior walls recolour to the warm brown family (one swatch brighter than the floor); outer castle now cool grey-blue (see `COLOUR_PALETTE.md` castle walls entry).

---

## Deferred (unchanged unless noted)

- Minion special charge text `4/10`
- **Extend Reach upgrade (5 steps)** — not standalone; do it once currency + upgrade system exists
- Telegraphs / Tab type-select / real defeat→hub / recruitment / mini-boss
- Audio Mixer + volume sliders + **zoom notches UI**; You Died / UI SFX; SFXCreator
- Sprite shimmer; optional cosmetic day/night
- Unity API deprecation warnings cleanup (`FindObjectsByType`, etc.)
