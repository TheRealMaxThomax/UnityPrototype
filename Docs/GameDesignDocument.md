# [Working Title] — Game Design Document

> Status: living document. Numbers marked `TBD`/`~` are placeholders to be tuned during prototyping, not final balance.

---

## 0. Current Plan — reduced v1 ship target (locked 2026-11-30)

**This is the scope we are actually shipping first.** Everything below this section (Sections 1–12) is the *full long-term design*, kept intact and accessible as the reference for post-ship content and a possible future sequel. **Nothing below is deleted** — it is simply parked behind the v1 target until it is needed.

**v1 ship target (the finished game we aim to release first):**

- **A top-down 2D metroidvania-lite, command-a-minion-army action game** — the exact game already built, unchanged in genre or core loop.
- **1 hub** (ruined castle) — recruit Stone minions, spend Essence at the shrine.
- **1 area** (Stone land) — with metroidvania return-trips (Stone-count gate).
- **1 minion type** (Stone) — already fully built and playtested.
- **The Stone core is found midway** through the Stone area, returned to the shrine to unlock Stone upgrades (the "get stronger" beat).
- **1 boss: the goat** (Stone-core corrupted beast). Structure: meet it guarding the core → beat it once, it **flees** → pursue to the end of Stone land → **rematch, stronger** → kill it to complete the area.
- **~2–3 hours of content**, carried by the loop + return-trips + boss mastery — **not** map size.
- **No story content built for v1.** `GAME_LORE.md` stays untouched; the premise (ghost reclaims the castle) still fits and can be layered in later. v1 is purely "kill the goat that has taken over the Stone area."
- **Polish and "plays well" are the measure of done**, not content count.

**Explicitly *not* part of v1 (all parked, none deleted — see below):**

- Fire ring bearer + Fire minions (would become the next unlock if we continue).
- Areas 2–5, the other 3 minion types, parry (Stage 2), Stage 3 form.
- Castle residents, named/persistent Fiblets, hats, music band, day/night, Unleash, minion-only reach gates, rank-5 relics.

**Rule going forward:** ship v1 first, *polished and complete*. Only then, **if still motivated**, grow it by re-enabling parked items one at a time. If motivation runs out after v1, v1 is still a finished, shippable game — that is the goal.

**Open code/systems still needed for v1 (beyond content/polish):** pathfinding (NavMeshPlus or stair-steering) for cross-height Target Lock / minion routing.

---

## 1. Pitch

Top-down 2D, 16x16 pixel art, metroidvania-structured action game. You play as a **Summoner** — the ghost of a maker reborn — who once forged **five living cores and five rings** to create and command the **Fiblets**, elemental servants with names and personalities. Five **heroes** killed you and each stole a ring, enslaving the Fiblets, while the five cores were hidden in the wild and corrupt the beasts that found them. Years later an escaped Stone Fiblet returns your stolen ring and wakes you. Reclaim the five rings, recover the five wild cores, and rebuild your ruined castle — all while dodge, parry, and command an army of **named, persistent Fiblets** you can grow attached to. Full premise: `Docs/GAME_LORE.md`. Tone/lore inspiration: Elden Ring (environmental storytelling, short resident dialogue). Mechanical inspiration: Overlord (minion command), Pikmin (point-and-click squad control), Stardew Valley (castle restoration / return-to-hub loop — **not** a clock or forced day/night), Hollow Knight (currency + relic economy).

Solo developer project. **Scope discipline is a first-class design constraint**, not an afterthought — see Section 9.

## 2. Core Pillars

1. **Command, don't control.** The player doesn't directly control minions in combat — they point, click, and react. Skill expression comes from positioning and timing, not micromanagement of individual units.
2. **You are fragile, they are expendable.** The player character is weak early and never a damage-soaking tank; minions die permanently. Tension comes from protecting a resource (minions) you can't easily replace mid-run, not from player HP alone.
3. **Every lock has a key you already understand.** Progression gates (walls, vines, water crossings, etc.) are always solved by minion types/quantities the player already has, teaching mastery of existing tools instead of constantly introducing new ones.
4. **Small map, big memory.** Metroidvania structure with 5 areas — the map should reward remembering "I saw a lightning-locked door back there" rather than needing a quest marker.

## 3. Player Character

### 3.1 Movement
- Free/continuous movement for player, minions, and enemies (not grid-locked) — only the environment (Tilemap geometry/collision) uses the strict 16x16 grid. WASD movement, cursor-aimed for minion commands (mouse-and-keyboard, no controller support planned initially).
- Left click (on ground/enemy): send **all currently active minions** to that tile (default). Sending only a specific type is an intentional narrowing action (see Tab, below), not the default.
- **Two command modes (Overlord-inspired), toggled by a dedicated key (`Left Alt`):**
  - **Sweep (default):** every left click is a move-to-position order — minions travelling to (or holding position at) that spot automatically engage the nearest enemy that comes within their own short aggro range along the way, so one click can sweep several nearby enemies into combat across the group rather than requiring one precise click per target. Also intended to cover future non-enemy interactables (e.g. opening a chest) the same way — walk near it while Sweeping, engage it automatically. A new Sweep click never interrupts a minion already fighting (only the target dying or a recall breaks that off) — Sweep is meant to be "set several minions loose at once," not something that yanks an engaged minion off its target every time you click again for someone else.
  - **Target Lock (toggle on):** a single, deliberate, specific order — clicking an exact enemy forces **all** active minions to attack that one specific enemy (for picking one priority target out of a crowd), or clicking empty ground sends them to hold that exact spot with **no auto-engagement of anything nearby** along the way or once there. Every new click while Target Lock is on always overrides whatever minions were doing, including cancelling an active attack to redirect — it's the "I mean exactly this, right now" mode, as opposed to Sweep's "handle what's nearby yourselves."
  - Auto-engagement (Sweep) deliberately never triggers while minions are just passively following the player with no command given, or while recalling — only while actively carrying out an explicit Sweep order. Keeps minions feeling under control rather than freelancing.
- A minion holding position after arriving at a command (either mode) gives up and resumes following the player if nothing happens for 10 seconds, rather than holding that spot forever — resolves the timeout question from Section 11.
- Right click: recall all minions — they **physically run back** to the player (no instant snap), forming up once they arrive. This means recall is a "start heading to safety now" command, not a guaranteed-safe panic button — minions can still take damage while running back if enemies are near their return path.
- Tab: **tap** to cycle which single minion type is "selected" (narrows the left-click target from "all" down to just that type — used for gated obstacles/combat puzzles that need a specific type). **Hold** to open a radial selection wheel to jump directly to a specific type. (Input System note: implemented via a "Tap" vs. "Hold" interaction on the same binding — see Section 12.)

### 3.2 Power Forms (progression gates the player's own combat kit)

Exact creature/theme for the player character is still undecided in detail — see Section 11. **Lean (2026-07-21):** small figure that gains visible armour across the 3 stages (helmet → pants+shield → full torso set). **Colour (locked 2026-12-11):** cool-grey body with white (essence) accents; later helmet/armour from cool grey; white hero accents for summon / ring / core — `COLOUR_PALETTE.md`. Purple scheme removed entirely. The 3-stage capability-gated structure below holds regardless; "Ghost/Humanoid/Knight" remain placeholder labels for the stages, not a locked-in creature name.

| Form | Unlock point | Capabilities |
|---|---|---|
| **Stage 1** (start) | Game start | Dodge only. Fully defensive — no offensive player actions. |
| **Stage 2** | **After Area 1’s Fire ring bearer** (lean 2026-10-09): forge drops the **Master Shield** → parry (+ Stage 2 stun). **Code parry still Phase 5** (Section 9). Story: `GAME_LORE.md`. | Dodge + Parry + Stun. Adds a counter-offensive option. |
| **Stage 3** (final form) | TBD — likely after Area 3 or 4 boss | Dodge + Parry + Stun + one offensive ability (candidates below, not finalized). |

**Knight offensive ability candidates (pick one, don't build all):**
- Rally: temporarily buff all active minions' damage/attack speed.
- Ground Slam: AoE stun around the player.
- Minion Shotgun: pull nearby minions into the player, launch them as a burst attack.

*Decision needed later, not now — flag as an open question in Section 11.*

### 3.3 Stage 1 Dodge (locked 2026-07-26 — **playable**)

**Role:** personal defense for elites / mini-boss / boss / some ranged specials. Rat-type basics are about spacing and not getting cornered — not the main dodge classroom.

**Input:** `Dodge` action, default **Space**. Ignored while `HitStopLock.IsFrozen` (no queue) or `DefeatHandler.IsControlLocked`.

**Motion:** short dash (~**3 tiles**, dash duration default **0.14s**) along current move input (diagonals OK), or **last cardinal facing** if standing still. Walls stay solid; **pass through enemies** for the dash. No new dodge animation sheet.

**I-frames:** **0.12s from press** via `Health.GrantInvulnerability` — ends before dash finishes (small vulnerable tail). Separate from post-hit `Health` invuln (~0.5s). Tuned 2026-07-26 after playtest (was 2 / 0.22 / 0.2 — felt like a faded walk).

**Cooldown:** **1.5s** from press (anti-spam; tuned 2026-07-26 — 1.0 felt too spammy).

**Feel v1:** `PlayerDodgeFeel` — sprite afterimages + slight body fade. Foot dust later/optional.

**Scripts:** `PlayerDodge` + `PlayerDodgeFeel` + `PlayerInputReader` (`DodgeRequested`) + `PlayerMovement` yields while `IsDodging`.

**Parry (Stage 2, later):** shorter window than dodge i-frames (**lean ~0.06–0.08s** active — see Section 11); yellow `!` = parry-only (dodge still gets hit). Ranged parry-reflect = upgrade, not base.

## 4. Minions

### 4.1 The Rule of 5
- 5 areas, 5 minions types, 5 main bosses, 5 mid-bosses, max party size 25 (5 per type at full symmetry, though any distribution is allowed).
- Minion-type unlock **revised 2026-10-30** — see **Unlock / area order** below (**recover a ring** to summon that type; Stone at start from the escaped opener). Story: `GAME_LORE.md`.

### 4.2 Minion Types (working list — abilities/names not final)

| Type | Theme | Combat special (player-fired when charged) | Area gate example |
|---|---|---|---|
| Stone | Tank/breaker | Leap slam → knockback/knockup + short stun (single target; AoE later via upgrades) | Break stone walls (~5 needed) |
| Fire | DoT/burn | Applies burning effect | Burn vine blockages (~10 needed) |
| Ice | Utility/control | Slows enemy **move speed + attack speed** | Freeze water so the player can walk across (~15 needed) |
| Lightning | Chain damage | Ricochets to nearby enemies (chain count scales with upgrade level) | TBD |
| Nature | Sustain | **Charged special** lifesteal (on that special’s hits — **not** every basic peck). Early unlock is fine if it stays special-gated; passive swarm lifesteal would fight the expendable pillar. | TBD |

**Unlock / area order (revised 2026-10-30):** story seats / why = `GAME_LORE.md`. Play rules:
- **Ring = summon; core = power.** You can **summon a type once you hold its ring**. Summoning without the core is possible but at **reduced potential**: until you recover the **core**, that type fights with **basic attacks only — no Ult (charged special) and no upgrade tree**. Recovering the **core** unlocks the type's **Ult** (its charged special) **and** its **upgrade tree** (ranks 1–4 + rank-5 relic). The **ring contains** the core's power, so a core can't be recovered/contained without a ring (why the cores stayed wild).
- **Opening = Stone ring returned** (a freed Stone Fiblet brings back the lost Stone ring). Area 1 is the **Stone land** (core leak, goat mid-boss example). You have Stone from the start. The Stone **ring bearer is not here** — they are the **final** boss in the **rich capital** (ringless since the start, dangerous via wealth + allies).
- **Shape of Areas 1–4:** walk the **warped land of the type you already have** (mid-boss = that land’s **core**). The **main boss at the end sits in a different environment**. Beat the ring bearer → **claim the next ring**. Die before that kill = no next ring.
  - **Area 1:** Stone country → goat/core → **fiery forge**, **Fire ring bearer**, claim Fire ring, **Master Shield** (parry later; one-off). Stone-only until that kill.
  - **Area 3 end = Lightning ring bearer** (locked 2026-10-09, name updated 2026-10-30). Extra reward **lean** (pick one later): a **tech item**, and/or a **teleporter / map-access** tool (hub Lightning-pad shortcut, Section 11). Not a second shield.
  - **Area 2 vs 4 lean (2026-10-09):** **Nature ring bearer at end of Area 2** → Area 3 is **Nature land** ending in the **Lightning** seat. **Ice usurper = Area 4** (mountains). Swap if lifesteal is ever made a **passive on basics**.
  - **End of Area 4** = claim the **last** ring (Ice on this lean).
- **Area 5:** last type’s **core**, then the **rich capital**: the **Stone ring bearer** / leader, remaining Stones. No sixth type.
- Pillar 3: gates use types you already have. Wild land colours follow **cores** (`COLOUR_PALETTE.md`), not necessarily the forge at the far end.

**Minion art (locked 2026-07-25):** all five minion types share the **same base sprite sheet / silhouette / Idle+Walk set** — differentiated by **type colour** (and later, optionally, small extras like different horns). Same Animator layout / slice sizes across types. Keeps animation and outline-shader work shared; new types are mostly recolour + data.

All minions share the same basic attack; the special move is what differentiates them. Basic attack should be tuned to feel useful on its own — specials are a bonus, not the whole kit.

**Special charge & fire (locked 2026-07-24; Slice B detail 2026-07-25):**
- Each minion charges **only itself** by landing basic hits (hit-count fill). Default **hits-to-full = 10** (tunable; may differ per type later).
- When full, that minion shows a **type-coloured ready outline** (loud — Stone orange, Ice blue, etc.; muted body stays muted — see `COLOUR_PALETTE.md`). Glow **only when full** — no partial-charge glow. Outline = **custom sprite shader + material** (`Custom/MinionReadyOutline`; not a duplicate-sprite fake); feel script toggles it on/off.
- Charge **consumes when the special starts** (e.g. Stone leap begin), not on land.
- Specials do **not** auto-fire. Dedicated key **`F`** (rebindable later): by default **every ready minion** uses its special; if Tab has narrowed selection to a type (e.g. Stone), **only that type’s ready minions** fire. Lets the player bank specials and dump them on demand.
- **Must have a combat target** to fire — if a minion isn’t targeting an enemy, it doesn’t use its special on that press.
- **Area gates are separate** from charged combat specials. Wall-break / vine-burn / water-freeze (etc.) may use their own interaction or custom animation later — they do **not** consume or share special charge.
- **Charge readout (deferred):** optional hit charge text e.g. **`4/10`** while hold-to-reveal — parked; ready outline + SFX are enough for v1. Not built.

**Stone special (locked 2026-07-24; stun added 2026-07-25):**
- **Move:** big leap toward the current attack target, land **just short** of them, slam that **single** enemy (AoE radius = later upgrade, not v1).
- **Damage:** `basicDamage × specialDamageMultiplier` (default multiplier **1.5**, tunable; upgrades can raise e.g. to 2.0). Scales with basic-damage upgrades so the special doesn’t fall behind.
- **Knockback:** scripted shove **1 tile** (tunable on attacker `CombatKnockback`), direction = **away from Stone toward the target at land**, plus tunable **knockup** (sprite hop / shadow stays grounded — same Visual pattern as the leap). **Killing blow:** knockback first, then damage → death feel; `KnockbackVictimLock` + `Enemy` defers `Rigidbody2D.simulated = false` until shove ends. Leap **tracks moving targets**; whiff if land farther than `slamHitRange` from target feet.
- **Stun:** short post-hit stun (can’t move or attack) after the slam — special-only, not on basics. Default duration short (~0.5s tunable); longer stun = future upgrade. Distinct from shove-window `HitStopLock` freeze (that only covers the knockback itself).
- **Leap range:** separate tunable (`leapRange`), **not** hard-tied to `aggroRange` or `attackRange`. Default **5** (same starting number as current Stone aggro — retune independently later).
- **Presentation (v1):** sprite hops up on local Y via shared `SpriteHopState` / `SpriteHopFeel`; **feet/collider + ground shadow stay on the floor**. Hierarchy: root → `SortAnchor` (Sorting Group) → `Visual`; `Shadow` sibling of SortAnchor. Windup crouch → leap → land squash (`StoneLeapFeel`, leap-only). Shadow shrinks with height on leap **and** knockup (`HopShadowFeel`; peak automatic from hop writer). No required rock-overlay art for the slam.
- **Build order for Stone special:** (A–C2) ~~done / playable~~ — charge, outline, slam CC, stun stars, leap feel, SortAnchor, landing `stone_special_slam` at feet. Hold-to-reveal HP bars ~~done~~; charge `4/10` text stays deferred.
- **Leap feel (locked 2026-07-25):** body squash/stretch = **special-leap only** (intentional slam read). Shadow shrink = any hop (leap + knockup). Windup default **0.15s**.

**Ice special (intent locked 2026-07-25 — not built yet):** combat special slows both **movement speed** and **attack speed** (not move-only). Area gate (freeze water) stays separate from the combat special.

### 4.3 Minion Upgrades
- Each minion type has **5 upgrade levels** (per-type, not global), e.g., Lightning ricochet count increases by 1 per level (1 → 5 ricochets). Combat specials are available from **type unlock** (Stone at start; later types when that area’s main boss dies — Section 4.2). Shrine ranks still need Type Essence.
- **Type Essence** (e.g. Stone Essence, Fire Essence — own sprites; distinct from white common **Essence**): each land’s **core** of that type. Fiblets have magic **without** a core, but not full strength — **returning the core to the shrine** is how that type reaches potential (ranks). Mid-boss nested on the hidden core; **defeat it → take the core** to the shrine (Section 6 / `GAME_LORE.md`). Example: Area 1 goat → Stone core. Specials stay available at type unlock — the core opens the upgrade tree, not the first special. Old mapping “this area’s *main* boss = this type’s relic” is **dropped**.
- **Ranks 1–4:** buy with white Essence; cost rises each rank.
- **Rank 5 (capstone):** gated by a harder **Relic / metroidvania find** (**lean B** — puzzle, side path, or needs other minion types / higher counts). Bigger power jump than 1–4. **Lean C** (extra dedicated boss per type) only if near end of production and time allows — not the default plan.
- Global minion upgrades also exist (all minions get more HP, base damage, move speed, etc.) via base upgrades — stacks with per-type levels.

### 4.4 Minion Death & Recruitment
- **First unlock of a type = its ring** (Section 4.2 / `GAME_LORE.md`). Stone = the ring the opening Fiblet returned. Later types = claim that ring bearer's ring on victory. Not purchased at base, not the mid-boss, not the core (the **core** is the *power* unlock, separate).
- **Replacements / capacity:** once you hold a ring, dead field fiblets are lost until you **summon more** at the hub (cost TBD). You are still weak — **only so many at a time**; capacity upgrades = power growing back. Hub tops up / raises the cap — it does **not** grant a type whose ring you don't hold.
- This makes the recall (right-click) mechanic meaningfully risky/valuable — losing minions has a real cost.
- **On the unified defeat/forced-return event (Section 7):** any minions still alive at that moment are auto-recalled safely back to base along with the player — only Essence held at the time is at risk (Section 7), and only minions that had already died in combat *before* that moment are lost. Being forced back by bad timing should never itself cost you minions; only losing them in a fight does.

## 5. Combat

- Point-and-click targeting for minions; player must reposition minions away from incoming AoE telegraphs to avoid losses, or recall them into a tight defensive formation.
- Enemies also directly threaten the player, independent of minions — player must simultaneously manage minion positioning and their own dodging/parrying.
- Tab-cycling minion types applies in combat too, enabling "combat puzzles" (e.g., a boss arena requires routing 5 fire minions to a specific object mid-fight to progress the encounter).
- Bosses: 5 main bosses (the five ring-bearing families; Area 5 = the **Stone bearer** who lost their ring at the start; a new ring on kill except Area 5) + 5 mid-bosses (this land’s core-corrupted beast; the **core** on kill — Section 4.2). Both stay dead once defeated.

### 5.1 Health model
- **One shared underlying health system for every actor** (player, minions, regular enemies, bosses) — a plain numeric current/max HP value with a damage method, not per-actor-type health logic. What differs is purely *display*, not data:
  - Player: numeric HP rendered as Zelda/Minecraft-style hearts (half-heart granularity).
  - Minions: numeric HP — no persistent per-minion bar by default (fragile/expendable); visible via the hold-to-reveal bars option below, and/or a damage flash. Exact heart-style vs bar chrome still tunable later.
  - Regular enemies: numeric HP, not constrained to "heart" values. **World-space mini HP bar** appears after first damage and **fades after ~2–3s with no further hits** (avoids permanent clutter). Not a full-time HUD element.
  - Bosses: numeric HP, dedicated Elden Ring-style screen-anchored health bar.
- **Hold-to-reveal all bars** (**playable 2026-07-28**): hold **Left Shift** (`RevealHealthBars`) shows mini HP bars for minions + regular enemies (same `MiniHealthBar` / `FadeHealthBar` widgets). Release hides again unless a bar is mid post-damage fade (~3s; timer pauses while held). Player stays hearts-only. Minion special charge **`4/10`** text deferred (ready outline + SFX enough for now).
- This means enemy/boss HP numbers are never forced to line up with player heart values — a swarm of minions chipping down a boss's health bar and a sword hit taking the player's hearts down are balanced completely independently.
- Minion-swarm-vs-single-target damage output is balanced via per-hit damage + attack cooldown numbers (not a hard physical crowding cap) — see Section 11 for the related collider-size note.
- **Heart / damage units (locked 2026-07-26; whole-number combat locked 2026-07-27):** half-heart = `1` HP. Attacks deal **one shared damage number** to whoever they hit — no separate player-vs-minion damage conversion. Player fragility comes from a **small max HP**, not a different health class. **No fractional combat amounts:** `Health` half-up-rounds damage/heal (`1.4` → `1`, `1.5` → `2`) before apply — multipliers like Stone special `×1.5` still exist in data, but the landed hit is always a whole number.
  - **Phase 2 start kit:** Player `maxHealth = 4` (2 hearts). Rat `5` HP / bite `1` (½ heart). Stone `10` HP / `1` damage (same ~5-hit Rat kill as the old 10 HP / 2 dmg pair; nudge in playtests). Prefab values set in Editor (2026-07-26).
  - **Author enemy `attackDamage` in player-heart terms first** (½ / 1 / 1½ hearts…). Minion/enemy *max* HP can be higher so they take more hits; that does not change how hard their attacks hit.
  - **Progression = small nudges** on the same scale (e.g. minion damage 2→3, minion HP 10→12, next enemy bite 2–3). Avoid large jumps that erase the heart fantasy. Essence player-HP upgrades = +1 heart (`+2` max HP); skipping them keeps the player glass against later harder hits — intentional tension.
  - **Player post-hit invulnerability:** `Health.Invulnerability Duration` ≈ `0.5s` on Player (0 on others). Healing pickups / base heal — undecided; not required for first player-HP slice.
  - **Player defeat (Phase 2 — playable 2026-07-26; hub return + Essence bloodstain code written 2026-12-12, Section 6.1):** on HP 0 — lock player + minion commands immediately (minions keep current AI); `DefeatScreenFeel` darkens to black + `YouDied_sprite`; when black, freeze world (`timeScale = 0`), hold ~1.5s, drop Held Essence as the bloodstain, then load `CastleHub`. `DefeatHandler` on Player (Feel slot may stay empty — auto-finds).

### 5.2 Combat presentation (locked — scope discipline)
No per-direction attack / hurt / death animation sheets on characters. Characters keep **Idle/Walk** only; combat reads through shared feedback + overlay FX (Vampire Survivors / Stardew-slime style). Saves drawing every facing × every enemy/minion attack.

- **On any successful hit:** target **flashes red** (`DamageFlash` — body tint; not the same as white hit-spark FX).
- **Basic single-target hits (minion basics, etc.):** spawn a short **hit-spark / small slash FX on the victim** (shared FX prefabs). Default spawn point = **visual center of the victim’s sprite slice** (e.g. `SpriteRenderer.bounds.center`) — not the feet Transform, and not a separate authored hit-bone yet. Confirms “this one got hit.” Attacker stays on Idle/Walk for art. **Optional attacker juice — pick one later if basics feel lifeless, don’t stack:** (a) **tiny lunge** (nudge toward the target for a few frames, then settle — not a jump arc), (b) **attack tilt** (lean a few degrees toward the target), or (c) **scale punch** (brief size pop). Default Phase 2 can ship flash + hit-spark only; A/B test these in play.
- **Enemy click-target box = sprite slice:** Target Lock’s trigger `BoxCollider2D` matches that enemy’s drawn slice (pixels ÷ PPU), offset for Bottom pivot so it covers the body — see `COMPONENT_CHECKLIST.md`. Feet circle stays for walk collision only.
- **Wide weapon / AoE swings (e.g. a swordsman enemy):** Vampire Survivors-style **large slash arc FX** that is the attack itself — not just a spark on one victim. The slash plays in front of the attacker and can damage **multiple** minions/player caught in the arc. Same presentation language as hit sparks (overlay FX, no 4-dir attack sheets), but different size/role: **attack shape + multi-hit**, often paired with a telegraph beforehand (Section 10 `AttackTelegraph`).
- **Scale punch:** code briefly bumps visual `localScale` (e.g. 1 → 1.15 → 1). Zero new art.
- **Attack tilt:** code rotates the **sprite child** a few degrees toward the target, then eases upright. Keep Rigidbody Freeze Rotation Z so physics doesn’t spin.
- **Tiny lunge:** code briefly offsets the attacker toward the target, then returns. Strongest “I struck” read of the three; keep amplitude tiny or a dense swarm looks messy.
- **Specials / signature reads:** move-specific tells without 4-dir attack sheets. **Rat bite** = overlay spark/chomp. **Stone special** = big sprite hop (feet + shadow stay grounded) + land slam + knockback/knockup on victim; rock overlay not required — optional **landing dust** later. **Squash/stretch** on Stone jump and **shrink shadow at apex** = later polish.
- **Airborne visual convention:** hopping actors use root → **`SortAnchor`** (Sorting Group at feet) → **Visual** (body SpriteRenderer + Animator); **Shadow** is sibling of SortAnchor (not under the group). Shared `SpriteHopState` (`Height` + `PeakHeight`) / `SpriteHopFeel` lift Visual only — group stays at feet so Y-sort doesn’t put airborne bodies behind enemies. `HopShadowFeel` scales Shadow from Height/PeakHeight. `MinionAnimator` / `EnemyAnimator` / `HitStopLock` / `DirectionalShadow` find Animator on Visual. `DirectionalShadow` must target the Shadow child only (never the body renderer).
- **Authored gameplay effects** (data-driven, Section 10): knockback (+ optional knockup hop), bleed/burn DoT ticks, slow, etc. — only on the moves that should have them. Default basics = damage + flash/FX, **no knockback** (Stone special etc. may knock — Section 12 actor-collision feel). `CombatKnockback` lives on the **attacker**, not every victim.
- **Status presentation:** tint/icon/particles on the feel side; logic stays in shared effect components.
- **Damage number popups (deferred polish — logged 2026-07-26):** Stardew-style floating digits on hit showing damage dealt. Feel-only (subscribe to `Health.Damaged`); helps small-number / upgrade readability. **After** player hearts HUD + death — not ahead of that slice. Watch swarm clutter (many minions × many enemies); may need spacing/caps or quieter rules for swarm hits vs player/boss hits.

**Phase 2 build order for this feel:** (1) flash + small hit-spark FX on single-target basics, (2) fade-on-damage enemy bars, (3) enemy chase → hit (Rat first; **no telegraph on basic melee** — telegraph reserved for specials/AoE; wide multi-hit slash arcs when a swordsman-type shows up), (4) **Stone special slice A** — leap + land hit + knockback/knockup (`F` while targeting in leap range; charge ignored) — **playable**, (5) Stone special slice B — charge + ready glow + charge-gated `F`, (6) polish follow-ups — Stone squash/stretch, apex shadow shrink, landing dust / hold-all-bars / **damage number popups** / etc.

## 6. Progression & Base

Two-tier resource economy (Hollow Knight-inspired, reskinned to fit the story), replacing raw multi-material gathering:

1. **Essence** — common (white) currency. Fragments of leaked magic (your power in the land). Dropped by killing enemies and breaking warped environment objects. **How much** tracks how much that creature soaked from a core (lean — numbers TBD): a starting Rat barely drew any → small drop; later elites more; the mid-boss is sitting on the core so it is the outlier (and drops the **Type Essence core** itself, Section 4.2). Buys frequent upgrades: per-type ranks 1–4, global minion buffs, player HP. Auto-collected on pickup.
2. **Type Essence** (Stone / Fire / Ice / Lightning / Nature Essence) — that land’s **core**, own sprites. Recovered when you beat the mid-boss **bound to it** (Section 4.2 / 4.3 / `GAME_LORE.md`). Returned to a matching **base shrine** to unlock that type’s upgrade tree. Not the same item as white Essence.
3. **Other Relics** — rare, named, hand-placed (hidden nooks, optional paths, tougher elites, etc.). Gate capstones (e.g. per-type **rank 5**) and form-specific upgrades. Descriptions double as lore delivery.
4. **The five Rings** — unique. Forged channels that summon + command one Fiblet type each; one stolen by each of the five heroes (the **ring bearers**). Recovering a ring unlocks that type's summoning. The final Stone bearer lost theirs at the start — completing the set of five rings + cores is the endgame (`GAME_LORE.md` §4 / §8). What happens *mechanically after* the last fight (ending beat / extra cap / NG+) is not designed yet (Section 4.4).

Other notes:
- No inventory/chest UI — everything is either auto-collected (Essence) or a fixed narrative pickup (Relics / Type Essence).
- Base upgrades: visual + functional (e.g., +1 max minion capacity, unlock new features), spent from Essence/Relics as above.
- **Per-type upgrade shrines (locked 2026-07-26):** side hall of **five stone pedestals** — start **broken/inert**. When you return that Type Essence, the pedestal **glows in that type’s ready-outline colour** (Stone orange, Ice blue, etc.) and the **Type Essence sprite floats above** it. Interact to buy that type’s upgrade ranks.
- **Scarcity by design:** Type Essences and rank-5 Relics are placed 1:1 with what’s needed — decide per item during content planning.
- **Essence capacity (locked 2026-12-12 — reverses the old "no carry-capacity system" line):** two caps stop early hoarding, so players can't buy upgrades too early. **Carry cap** = max **held** Essence on a run; **Storage cap** = max **stored** (banked) at the hub. Both start small and are raised **only by a rare, find-exclusive item — never by spending Essence** (otherwise players could farm Essence to buy past the cap, which defeats its purpose; decided 2026-12-12; the item's identity is open — Section 11). Full Essence economy spec: **Section 6.1**. Return-to-hub pressure still also comes from recruitment, upgrades, and Essence drop on defeat (Section 7), not a timed night lockout.

### 6.1 Essence economy (locked 2026-12-12 — build tracker in `SESSION_NOTES.md`)

- **Held vs Stored.** **Held** = Essence carried on the current run (capped by the carry cap). **Stored** = banked at the hub (capped by the storage cap), safe from death. **Banking is automatic (decided 2026-12-12):** on entering the hub, all Held moves into Stored permanently — no button. If the orb is full, whatever doesn't fit **stays Held on the player** (never thrown away) and drains in later: the moment room opens in the hub (Essence spent, or a capacity level raised) the leftover moves automatically. Nothing banks while out in the field.
- **Kill → instant credit (Elden Ring style).** When an enemy dies its **Essence Value** is added to Held immediately — no pickup to walk over. Any kill counts (player or minion landing the blow). Feedback: small VFX + SFX at the corpse, and the HUD shows `+N` under the amount. If the carry cap is nearly full, only what fits is gained (what happens to the overflow is an open question — Section 11).
- **Per-enemy value.** `EssenceReward.essenceValue` is an Inspector field on each enemy prefab (Rat small, elites more, mid-boss the outlier; `0` = nothing). Amounts are playtest numbers — don't invent a loot table.
- **Death → bloodstain (Souls-like).** On player defeat, all **Held** Essence is dropped as a **physical, reclaimable bloodstain at the death site**; Held becomes 0. The player wakes at the hub (healed). Walking back to the bloodstain and pressing **E** returns that Essence to Held. **Only one bloodstain exists at a time:** dying again before reclaiming it removes the old one for good and drops a new one (holding the new, usually smaller, Held amount) at the newest death site. **Stored Essence is never at risk.** (Walk-over reclaim instead of E is a one-line change if E feels bad in playtest.)
- **Hub respawn.** Player is fully healed. Minions alive at the moment of death are safely recalled and healed; minions that already died stay dead until re-summoned at base. *(2026-12-12: the physical respawn of surviving minions in the hub is deferred to a later slice — their HP is recorded only.)*
- **HUD (Max builds the art when that slice comes):** small Essence glyph sprite + `held / carry cap`; `+N` shown under it on gain. No HUD for it exists yet.
- **Persistence:** runtime-only for now (static holder, resets when the game quits). A real save file is the later `SaveSystem` (Section 12).
- **Upgrades:** white Essence is spent at the Essence Orb on the frequent upgrades (minion ranks, player HP, global buffs — Slice E). **Carry-cap and storage-cap levels are NOT bought with Essence** — they need a rare find item (identity open, Section 11; its own later slice). Current cap numbers in `EssenceState` are **placeholders**.

### 6.2 Where Essence and Relics are spent — the three shops (drafted 2026-12-12 from Max's plan)

Three places, split by **what you pay with** and **what kind of upgrade it is**. The UIs are **not built or designed yet** (Slice E and later) — this is the map they get built from.

| Shop | Where | Pays with | Sells |
|---|---|---|---|
| **Essence Orb** | Hub (`EssenceAltar`) | **White Essence** (spent from **Stored**) | The frequent, "Essence-flavoured" upgrades: **Player Health**, **Minion Damage**, **Minion Health**, **Minion Attack Speed**, **Reach** (locked 2026-12-12 — it feels like an Essence upgrade, not a gear upgrade; the 5 "Extend Reach" steps), and possibly Minion Capacity (open fork below). Opening the orb's shop UI is also where **Stored Essence is shown** (no always-on world label / hub HUD for it — decided 2026-12-12). |
| **Goblin's Workshop** | Hub room run by the **rogue mountain goblin engineer** (`GAME_LORE.md` §10 — one of the first castle residents you recruit) | **Relics / the rare find currency** (never Essence) | The gear-flavoured, one-off upgrades: **carry cap** + **storage cap** (Section 6.1), **dodge upgrade**, **parry / Master Shield upgrade**, **knife (Spirit Sever) upgrade**, tech items (map / teleporter — Section 11), and whatever else comes up. |
| **Type Shrines** | One room per minion type, each with its own altar (Section 6 per-type shrines) | **White Essence** (+ a **Relic** for the final rank) | That type's upgrade line. |

**Core / shrine model (Max, 2026-12-12 — consistent with Section 4.2 / 4.3):** without a type's **core**, that Fiblet type can't use its **Ult** (charged special). Retrieving the core (defeating the mid-boss bound to it, returning it to its room) unlocks the **Ult** and opens that type's **5-step upgrade line**, which is then bought with **white Essence**. **The final step needs a special Relic as well** (locked — "rank 5 needs a Relic", Section 4.3). *Small open point:* does the retrieved core itself count as level 1 (so four purchases take you to level 5), or is it five purchases on top of the core? Settle when the shrine is built.

**Minion capacity — open fork (decide at Slice E/F, don't pick in code yet).** Three options on the table:
1. **Essence-only at the orb**, held back by steeply rising prices.
2. **Rare find item only** — a special upgrade you only get by exploring (rewards exploration, like the capacity upgrades).
3. **Both:** costs Essence **and** the rare item, bought at the orb.
Leaning note: option 3 keeps the "find something in the world" reward *and* the Essence sink, and could also be gated by the carry/storage caps. Not decided.

**More Essence Orb upgrade ideas (candidates only — not locked, keep nudges small per Section 5.1):** player/minion **move speed**; a small **heal on returning to the hub**; **Essence-gain bonus** (+% per kill — watch that it doesn't undo the capacity gate); dodge cooldown / i-frames could sit at the orb **or** the Workshop (the dodge upgrade is currently planned for the Workshop).

**Castle feels alive (lean, 2026-12-12 — presentation, not gameplay truth):** Fiblets wander the hub doing their own thing, and **how many appear = your current minion capacity**. At capacity 1 the castle is nearly empty; as capacity grows it fills up and feels lived-in. Capacity stays the gameplay number; the wandering is feel-only and reads it. Ties into the persistent-Fiblets idea (names / hats — `GAME_LORE.md` §10) and the deferred "surviving minions respawn in the hub" slice. Needs: cross-scene minion state first. Not built.

## 7. Defeat, return-to-hub, and (optional) day/night look

**Forced Stardew-style night pressure — dropped 2026-07-28.** Players already have strong reasons to return to the castle: recruit replacements, spend Essence at shrines, restock capacity. A timer that flips the world dangerous and *forces* you home added systems (clock, safe-zone flags, forced rest) without fitting the reclaim-the-castle fantasy as well as Hollow Knight–style exploration risk.

- **Return incentives (the real loop):** dead minions → weaker until base recruitment; Essence/Relics → spend at hub shrines; defeat → wake at hub (below). Shortcuts home (Section 11 world layout) make long runs feel good, not mandatory for a day timer.
- **Unified defeat → hub:** no traditional game-over. On player HP 0: drop held (uncollected) Essence at the death site, auto-recall surviving minions safely with the player (Section 4.4), wake at the castle hub. Recovering Essence means fighting back through respawned regulars — same Souls-like risk without a night lockout. (Stricter permanent-loss mode = possible future difficulty option only — Section 11.)
- **Enemy respawn:** resting / returning to hub / defeat wake can respawn regular enemies; mid-bosses and main bosses stay dead once defeated.
- **Optional cosmetic day/night (lean, not required for v1):** lighting / ambience that cycles for mood is fine later. Night must **not** buff enemies, force return, end the “day,” or block leaving the hub. If it never ships, no problem.
- **Mid-boss role (no night safe-zone):** Earth creature **bound to this land’s Type Essence core** (the relic is the core). Permanently removed once defeated; often opens or hints a **shortcut toward the castle** — not “this path is safe at night.” New fiblet types come from the **main boss**, not here.

## 8. Story & Lore

**Full working premise, names, route story, and still-open lore questions:** `Docs/GAME_LORE.md`. Do not duplicate the bible here.

**In play (locked 2026-10-09, revised 2026-10-30):** the *player* starts knowing nothing; the *character* (the Summoner) remembers. Drip via relic/item text + environment + a small cast of castle residents giving short conversations (not dialogue trees). No opening recap, minimal-to-no cutscenes.

- **Opening beat (lean 2026-10-30):** the Stone and Ice ring bearers war over goblin-mountain deposits; the Stone ring is knocked loose, a freed Stone Fiblet returns it to your corpse and **awakens your ghost**. Placement + later relic text, not a cutscene. Player creature/theme still open (Section 3.2 / 11).
- Relic descriptions double as lore delivery (Section 6 / 10).

## 9. Scope Strategy (solo-dev reality check)

This design combines a lot of independently complex systems: minion RTS-lite control/AI, multi-form action combat, 25 unique ability variants (5 types × 5 levels), 10 boss fights, base building, optional cosmetic day/night look, gathering/scarcity economy, and permanent-death recruitment. That's a legitimate amount of scope — comparable to a small studio's first commercial release, not a weekend project. It is **achievable solo**, but only if built in strict phases, each one validated before adding the next layer of complexity.

### Recommended phase order (Built vs. not built — keep current as phases complete)
1. [x] **Vertical slice (do this first):** WASD player (Stage 1 form only), 1 minion type (Stone — simplest kit), left-click send/attack, right-click recall (run-back), 1 small hand-built area, 1 simple enemy type, no day/night, no base upgrades, no boss yet. Goal: prove the command-and-recall loop is fun.
1.5. [x] **First-pass character art + walk animation:** hand-drawn Player / Stone / Rat sprites in Aseprite + Idle/Walk Animator plumbing. Temporary learning art — expect to remake later. **Env tiles:** custom over time (locked 2026-10-06, §11 / §12) — packs are leftover filler on the hub until replaced. Goal: characters read as characters, not placeholder squares, before combat depth.
2. [ ] **Combat depth pass:** add basic enemy AI with telegraphed attacks, player dodge, and minion death/loss. Implement locked actor-collision feel (Section 12) and combat presentation (Section 5.2): flash + hit FX, fade-on-damage enemy bars, overlay specials; no per-direction attack sheets. **Partial / playable:** Rat + Stone combat kit, death feel, hearts HUD, You Died stub, **dodge**, **combat SFX**, **damage numbers**, **hold-to-reveal HP bars** (Left Shift). Telegraphs wait for first special-attack enemy (Area 1+). **Full defeat→base after Main Hub exists.** Tab type-select when second minion type arrives. *Deferred:* minion special charge `4/10` text; Audio Mixer master + volume sliders; You Died / UI SFX.
3. [ ] **Main Hub + Area 1:** hub → **Stone land** (goat / Stone core) → **fiery forge**, Fire ring bearer, **claim Fire ring** + **Master Shield** (parry later). Stone-only until that kill. Hub summon = Stone replacements + first capacity upgrade. Telegraphs with first elite/special enemy. *Real level geometry → reconsider NavMeshPlus (Section 12) if minions stick.*
4. [ ] **Area 2 + Tab:** enter Fire land with Fire already unlocked; Tab type-select around here. *(Forced day/night pressure dropped — see Section 7.)*
5. [ ] **Player form 2 (Stage 2):** parry/stun added once combat depth from steps 2–4 is proven fun.
6. [ ] **Repeat 3–4 pattern for Areas 3–5**, adding remaining minion types, Stage 3 form, and final offensive ability.
7. [ ] **Content/polish pass:** lore text, environmental storytelling, art pass, balancing. Optional cosmetic day/night look if desired.

Do not build all 5 minion types, all 3 player forms, or the full base upgrade tree before the vertical slice (step 1) feels good. If the core loop isn't fun with 1 minion type, more minion types won't fix that — better to find out early.

## 10. Content Architecture Principles

**Core rule: build generic systems that take data, not bespoke code per piece of content.** Every time the design calls for "N variants of something" (minion types, upgrade levels, bosses, gate obstacles, lore items), the goal is one reusable system plus N data assets (Unity `ScriptableObject`s), not N separate implementations. This is the standing architectural commitment for the whole project, starting with the vertical slice — retrofitting it later is far more painful than building it in from the start.

Applies to:

- **Minion abilities.** Build a small library of generic effect components (`ChainDamage`, `DamageOverTime`, `Slow`, `Knockback`, `Lifesteal`, etc.), each with tunable parameters. A minion type + level is a data asset referencing which effect(s) it uses and what numbers apply at each of its 5 levels. Adding/rebalancing a level is editing data, not writing new logic.
- **Bosses & regular enemies share one framework — plumbing only, not movesets.** One boss "brain" (phase-threshold tracking, telegraph-then-execute attack pipeline, stagger/weak-point handling, health/reward wiring) reused across all 10 bosses. What's shared is *how* an attack is sequenced and warned-before-it-lands, not *what* the attack is — each boss's actual attack list, shapes (line/cone/circle/projectile/dash/summon), timing, phase behavior, and at least one bespoke signature move are fully unique per boss, authored in its own data asset (and, for signature moves, genuinely one-off code when a fight calls for it). Bosses should feel as distinct as any hand-built boss — the shared framework saves the repetitive bookkeeping, not the design/attack-variety work.
- **Area-gate obstacles are one component, five configs.** A single `MinionGate` component (fields: required minion type, required count, break-effect) reused for the stone wall, vine, freeze-water crossing, etc., rather than a bespoke script per obstacle type.
- **Upgrade trees share one data structure.** A generic upgrade-node type (cost, prerequisite, effect) backs both per-minion-type level-ups and global base upgrades — one system, two menus.
- **Relics/lore items share one `Item` asset type** (icon, name, description, effect) — since their descriptions double as lore delivery (`GAME_LORE.md` / Section 8), adding late-stage lore content is pure data entry.
- **Animation reuse via Animator Override Controllers.** Keep a consistent state-naming convention (Idle/Walk/Attack/Hurt/Die) across player forms, minions, and enemies so one base Animator Controller can be reused everywhere, only swapping which clips plug into which state per character.
- **Areas follow one repeatable template/skeleton:** entrance → early gated obstacle → exploration/gathering loop → mid-boss arena → more exploration → main-boss arena. Each of the 5 areas is still unique in content and feel, but design effort goes into filling a known shape rather than inventing structure from scratch each time.

This doesn't reduce what ships (still 5 minion types × 5 levels, 10 bosses, 5 gate types, full upgrade tree, full lore set) — it changes *how* that content gets built, trading one-off code (slow, bug-prone, hard to balance) for shared systems plus data (fast to iterate, easy to tune numbers in the Inspector without recompiling, and battle-tested by being reused constantly).

## 11. Open Questions / Decisions Needed Later

**Story still-open list** (what you fled, courier fates, realm name, etc.): `Docs/GAME_LORE.md` §10 — don’t invent those in code. Gameplay forks stay here.

- [x] **World layout — castle-centred radial** — **locked 2026-07-28:** castle hub is the **geographic centre**; Areas 1–5 sit around it and interconnect back home. **Not** a courtyard with five obvious locked doors. Early: **one clear exit** into Area 1; other area approaches are discovered over time. **Global north stays consistent** across scene loads (no 180° camera flips so “explore is always up”). Shortcuts home are core level design. Example leans (not locked content): Stone gate (e.g. ~5 Stones smash a cave wall into the castle); inert castle device + matching Lightning-area pad powered by many Lightning minions → two-way **teleporter** to hub — **natural grant point = Area 3 Lightning ring** (Section 4.2), vs a generic tech relic; pick when that area is built. Macro-sketch connections before painting full areas.
- [x] **Forced day/night pressure** — **dropped 2026-07-28** (Section 7): no timer, no night enemy buff, no forced return / forced rest. Hub pull = recruitment + upgrades + defeat→hub. Optional cosmetic day/night ambience later only.
- [x] **Multi-height elevation (sorting + collision + combat)** — **locked 2026-07-28 / tech locked 2026-08-02 / v2 playable 2026-10-11:** discrete **elevation** (0 = low, 1 = up stairs). Dual cliff walls per actor physics layer. Stairs/zones write elev; scene exits / teleporters later set **arrival** elev (not a global saved height). **v2:** per-actor elev on fighters (`ActorElevation` on Player/Stone/Rat); **combat/aggro same elevation** via `ElevationRules`. **Target Lock cross-height (2026-10-11):** minion keeps locked enemy and moves toward it but **no damage/special** until heights match (pathfinding to stairs deferred). `Docs/MAP_DESIGN.md`, `Docs/NAMING_CANON.md`.
- [ ] Final Knight-form offensive ability (Rally vs. Ground Slam vs. Minion Shotgun vs. other).
- [x] **Stage 2 unlock (story)** — **lean 2026-10-09** (Section 3.2 / `GAME_LORE.md`): Area 1 **Fire ring bearer** (forge) drops **Master Shield** → parry. **Build parry still Phase 5**.
- [x] **Don’t clone the shield** — **lean 2026-10-09:** five identical “boss drops a player toy” beats would feel samey. Ring / core / sanctuary already differ by role. Extra per-bearer kit only if a later area *needs* one.
- [x] Special-move trigger — **resolved 2026-07-24** (Section 4.2): per-minion basic-hit charge (default 10 hits), type-coloured ready glow, **`F`** fires all ready (or Tab-narrowed type only). Must have a combat target. Not auto-fire. Area gates stay separate from special charge.
- [x] Stone special move — **resolved 2026-07-24 / through C2 2026-07-25** (Section 4.2): full Stone special package **A→C2 playable** (including landing slam FX).
- [x] Minion shared sprite sheet — **locked 2026-07-25** (Section 4.2 / §12): all five types same base sheet/anim; differentiate by colour (optional horns later).
- [x] Ice combat special slow — **intent locked 2026-07-25** (Section 4.2): slows enemy **move speed + attack speed**. Not built yet.
- [ ] **Special status stacking** (Fire burn, Ice slow, Stone stun, etc.): refresh duration on re-apply vs allow stacking intensity/ticks. Undecided — charge gate soft-limits spam either way. Pick before Fire/Ice specials ship; doesn’t block Stone stun v1 (use refresh-on-reapply as the temporary default if a second Stone hits the same target).
- [x] **Stun vs basic attack cooldown** — **resolved 2026-07-25:** pause enemy basic attack cooldown while stunned (remaining wait freezes; does not full-reset). If already ready before stun, still ready after. Implemented in `EnemyCombat`.
- [ ] Area-gate interaction presentation (how Stone/Fire/Ice etc. actually work a wall/vine/water — e.g. custom anim vs other) — **not** the combat special; exact feel TBD when gates are built.
- [x] **Minion-type unlock** — **revised 2026-10-30** (Section 4.2): **recover the ring** to summon (core = full power). Stone at start (returned ring). Area 1 end = **Fire**. **Lean:** Area 2 end = **Nature**, Area 3 = Nature land → **Lightning**, Area 4 end = **Ice** (mountains). Area 5 = last core, then Stone **capital**. Nature lifesteal = **special only**. Story seats: `GAME_LORE.md`.
- [x] **Per-type upgrade economy** — **lean 2026-07-26 / drop locked 2026-10-08** (Section 4.3 / 6): combat special from type unlock. **Type Essence drops from that land’s mid-boss.** Ranks **1–4** = white Essence (rising cost). Rank **5** = harder Relic / metroidvania gate (**lean B**; optional extra boss = C only if time later).
- [x] **Base shrine presentation** — **locked 2026-07-26** (Section 6): side-hall **broken stone pedestals** → glow type ready-colour + floating Type Essence when restored. Shrine/totem sprites are custom env art (draw when replacing hub tiles). Cores / soak story: `GAME_LORE.md`.
- [x] **Environment tiles — custom over time** — **locked 2026-10-06** (Section 12 / `MAP_DESIGN.md` §8): Max draws tiles and props in Aseprite as the map needs them (same 16px grid + master palette). **Do not** buy further env packs for this project or paint new cells from ElvGames / Kenney once a custom replacement exists. **Hub now:** keep the current painted layout; replace already-placed pack tiles with custom versions; add new custom tiles when something is missing (taller door, shrine totem, oversized boulder, etc.). Pack PNGs stay in the project only as a temporary stand-in so the map isn’t lost mid-swap. Phase 3 / Area 1 can still show leftover pack cells until those rooms are redrawn. Do not freeze gameplay until a complete tileset exists.
- [x] **Ambient Essence motes per area** — **locked 2026-10-22**: one white sprite sheet (`motes`, 8×8 slices), tinted per land via **three prefab variants per area** — a “getting warmer” trail toward the mid-boss / core:
  - **`_Far`** — sparse; **faded** land colour (Stone = faded brown-white); small motes only.
  - **`_Near`** — busier; colour between faded and peak; adds a few **bigger motes** (still inside 8×8 slices, ≤ ~6px).
  - **`_Core`** (mid-boss scene / arena) — busiest; that land’s **peak** colour (`COLOUR_PALETTE.md`); small + big motes.
  - Boss-arena art goes with it: peak colour **leaking onto objects / the mid-boss** (core essence spreading). Max’s call: loud motes won’t fight combat readability — hit sparks get custom red/yellow-shade sprites that read on any backdrop.
  - Ambient only — white Essence **pickups** stay white and must read clearly different from motes (Section 6).
- [ ] Minion **summon** cost/mechanism at base (Essence per fiblet? capped by max capacity only?) — replacements after deaths; first unlock is **holding that type's ring** (Section 4.2). Summoning without the **core** is possible but at reduced potential (ring = summon, core = power). Lore frame: `GAME_LORE.md` §4.
- [ ] Exact area-gate thresholds (5 stone / 10 fire / 15 ice were rough examples).
- [ ] **Chained labour vs combat** — scenery/NPCs in the ring-bearer arena (you don’t kill “your” Fire fiblets) vs forced to fight you until the bearer dies? Affects Area 1 main-boss scripting. Unlock still only on that bearer kill. Story: `GAME_LORE.md` §5.
- [ ] **Final Stone bearer's kit after losing the ring** — story lean (`GAME_LORE.md` §8): no supernatural power, dangerous via wealth + gear + allies + swordsmanship. Extra party size / NG+ / ending cinematic still TBD.
- [ ] **White Essence drop amounts** — lore says they track soak (Rat tiny, elite more, mid-boss outlier). Exact numbers TBD in playtests; don’t invent a second loot table. (Per-enemy value lives on `EssenceReward` — Section 6.1.)
- [ ] **Essence capacity numbers + overflow** (Section 6.1): carry-cap / storage-cap values per upgrade level, upgrade costs, and **what happens to Essence gained while the carry cap is full** (currently: simply not gained). Alternatives to weigh in playtest: spill into a ground pickup, or convert straight to Stored. `EssenceState` numbers are placeholders.
- [ ] **Capacity-upgrade item (decided 2026-12-12: carry + storage cap cost a rare find item, NOT Essence):** what that item/currency is, how many exist, where each is found, and where it's spent (orb? separate spot?). Don't invent one in code. Whatever sells the upgrade must call `EssenceState.SetCarryLevel` / `SetStorageLevel` (raising a level auto-drains Held into the orb via `EssenceAutoDeposit`).
- [ ] **Essence-orb spend UI** (Slice E): how Max opens/buys the Essence-priced upgrades at the orb (interact → menu; Stored Essence is shown inside it). Not designed yet. Shop map: Section 6.2.
- [ ] **Minion capacity pricing** (Section 6.2): Essence-only with steep prices, vs a rare find item only, vs Essence **and** the rare item at the orb. Undecided.
- [ ] **Core level counting** (Section 6.2): does the retrieved core count as level 1 (4 purchases to level 5) or is it 5 purchases on top? The final step needs a Relic either way (locked).
- [ ] **Goblin's Workshop contents + costs** (Section 6.2): exact upgrade list, which Relic/rare currency each costs, how many of each exist in the world. Undesigned.
- [ ] **"Castle feels alive" hub Fiblets** (Section 6.2): lean only. Needs cross-scene minion state first.
- [ ] **Surviving minions on defeat→hub:** physical respawn in the hub + HP restore is deferred (needs cross-scene minion state, which also powers re-summon). Section 6.1.
- [ ] Names/theme/setting specifics — castle, the Summoner, five original “heroes” + modern families, Relic copy, resident names. Working names in `GAME_LORE.md` / `NAMING_CANON.md`. **Fiblets** / **the five rings + cores** / **Essence** / **Sanctuary**. Code stays `Minion`. Low priority until content pass.
- [ ] **Core presentation** — Type Essence relic = the land’s core. How it looks in the mid-boss arena vs floating on the hub shrine (Section 6 already has shrine glow + float). Draw when hub/Area 1 needs it.
- [ ] Optional future "Hardcore" difficulty mode (permanent Essence loss + harsher combat — same systems, tougher parameters) — big IF, way in the future, not for initial release. *(Old “harsher night” wording retired with forced night.)*
- [ ] Player character's exact creature/theme — see Section 3.2. **Lean (2026-07-21):** small armoured figure whose Stage 1/2/3 forms add visible armour (helmet → pants+shield → torso completes the set). **Hues locked 2026-12-11** (`COLOUR_PALETTE.md`): cool-grey body + white essence accents; helmet/armour cool grey; hero white. Purple removed. Doesn't block architecture.
- [x] Exact heart count/HP for player and minions — see Section 5.1 (**locked 2026-07-26:** half-heart = 1 HP; player start 2 hearts / `maxHealth 4`; shared damage numbers; small upgrade/enemy nudges). Minion display: no persistent bars by default; hold-to-reveal covers inspection. Remaining tune: exact later-enemy damages + heal sources in playtests.
- [ ] Minion collider size/shape for swarm crowding: once there's an enemy for minions to actually cluster around, tune collider size (likely shrink to a small `CircleCollider2D` covering just the feet, smaller than the sprite) so several minions can nestle tightly around one small target without looking like they're perfectly overlapping. **Do not disable `Minions`-vs-`Minions` physics collision** — with no flocking/formation logic built, it's currently the only thing stopping minions converging on the same target point from stacking pixel-perfectly on top of each other. NavMeshPlus (when added later) solves pathfinding around obstacles, not this — it's a separate concern.
- [ ] Minion-vs-enemy-type damage effectiveness (a rock-paper-scissors-style weakness system, e.g. Fire minions deal bonus damage to a "flammable" enemy tag): considered and **rejected for now on scope grounds** — flagged here as a possible future feature to revisit post-launch/polish, not a commitment. Plain per-minion-type and per-enemy-type damage numbers (Section 4.3, Section 10) are enough for now.
- [ ] Camera-drift-while-moving aim difficulty: `CameraFollow` snaps to the Player's position every frame, so aiming a minion attack-command while simultaneously moving (WASD) makes the world drift under a stationary cursor, on top of the target itself shrinking on-screen at more zoomed-out Reference Resolutions. Standing still to aim has zero drift (camera only moves when the Player does). **Partially defused by adding Sweep mode (Section 3.1)** — the default command no longer needs a precise click on an enemy at all, since minions auto-engage anything within their own aggro range once they arrive. Still fully relevant to **Target Lock mode** specifically (forcing all minions onto one exact enemy still needs a precise click), which is exactly when you'd want it — picking one priority target out of a crowd while everything's moving. Reassess once Phase 2's enemy movement exists to test Target Lock against for real. Cheap levers if it's too hard, none needed yet: lower Reference Resolution (less zoom-out), add lerp/smoothing to `CameraFollow` instead of an instant snap, or nothing at all if it plays fine.
- [ ] **Pixel Perfect + moving-camera sprite shimmer** (noticed Phase 1.5 on Stone): small characters look shaky while walking *only when the camera is scrolling*; fine when the camera is still. Known Unity Pixel Perfect tradeoff — camera snaps to the pixel grid while physics bodies sit on sub-pixel positions. **Not blocking** — good enough for v1 art. Fix later (feel/polish pass, not Phase 2). Candidate approaches — **pick after a short bake-off, no winner locked yet:** (1) Rigidbody2D **Interpolate** on characters; (2) gameplay root stays floaty, **child sprite** snapped to `1/PPU` for draw only; (3) `CameraFollow` / PPC timing & snap tuning; (4) heavier low-res render-target + sub-pixel pan (Godot-style smooth pixel cam — more setup). Industry default for Unity+PPC+physics is often (1)+(2); Stardew-like soft float is a different rendering model. Revisit when shimmer bothers ship quality.
- [ ] **Special-attack telegraph language** (elites / mini-boss / boss / some ranged — not Rat basics): **Red `!` = dodge/evade answer**; **Yellow `!` = parry-only** (dodging still gets hit). Red types: (a) lock-on guaranteed hit unless dodge i-frames cover impact; (b) ground AOE (leave the paint **or** dodge the pop). Yellow may later include parryable AOE (leave **or** parry). Floor paint: **yellow for yellow AOE** (match the `!`). **`!` cue locked 2026-07-26:** above the **enemy** (or AOE origin), **two-beat** (appear flash → commit flash), gap/duration **per attack**. Player-head alarm rejected as the main language. Basics stay positioning/swarm, not the dodge/parry classroom. Art/`!` sprites + first wired enemy still TBD (Phase 2 telegraphs / Phase 3 elites).
- [ ] **Ranged parry reflect** — lean: **not** in base Stage 2 parry; unlock later as an upgrade that lets successful parries return projectiles at the attacker. Log only; don’t design/build yet.
- [ ] **Parry active window** — lean **~0.08s** start (tighter than dodge’s 0.12s i-frames; try **0.06** if 0.08 feels too safe). Yellow `!` + commit flash do the fairness work. Not built (Stage 2).
- [x] **Stage 1 dodge** — locked + **playable** (2026-07-26). See §3.3. Defaults after feel tune: **3 tiles / 0.14s dash / 0.12s i-frames / 1.5s CD**.

### Command Circle (Reach)

Core design to keep the **player** (not just minions) in every fight, so dodge / parry / stun actually matter. Best understood as one spatial rule: **minions can only act within a radius anchored on the player.** *Lore (`GAME_LORE.md` §5): the circle is the **Summoner's command authority** — a ghost regaining power, so Reach = how far the player's command can still be heard (free under the player; forcibly commanded by the stolen rings).* Everything below follows from that.

**Locked rules:**

1. **Reach circle (leash).** A circle centred on the player (a `MinionCommandCircle` orchestrator; feel split stays one-script-one-job). In-world this is the Summoner's *command reach*, not a cage — minions are **free under the player**, **forcibly commanded by the heroes' stolen rings** (`GAME_LORE.md` §5). Minions cannot effectively act past the rim. Radius grows via a **Reach** upgrade (below).
2. **Radial clamping of command destinations.** A click beyond the circle converts to the **point on the rim along the line player→click** (`player + normalize(click - player) * radius`). Minions travel as far as possible *in the clicked direction*. No "walks to an arbitrary rim spot"; no silent failed command — the minion visibly heads to the edge point.
3. **Cursor states (custom cursor).** Outside the circle the cursor is **always faded/dimmed** (regardless of what's under it). Inside the circle it switches between **normal** (empty ground) and **hover-targetable** (over a commandable thing — enemy / gate / destructible). The faded-outside state teaches reach without a tutorial; the hover state confirms a thing is actually reachable. Snap the visual at the rim, don't ease — no input-lag feel. The existing Target-Lock outline (`TargetLockOutlineFeel`) stays a *separate* "committed target" signal.
4. **Out-of-reach target → instant drop.** A minion chasing/pressing an enemy that's outside the circle (can't close the gap) **drops that target immediately** and falls back to idle/follow — no long timer. Feeds a minion-local "out of range" glow/flash (feel pass). Add a short **~1s don't-re-aggro-the-same-unreachable-target** debounce so it doesn't re-lock and re-press the wall every frame.
5. **Left-behind minion → grace timer + sprint-back.** When the *player* moves the circle away, a minion now outside it gets a **couple seconds** of grace (player may come back), then sprints back to the rim/player with a **speed boost + sprint animation** (animation optional early — ship the boost, add the sprite later). Straight-line return may look bad around walls/cliffs — revisit together with the already-planned **pathfinding (NavMeshPlus)** ticket.
6. **Specials gated on in-circle, never interrupted once running.** Activation requires the attack target inside the circle; a *running* special finishes even if the player moves the circle away (`SetMovementSuppressed` path), then the leash resumes.
7. **Return behaviour replaces the idle timer.** Drop `MinionController.idleReturnTimeout`. A commanded minion holds position **as long as that spot stays inside the circle**; when the circle moves past it, rule 5 kicks in. Leash = the return mechanism (spatially obvious, not time-based).
8. **Auto-aggro (Sweep) obeyed by the circle.** Sweep minions still pick the nearest enemy in `aggroRange`, but can't act past the rim (rule 4 governs unreachable targets).
9. **Elevation stays separate.** The circle governs *horizontal* reach only; reachability still obeys the existing `ElevationRules` / high-low layers. Don't collapse elevation into a pure 2D distance check.
10. **Legibility.** Idle = subtle/thin ring (always visible); combat = brighter/more visible; command-denied = echo/flash at the clamped destination + minion-local out-of-range glow. Brainstorm exact VFX later. *(Reach-upgrade shockwave dropped 2026-11-03 — not needed.)*

**Lean (not locked):**

- **Reach upgrade progression** — roughly **5 steps** (start at 1; some later steps gate reach-spots; final step still small enough the player stays in fighting distance). **Exact radii/tile counts = tune in playtest, do not invent numbers now.**
- **Minion-only reach gating (metroidvania).** An interactable (gate / lever / destructible) the **player can't physically reach** (wall/gap/ledge via the existing elevation/depth system) but which **sits within the circle's reach** → soft-locked until the player's Reach is big enough. Emergent (no "needs upgrade 3" scripting — distance does the work). Park a few of these so Reach is a *key* for exploration; don't make every upgrade a single key.
- **Unleash (release the leash).** Charged by **kills while un-hit**; **any player damage resets the meter** (hard, earned). Positioned as a **bonus, not a requirement** — a full reset is fair tension, not a punishment, because the player is never required to fill it. **Parry bonus (once Stage 2 / Master Shield parry ships):** a successful parry grants extra meter — coherent, since a parry *is* a perfect read. (Only **Yellow `!`** attacks are parryable at all — Red `!` is dodge-only per §11 — so this needs no extra "which ! counts" branch.) On full: circle removes/expands wildly, all fiblets get a **speed + attack speed boost** (~10s), player radiates/glows, circle visually expands or shatters. *Risk flagged:* a full-reset-on-damage meter may never fire during AoE-heavy boss fights — if so, *lean* toward partial-decay ("−50% on damage") rather than full reset. **Deferred** until the circle ships and there's real combat pacing to hook the meter into. Trigger/numbers TBD in playtest.

**Still open (do not invent in implementation):**

- Whether Reach is real lore (summoner's will extends this far) or a plain UI ring — affects upgrade copy only.
- Whether unleash also unbounds *enemy* behavior / player command range — out of scope for v1.
- **Hover-ready feel:** **lean Tier 1** (soft white/brightness glow on the body sprite when hovered and in-reach — reuses the `DamageFlash`-style body tint). **Fallback Tier 2** (neutral corner-brackets/feet-ring, distinct shape+colour from the Target-Lock full-body outline) if Tier 1 reads too weak in playtest. Final pick after a quick feel test.

### Right-click tap vs. hold (replaces "huddle")

**Tap** right-click = **recall** (drop fight, run to the player, follow). **Hold** right-click (~0.2s threshold) = **peel to cursor** — drop the fight, run to the *cursor position* (clamped to Reach), and **hold that tile without auto-engaging**. This is the panic **AoE-escape** verb. Uses the existing `SendToPosition(allowAutoAggro:false)` semantics (already means "go here, don't chase"). On arrival they must **not** auto-engage. Obeys Reach (cursor outside → rim). React to the telegraph (`!`), not the impact. Two tunables to nail in playtest: the hold threshold (~0.2s), and whether recall movement starts immediately and *corrects* to cursor-peel once hold confirms (avoid adding latency to a defensive move).

### New direction (2026-10-30 — lean, not fully locked)

The following were brainstormed on mobile and are the current direction, captured here as **leans** so they're not lost. Details may still shift. (Full story: `GAME_LORE.md`.)

- **Five rings + five cores** (replaces the Summoner's Staff): ring = summons/commands a type (basic attacks only); core = its **power** — recovering it unlocks the type's **Ult** (charged special) + **upgrade tree**; essence = fuel; sanctuary = houses the core. Route: get ring → summon type → find core → beat corrupted mid-boss → recover core → unlock Ult/upgrades → restore sanctuary → next ring bearer.
- **Persistent Fiblets:** named individuals with per-Fiblet stats tracked from the start (damage, kills, bosses, rescues, death). **Hats** = one-of-each, crafted from enemy material + Essence, cosmetic only, auto-return to storage on death. **Ranks** Newborn → Veteran → Legendary: rare, accomplishment-gated (Veteran = survive mid-boss; Legendary = + ring-bearer fight), **no stat boosts**, body change = **Essence tail** (short→long, elemental tip), epithets, quiet (Veteran) vs. ceremony (Legendary) promotion, Legendary memorial + hall-of-records page.
- **Player tools + one upgrade each:** dodge → **Echo Dodge** (perfect-dodge: brief time-slow + cooldown reset + chain); shield/parry → **Mirror Parry** (reflect projectiles); knife → **Spirit Sever** (base knife cuts *physical* nets/ropes/traps; upgraded cuts *magical* links). **Fairness lock: mandatory tool upgrades are never random drops.**
- **Castle restoration (major secondary pillar):** locked/ruined rooms, unlocked by **recruit resident + goblin rebuilds** (Essence + progress from combat kills, one at a time). Type upgrades = core sanctuaries (no NPC); global upgrades = the goblin's **Restoration Workshop**. Residents: goblin (workshop), tailor (costume), chronicler (Hall of Records = bestiary + memorial), explorer (cartography), ring-scholar/witch (Relic Archive = Key / Command / Historical relics), musician (band). Short dialogue only.
- **Reward structure (hybrid):** ring = summon type + restore soul + upgrade look (ghost→solid→armour→full); core = sanctuary + upgrade tree; major relic = tool; hidden relic = tool upgrade; resident = room/service; enemy material = hat.
- **Combat depth = enemy variety, not more buttons.** Enemies map to existing verbs (sweep/lock/recall/special/dodge/parry): pack leaders, swarm nests, kidnappers/net-throwers, cleavers (recall windup), bombers, special-reflectors, commanders, burrowers, healers, snipers, fiblet-catchers, armoured brutes. **Mixed groups** create the real decisions. *(Guard Zone + Bastion Seal = dropped.)*
- **Music band:** discover instruments → band of Fiblets plays layered castle music (cosmetic).
- **Excursion mood (cosmetic, Phase 7):** roll day/night/rain on castle exit, locked for the trip, no gameplay impact, castle lighting fixed. Thunder deferred.

**Still-open (log, don't invent):** construction progress weighting (flat vs tiered) — playtest; trap-catcher vs grabber-kidnapper (one enemy or two); resident roster/order + which Command Relics ship; Reach lore re-grounding (done above, confirm).

## 12. Technical Notes (Unity)

- **AI collaboration rules** live in `.cursor/rules/` (editor ownership, coding style, script architecture, companion-doc workflow, animation/audio, shipping discipline). Companion docs they reference: `Docs/NAMING_CANON.md`, `Docs/COMPONENT_CHECKLIST.md`, `Docs/SESSION_NOTES.md`, `Docs/MAP_DESIGN.md` (tilemap / elevation / Y-sort painting), `Docs/GAME_LORE.md` (story bible).
- **Project constraints:** single-player only, no networking/multiplayer planned (deliberate boundary given prior project history), PC target.
- Template: Universal 2D (URP), 16x16 pixel art, pixel-perfect camera recommended (Unity's `Pixel Perfect Camera` component via URP 2D).
- **Movement model:** environment/level geometry uses the strict 16x16 grid (Tilemap + collision); player, minions, and enemies all move freely/continuously in world space, not grid-locked (Section 3.1).
- **Sprite convention:** characters/enemies may be taller/larger than the 16x16 tile for visual detail (e.g. Stardew-style ~16-wide × taller sprites), but every character sprite's pivot must be anchored at its feet, centered horizontally (Sprite Editor → Pivot = `Bottom`), so it visually sits on the correct tile regardless of sprite height. Custom art lives under `Assets/Art/Sprites/` (e.g. `Minions/Stone.png` spritesheet + matching `.aseprite` source).
- **Y-sorting (who draws in front):** lower on screen = in front. Project setting: URP 2D Renderer (`Assets/Settings/Renderer2D.asset`) → Transparency Sort Mode = `Custom Axis`, Axis = `(0, 1, 0)`. Characters and Y-sorted props use Sort Point = `Pivot` and a feet/`Bottom` pivot (elev 0 → Sorting Layer `Characters`; elev ≥ 1 → `Characters_High`). Full layer stack, which tilemap to paint, cliffs vs props: `Docs/MAP_DESIGN.md`. Same-Y flicker: ignore until a swarm shows it.
- **REMINDER — do this on the first real (non-placeholder) art import, not before:** set that texture's Import Settings to **Pixels Per Unit = 16** (so one 16x16 tile image = 1 Unity world unit — matches the collider/movement numbers already chosen elsewhere in this doc), Filter Mode = `Point (no filter)`, Compression = `None`. Right-click the import settings → "Create Preset" once, so future imports inherit it automatically. Not needed yet — current placeholder (`BasicEnemy`'s built-in Square sprite) has no import settings to touch. At the same time, decide the `Pixel Perfect Camera` component's "Assets Pixels Per Unit" (must also be `16`) and its Reference Resolution (controls camera zoom/how-much-map-is-visible — see chat discussion, Stardew-like wide view wants a larger reference resolution). Reference Resolution's width and height should each divide evenly by the PPU (16) — a non-multiple (e.g. `180`) causes visible half-tile misalignment at the view's edges.
- **Pixel Perfect Camera — Crop Frame set to `None`** (not `Windowbox`/`Pillarbox`/`Letterbox`): no black bars. Fill the monitor. Exact tile count **will** differ by resolution (1080p vs 1440p) — same Stardew-style tradeoff. **Locked 2026-10-15:** do **not** switch to Windowbox to force identical zoom.
- **Pixel Perfect Camera — Grid Snapping = `None`** (locked 2026-10-15). Not Upscale Render Texture (whole-screen snap / shake) and not Pixel Snapping unless a later polish pass proves we need it. Keep tiles on the pixel grid (`Ground` transform at `0,0,0`).
- **Zoom notches (locked 2026-10-15):** no smooth Stardew 5% slider (that fights Pixel Perfect). Three **Reference Resolution** presets (both axes ÷16). Runtime later = change `PixelPerfectCamera` ref X/Y; settings UI with volume sliders. **Default = Out-ish command view `416 × 256`.**

| Notch | Reference | ~tiles on 1440p | ~tiles on 1080p |
|---|---|---|---|
| **In** | `320 × 192` | ~23 × 13 | ~24 × 14 |
| **Default** | `416 × 256` | ~32 × 18 | ~30 × 17 |
| **Out** | `640 × 352` | ~40 × 23 | ~40 × 23 |

Judge zoom in a **Build and Run** at native res, not the Game tab. `512 × 288` is **not** a fourth notch — on 1440p it matches Default.
- **`CameraFollow` (`Assets/Scripts/Core/`):** presentation-only script on `Main Camera`, follows the Player and clamps to a per-room bounds rectangle (`boundsMin`/`boundsMax`, set per room in the Inspector) so the `Crop Frame = None` choice above never reveals space outside a room's painted edges on a wide screen. See `Docs/NAMING_CANON.md` / `Docs/COMPONENT_CHECKLIST.md`.
- **Input System note:** the Tab minion-select control (Section 3.1) needs both a quick-tap (cycle single type) and a hold (open radial wheel) interaction bound to the same key — implement via Unity Input System's "Tap" and "Hold" interactions on one action, not two separate actions.
- Minion pathfinding: no built-in 2D navmesh in Unity — plan to use **NavMeshPlus** (free, open-source 2D navmesh) once minion count/complexity requires real pathfinding. Vertical slice can start with simple direct-move/steering before this is needed. **When NavMeshPlus lands:** revisit a faint **path-trace line** for move orders (BG3-style). Skipped for now (2026-11-03) — with straight-line movement the path is already obvious and a fan of lines from many minions is just clutter; it only becomes useful once minions detour around obstacles (maybe one line for a single selected minion).
- **Collider convention:** every character (player, minions, enemies, bosses) uses a small `CircleCollider2D` anchored at its feet (same point as the sprite pivot, above) as its *physical* movement/blocking collider — never a box matching the full sprite. Circles slide past each other smoothly (no corner-catching) and a feet-sized collider matches "where the character's footprint actually is," independent of sprite height. **Pivot ↔ collider offset:** built-in placeholder squares have a *center* pivot, so early prototypes used a negative `CircleCollider2D` Offset Y (e.g. `-0.4`) to fake feet. Once a custom sprite with Pivot = `Bottom` is assigned, the Transform *is* at the feet — reset Offset to `(0, 0)` and only tune **Radius**. Leaving the old negative offset will float the collider below the art. Do this for Player / Stone / Rat as each gets custom art.
- **Actor collision feel (locked for Phase 2):** Zelda-like — walking into another actor is **solid blocking** (slide along edges via feet circles; no “bowling” / physics shove that sends them skating). Displacement only from **combat knockback** (and similar authored hit outcomes), not from ordinary movement contact. **Default attacks deal damage with no knockback**; knockback is reserved for specific moves (e.g. Stone’s special). Swarm balance tip (tune in Phase 2+): keep knockback small / selective so a pile of minions doesn’t stunlock forever. Implementation approach TBD in Phase 2 (e.g. zero walk-push impulses while still blocking; apply short scripted knockback on the hits that should have it) — feel is locked, wiring is not.
- **Combat presentation:** see Section 5.2 (Idle/Walk only + flash/FX overlays; scale punch / squash-stretch via `localScale` tweens in code when used).
- **Click-targeting convention:** deliberately *not* forgiving — aiming is meant to be a real skill the player practices, not something a generous hit-radius smooths over (this ruled out a toggleable "hit everything in a radius" idea — it would make aiming, and especially boss-targeting, trivial at max radius). Targetable actors get a **second, separate collider**, set as a Trigger, used *only* for click/attack-target detection — decoupled from the small feet-circle used for movement. Sized to the character's tile-grid footprint (e.g. 16x16px for a single-tile enemy, 16 wide × 32 tall for a taller sprite spanning two tiles vertically) rather than freehand per-sprite guessing — consistent with the project's grid convention (Section 12). Not pixel-perfect against sprite transparency within that footprint (that's a possible later refinement once real art exists, via a polygon collider matching the sprite's silhouette), but requires clicking within the character's actual tile footprint, not just "somewhere nearby."
- Data-driven content (Section 10) is implemented via Unity `ScriptableObject` assets — e.g. `MinionTypeData`, `MinionLevelData`, `BossEncounterData`, `UpgradeNodeData`, `RelicItemData`. Generic MonoBehaviour components read these at runtime rather than hardcoding per-content values.
- Suggested core systems/scripts to plan for early (not all needed for the vertical slice):
  - `PlayerController` (movement + form-based ability state machine)
  - `MinionController` (state machine: Idle/Following/MovingToCommand/Attacking/Returning — "Returning" now covers both right-click recall (runs back, no instant snap) and auto-recall-to-base on the defeat event)
  - `MinionCommandManager` (handles click targeting — defaults to all active minions; Tab narrows to a single selected type; issuing move/attack/recall orders)
  - `Health`/`Damageable` shared component for player, minions, enemies
  - ~~`GameClock` (day/night timer, safe-zone flags)~~ — **removed from plan** with forced night (2026-07-28). Optional later ambience does not need this system.
  - `BaseResources` (Essence balance, Relic inventory, upgrade tree data)
  - `DefeatHandler` (fail-state: on player HP 0 — drops held Essence, force-returns player + surviving minions to castle hub; no night-overwhelm path)
  - `AttackTelegraph` (generic pre-attack warning visual, reused by all enemies/bosses — Section 10)
  - `MinionGate` (generic area-obstacle component: required minion type/count — Section 10)
  - `SaveSystem` (plain C# save-data class + Unity `JsonUtility` to read/write a save file; unlocked areas, minion counts/levels, base upgrades, defeated bosses, Essence total) — approach decided now, implementation not needed before Phase 3
- **Art pipeline (locked 2026-07-18; env updated 2026-10-06):**
  - **Characters (Player, minions, enemies, bosses):** hand-drawn by Max in Aseprite. Learning pass first; remake later when skill improves. Do not buy character sprite packs for this.
  - **Minion types (locked 2026-07-25):** shared base sprite sheet / anim set across all five types; per-type **recolour** (optional later: horn/accessory variants). Same slice sizes and Animator parameter layout.
  - **Environment (tiles, props, map building):** custom in Aseprite, drawn as needed. Packs (Kenney, ElvGames) are **temporary filler** for already-painted hub cells only — not the long-term kit. Folders + swap how-to: `Docs/MAP_DESIGN.md` §8.
  - **Author split (locked 2026-10-06):** Max makes **player-facing** art, music, and writing. Assistant is for **code, brainstorming, planning, and how-to** — not generated tiles, soundtrack, or store art. Matches Steam’s “content players consume” vs efficiency-tools split.
  - **Colour mood (locked 2026-07-21): dual-register** — muted world/character bodies; loud strip only for Essence, hit FX, telegraphs, Relic shine, element special peaks. One master palette; areas use subsets (not separate palettes). Rules + ramp checklist: `Docs/COLOUR_PALETTE.md`. Strip: `Assets/Art/Colour Palette/Master_colour_palette.aseprite` (+ `.png`).
  - Import every custom character texture with Sprite Mode `Multiple` (if a spritesheet), Pixels Per Unit `16`, Filter Mode `Point`, Compression `None`; Sprite Editor pivot = `Bottom` (feet). After swapping onto a prefab, reset that character's feet `CircleCollider2D` Offset to `(0, 0)` (see collider convention above).
  - **Character animation (Phase 1.5+):** `MinionAnimator` / `PlayerAnimator` / `EnemyAnimator` drive **`IsMoving`**, **`MoveX`**, **`MoveY`** for Idle/Walk 2D blend trees. Idle = first frame of that walk direction. No runtime `SpriteRenderer.flipX` — draw up/down/left in Aseprite (mirror left → right in Aseprite); Animator picks direction. Walk-clip tip: last keyframe needs a full hold or it only shows ~1/60s.
  - **Pixel Perfect shimmer (deferred):** see Section 11 — small sprites shimmer under a moving camera; approach undecided; fix in a later feel/polish pass.

## 13. Change Log
- `2026-07-16`: Initial draft based on design discussion.
- `2026-07-16`: Replaced Stardew-style multi-material gathering with a two-tier Essence (common) + Relics (rare, lore-tied) economy; replaced carry-capacity limit with Souls-like Essence drop-on-death/night-catch, reclaimable but contested by enemy respawn.
- `2026-07-16`: Locked day/night model as a discrete state (not a continuous simulation clock) with conventional day=safe/night=dangerous; added boss-encounter clock pause.
- `2026-07-16`: Added Section 10, Content Architecture Principles — data-driven (`ScriptableObject`-based) systems as a standing commitment for all repeated content (minion abilities, bosses, gates, upgrades, lore items, animation reuse, area templates).
- `2026-07-16`: Locked movement model (free-moving entities over a grid-based environment), unified the defeat/forced-return event (no separate night-death rule, no traditional game-over), decoupled player-character creature/theme from the 3-stage form structure, set left-click default to all active minions with tap/hold Tab for type-select vs. radial wheel, made recall (right-click) a physical run-back rather than an instant snap, confirmed field minions survive forced-return safely, and added sprite-pivot/save-system/platform notes.
- `2026-07-16`: Brought over project rules from prior project (adapted for Unity) as `.cursor/rules/` — editor ownership, coding style, script architecture, companion-doc workflow, animation/audio, shipping discipline. Added `Docs/NAMING_CANON.md`, `Docs/COMPONENT_CHECKLIST.md`, `Docs/SESSION_NOTES.md`. Added Built vs. not-built checkboxes to the Section 9 phase list.
- `2026-07-16`: Confirmed NavMeshPlus is MIT-licensed (free for commercial use). Updated coding-style rule: cost is no longer a hard blocker for third-party packages (weighed against time/capability gained, always surfaced for a joint decision), and added a standing habit of searching for existing packages/assets before building a new system custom. Flagged Phase 3 as the point to reconsider minion pathfinding/NavMeshPlus.
- `2026-07-16`: Clarified boss framework wording — shared "brain" is sequencing/telegraph plumbing only; attack lists, shapes, timing, and signature moves remain fully unique per boss.
- `2026-07-17`: Added Section 12 reminder to set Pixels Per Unit = 16 (plus Filter Mode/Compression) on the first real art import, and to decide the Pixel Perfect Camera's matching PPU + Reference Resolution at the same time — not needed yet while only placeholder built-in sprites are in use.
- `2026-07-17`: Added Section 11 open question flagging a possible future minion-vs-enemy-type damage effectiveness (rock-paper-scissors weakness) system — considered and rejected for now on scope grounds, logged only as a future possibility.
- `2026-07-18`: Started the Phase 1 hand-built area (Kenney Tiny Dungeon tileset, CC0). Locked Pixel Perfect Camera settings: Reference Resolution must divide evenly by PPU (16) to avoid edge misalignment, and Crop Frame = `None` (reveal more/less world at screen edges instead of black bars). Added `CameraFollow` (`Assets/Scripts/Core/`) — follows the Player, clamped to a per-room bounds rectangle so wide screens can't see past a room's painted edges.
- `2026-07-18`: Added two minion command modes (Section 3.1, Overlord-inspired) — **Sweep** (new default: move-to-position, each minion auto-engages the nearest enemy within its own aggro range along the way/on arrival) and **Target Lock** (`Left Alt` toggle, existing precise behavior: force all minions onto the exact clicked enemy, or hold an exact spot with no auto-engagement). Auto-engagement never triggers during passive Following or Returning — only while actively carrying out a Sweep order — and never interrupts a minion already fighting; Target Lock always overrides instead. Intended to also cover future non-enemy interactables (chests, etc.) the same way.
- `2026-07-18`: Resolved the send-to-position timeout open question — a minion idling at an arrived-at command position for 10s (`idleReturnTimeout`) gives up and resumes following the player, rather than holding forever.
- `2026-07-18`: Phase 1 vertical slice confirmed playable (hand-built room, sorting layers, CameraFollow bounds, Sweep/Target Lock fight). Inserted Phase 1.5 (first-pass hand-drawn character art + walk animation) before Phase 2. Locked art pipeline: Max draws characters in Aseprite; env tiles from free/purchased packs.
- `2026-07-18`: Clarified pivot ↔ collider offset: custom sprites use Pivot = `Bottom` and `CircleCollider2D` Offset `(0, 0)`; the old negative Offset Y was only a workaround for center-pivoted placeholder squares.
- `2026-07-18`: Phase 1.5 started — first custom character (Stone) in Aseprite; import/spritesheet/Animator Idle+Walk wired via `MinionAnimator` + `IsMoving`. Directional walk policy: no runtime flipX; 4-dir clips later (left mirrored to right in Aseprite, direction chosen in Animator).
- `2026-07-19`: Stone 4-dir walk + Idle-as-first-walk-frame blend trees working (`MoveX`/`MoveY` + `IsMoving`). Pixel Perfect Reference Resolution default set to `320 × 192`.
- `2026-07-19`: Player 4-dir walk art + `PlayerAnimator` wired (same blend-tree pattern as Stone). Logged Pixel Perfect + moving-camera sprite shimmer as a later open question (approach undecided — Interpolate / sprite-child snap / follow tuning / smooth low-res viewport).
- `2026-07-20`: Locked Y-sorting approach — Custom Axis on Y via URP 2D Renderer + Sprite Sort Point `Pivot` on characters (and future tall props). Documented in Section 12 / `COMPONENT_CHECKLIST.md`.
- `2026-07-20`: Phase 1.5 complete — Rat first-pass art + 4-dir Idle/Walk Animator + `EnemyAnimator`. Prefab rename `BasicEnemy` → `Rat`.
- `2026-07-20`: Locked actor collision feel for Phase 2 (Section 12) — walk-into = solid block/slide only (no bowling); knockback only from authored combat hits (default basics = no knockback; e.g. Stone special knocks).
- `2026-07-20`: Locked combat presentation (Section 5.2) — no per-direction attack sheets; Idle/Walk + damage flash + shared hit/special overlay FX; fade-on-damage enemy mini bars (+ later hold-to-reveal all); scale punch / squash-stretch via code scale tweens when used. *(Flash colour locked red — corrected 2026-07-26; earlier notes said white.)*
- `2026-07-26`: Locked **damage flash = red** (Inspector + docs). Hit sparks stay white; body `DamageFlash` is red. Code default updated to match.
- `2026-07-26`: Target Lock outline — white (not a minion-type ready colour). `LockedTarget` on `MinionCommandManager` + `TargetLockOutlineFeel` on CommandCentre.
- `2026-07-20`: Locked hit-spark spawn at victim sprite-slice center (not feet), and enemy Target Lock box = sprite slice size/offset (Bottom pivot). Documented in §5.2 / `COMPONENT_CHECKLIST.md`.
- `2026-07-21`: Locked colour mood as dual-register (muted world + loud gameplay accents). Added `Docs/COLOUR_PALETTE.md` (ramp list, area-subsetting, draw checklist). Master strip to be built in Aseprite next (`Assets/Art/Palettes/`).
- `2026-07-21`: Replaced Water minion with **Ice** (slow + freeze water to walk across). Locked Stone as Area 1; later area/minion order still flexible. Area colour families match minion themes (Fire = rust/red foliage OK, not only lava). Player form lean: armour pieces unlock per stage. Colour/UI rules in `COLOUR_PALETTE.md`.
- `2026-07-22`: Phase 2 step 3 playable — shared `EnemyCombat` chase→hit (no telegraph on basics; `AttackTelegraph` reserved for specials/AoE). Attacker-side `HitSparkOnAttack`; `attackSpeed` replaces cooldown; mini bars World Space + UI fillAmount. Screen-space bars tried and rejected.
- `2026-07-24`: Rat bite spark shipped — `bite_hit_spark` prefab (8×8 single-clip) on Rat’s `HitSparkOnAttack`. Basic hit sparks stay ≤8×8; Sorting Layer `Characters` / Order `10` required for visibility.
- `2026-07-24`: Basic attack polish — picked **tiny lunge** (`AttackLunge` feel script) from §5.2 optional juice; wired on minion/enemy hit path.
- `2026-07-24`: Local hit-stop — `HitStopLock` + `HitStopOnAttack` freezes attacker+victim only (no global `timeScale`), for swarm-safe impact weight.
- `2026-07-24`: Combat facing — minions/enemies face their attack (chase) target while standing still via `TryGetCombatFaceDirection`.
- `2026-07-24`: Ground blob shadows — Sorting Layer `Shadows` under `Characters`. Round `basic_shadow` on Player/Stone; Rat uses `DirectionalShadow` swapping `rat_shadow_x` / `rat_shadow_y` with tunable vertical offset. Rotation swap rejected (looked bad under PPC).
- `2026-07-24`: Locked minion special charge/fire (Section 4.2) — per-minion basic-hit charge (default 10), type-coloured ready glow, **`F`** (all ready, or Tab type only; needs a combat target). Dropped auto-trigger. Area gates explicitly separate from special charge.
- `2026-07-24`: Locked Stone special (Section 4.2 / §5.2) — leap slam land-just-short, single target, `basic × 1.5` damage, 1-tile knockback along leap dir, separate `leapRange` default 5 (not tied to aggro). Slice A = leap+hit+knockback with ungated `F`; then charge/glow; polish later (dust, squash/stretch, apex shadow shrink). Rock overlay not required.
- `2026-07-24`: Stone special **slice A playable** — `StoneSpecial`, attacker-side `CombatKnockback` (`distance`/`duration`/`knockupHeight`), shared `SpriteHopState`/`SpriteHopFeel`, `MinionSpecial` (`F`). Knockup uses same Visual-child hop as leap. `CombatKnockback` on attacker only (not every enemy).
- `2026-07-24`: Locked **Visual child** convention for hop/knockup characters (body SpriteRenderer + Animator on `Visual`; Shadow sibling). `MinionAnimator`/`EnemyAnimator`/`HitStopLock`/`DirectionalShadow` find Animator on Visual; `DirectionalShadow` rejects body renderer refs (would paint rat as a second shadow).
- `2026-07-25`: `DamageFlash` resolves body on Visual child (skips Shadow) — flash worked again after Visual-child move.
- `2026-07-25`: Locked Stone special **+ short stun** (special-only; longer stun = future upgrade). Ice special intent = slow **move + attack speed**. Special status stacking (refresh vs stack) left open in §11. Build order: A2 stun → Slice B charge/glow (+ stun stars VFX).
- `2026-07-25`: Locked **shared minion sprite sheet** (all types same base/anim; per-type recolour; optional horns later). Slice B detail: custom Sprite ready outline (not fake duplicate sprites); glow only when full; consume charge on special start; stun stars = B2; charge bar later with hold-to-reveal-all HP.
- `2026-07-25`: Slice B **code** — `MinionSpecialCharge`, charge-gated `StoneSpecial` (consume on leap start), `MinionSpecialReadyFeel` + `Custom/MinionReadyOutline` shader/material. Editor wire on Stone still required.
- `2026-07-25`: Slice B **playable** — charge + ready outline + gated `F` verified in Play Mode. Next: B2 stun stars.
- `2026-07-25`: Slice B2 **code** — `StunStarsFeel` above-head bob via `StunState.StunnedChanged`; uses `basic_stars`. Editor: `StunStars` child on Rat Visual.
- `2026-07-25`: Slice C1 **code** — `StoneLeapFeel` leap-only subtle squash/stretch + apex shadow shrink + land squash pulse. Dust next (C2). Knockup intentionally excluded.
- `2026-07-25`: Logged stun vs basic attack cooldown as **polish later** (§11) — leave timer ticking during stun for now; reset or pause if post-stun bites feel unfair.
- `2026-07-25`: Stun **pauses** enemy basic attack cooldown (`EnemyCombat`) — fair middle vs reset / keep-ticking.
- `2026-07-25`: Hop Y-sort fix — **`SortAnchor` + Sorting Group** at feet (Visual under it; Shadow outside) so airborne bodies don’t sort behind enemies south of them.
- `2026-07-25`: Slice B2 **playable** — stun stars (spin anim); bob left at 0.
- `2026-07-25`: Slice C1 **playable** — windup crouch (default 0.15s) + leap squash/stretch + land squash; `HopShadowFeel` for leap + knockup; `SpriteHopState.PeakHeight` automatic from writers; Apex Shadow Scale remains tunable.
- `2026-07-25`: Slice C2 **code** — `StoneSlamDustFeel` spawns `stone_special_slam` at Stone feet on special land.
- `2026-07-25`: Slice C2 **playable** — landing slam shockwave verified. Stone special A→C2 complete.
- `2026-07-25`: Phase 2 **next** = minion death/loss (field despawn on death; prove expendable pillar). Base recruitment stays Phase 3.
- `2026-07-25`: Minion field death **code** — `Minion` mirrors `Enemy` (`Health.Died` → Destroy); `MinionController` / `StoneSpecial` stop while dead. No corpse linger / run-count UI this slice.
- `2026-07-25`: Shared **death feel** — `DeathFeel` (killing-blow `DamageFlash` → squash → fade); `Enemy`/`Minion` disable colliders immediately, despawn after `SequenceDuration`. SFX pass later.
- `2026-07-25`: Death feel **playable** — `HoldFlash` through squash, fade from flash tint; shadow fades with body. Verified on Rat + Stone. Next: player HP/death or dodge.
- `2026-07-26`: Death puff **playable** — shared `death_puff` spawned from `DeathFeel` on kill. Visual death package done for Rat/Stone; SFX with later audio pass.
- `2026-07-26`: First mini-boss moved out of Phase 2 leftovers → Phase 3 Area 1 (built with real area layout). Phase 2 remaining: dodge / telegraphs (+ full defeat→base later).
- `2026-07-26`: Locked Stage 1 dodge in Section 3.3; **implemented** `PlayerDodge` / `PlayerDodgeFeel` / `Dodge` input + `Health.GrantInvulnerability`. Playable after Editor wire-up. Retuned to 3 / 0.14 / 0.12 / **1.5s CD**. Parry window lean ~0.08s (Section 11).
- `2026-07-26`: Locked minion unlock — Area 1 Stone-only from start; Areas 2–5 unlock at mid-boss on kill (guide + join). Per-type tree: Type Essence from main boss (boss stole that power) → broken pedestals in hub side hall glow + float Essence; ranks 1–4 white Essence; rank 5 metroidvania Relic (lean B). Next work: SFX → damage numbers → hold-to-reveal + `4/10` → Hub / Area 1.
- `2026-07-26`: Mid-boss unlock requires defeating the mid-boss (no unlock if you die first).
- `2026-07-27`: Combat **SFX pass** playable (death/hit/dodge/ready/slam/player hurt; ChipTone + Audacity). Loudness good enough for prototype — **Audio Mixer master + volume sliders** deferred. You Died / UI SFX deferred.
- `2026-07-27`: **Damage number** scripts + m5x7 TMP; 3D TextMeshPro (not Canvas). **Whole-number combat** locked — `Health` half-up-rounds damage/heal (`1.5` → `2`). Next: hold-to-reveal + `4/10` → Hub / Area 1.
- `2026-07-28`: **Hold-to-reveal HP bars** playable — `RevealHealthBars` (Left Shift) + `HealthBarReveal` + `FadeHealthBar` force-show. Charge `4/10` text deferred. Next: Main Hub / Area 1.
- `2026-07-28`: Locked **castle-centred radial world** (Section 11) — hub centre, Area 1 first clear exit, discovered approaches, consistent global north, shortcuts home (Stone wall / Lightning teleporter leans). **Dropped forced day/night pressure** (Section 7 rewritten) — hub pull = recruitment / upgrades / defeat→hub; cosmetic day/night optional only. Phase 4 no longer bundles a night cycle.
- `2026-07-28`: Locked **multi-height elevation** for map work (Section 11) — sorting + **per-elevation collision in v1** (low wall short of lip / high wall at lip). Custom small system next session before serious hub painting.
- `2026-07-29`: Elevation **v2 intent locked** (Section 11) — per-actor elevation (minions can be below while player is on the lip); combat/aggro same-elevation only.
- `2026-08-02`: Elevation **v1 tech locked + scripts** (Section 11) — Sorting Layers (`Characters` / `Characters_High`); physics `CliffLow`/`CliffHigh` + actor layer by elev (`Player`/`PlayerHigh`); stairs via `ElevationZone`; no teleporter/mushroom/scene-exit tables yet. Editor: add layers + dual colliders + stair zones on hub cliff.
- `2026-10-06`: Locked **custom environment tiles over time** (Section 11 / 12) — Max draws tiles in Aseprite as needed; replace already-placed hub pack tiles; keep packs only so the current map layout isn’t lost. No further env pack purchases for this project. **Author split:** Max = art / music / writing; assistant = code / planning / how-to.
- `2026-10-08` / **built 2026-10-11**: Stone special killing-blow knockback + leap target tracking / `slamHitRange` whiff (`KnockbackVictimLock`, `StoneSpecial`, `Enemy`).
- `2026-10-09`: Phone lore sessions captured in `Docs/GAME_LORE.md` (not a GDD dump). Mechanical knock-ons: **absorb** unlock (main slaver, not mid-boss); Type Essence **core** from mid-boss; Area 1 Stone land → Fire forge + Master Shield (parry still Phase 5); Nature lifesteal = **special only**; Area 3 Lightning / Ice mountains **lean**; Staff = final-boss reward. GDD §8 is a pointer. GitHub backup branch `cursor/lore-working-premise-2f81` left unmerged.
- `2026-10-13`: Player colour family locked — muted wraith purple `#594680` (replaced sage cloth); hero `#884dff` for summon / absorb / Staff. Not a sixth land. See `COLOUR_PALETTE.md`. *(Superseded `2026-12-11`: purple removed entirely — player is cool grey + white essence accents, §3.2.)*
- `2026-10-15`: Camera zoom — Crop **None** + **three notches** (`320×192` / default `416×256` / `640×352`). Grid Snapping **None**. No Windowbox; no smooth slider. Settings UI later.
- `2026-10-22`: Ambient motes (`AmbientMotes` prefab, `AmbientFX` sorting layer) — three tiers per land (`_Far` faded/sparse → `_Near` → `_Core` peak colour/busiest + bigger motes); boss arenas also leak peak colour onto objects (Section 11). **Built same day for Stone** (`Prefabs/Environment/Motes/`).
- `2026-12-12`: **Essence economy locked** (new Section 6.1) — held vs stored, kill = instant credit (Elden Ring style), death = one-at-a-time reclaimable bloodstain (E to reclaim), **carry cap + storage cap, raised only by a rare find item (not Essence — decided later the same day); Held auto-banks into Stored on hub entry** (reverses Section 6's old 'no carry-capacity system' line to stop early hoarding), runtime-only persistence for now. **Slice A + B code written:** `EssenceState` (static holder, placeholder caps) + `EssenceReward` (per-enemy value). Build tracker in `SESSION_NOTES.md`.
- `2026-12-12`: **Shop map drafted** (new Section 6.2): three places to spend — **Essence Orb** (Essence: player HP, minion damage / HP / attack speed, **Reach**, maybe minion capacity), **Goblin's Workshop** (Relics / rare currency: carry + storage cap, dodge, parry, knife, tech), **Type Shrines** (Essence, final step also needs a Relic). Stored Essence shows inside the orb's shop UI only. Minion-capacity pricing + core level counting left open (Section 11). "Castle feels alive" hub-Fiblets idea logged as a lean.
