# Game Lore

Working story bible (phone-session premise, 2026-10-08–09). **How the game plays** stays in `GameDesignDocument.md`. **Player-facing names** also sit in `NAMING_CANON.md`. Code / layers / prefabs stay `Minion` even when copy says Fiblets.

**Status words used here:**
- **Locked** — do not silently reverse.
- **Lean** — current direction; can still change if something fights play.
- **Open** — do not invent in implementation.

---

## 1. How the player learns it (locked 2026-10-09)

The person holding the controller starts knowing **nothing**. The character (fiblet leader) **remembers**.

Lore drips through relic / item descriptions, environment, and pickups — never a lecture. No dialogue trees, no voice acting, minimal-to-no cutscenes. The opening does **not** recap the raid.

---

## 2. Working player-facing names (2026-10-08)

| Copy | Notes |
|---|---|
| **Fiblets** | Minions. May change. Code stays `Minion`. |
| **Summoner’s Staff** | Stolen in the raid; Area 5 leader holds it; reward for beating the final boss. |
| **Earth** | Setting of **this** game. No native magic until the player / fiblets arrived. |
| **the other world / the other realm** | Fiblet + player home. Unnamed on purpose. Not “dimension.” |
| **Type Essence core** | The Type Essence relic for that land. |
| **Master Shield** | Area 1 Fire slaver (forge). Unlocks Stage 2 **parry** later. One-off. |
| **absorb** | A type must be absorbed before you can remnant-summon it. |

Still unnamed until content pass: castle, overlord, the five original “heroes,” most Relic identities, **the realm’s proper name**.

---

## 3. Now (working premise, 2026-10-08)

You wake centuries later in your ruined castle — a ghost, a **shell of your former self**. Five humans the world still calls “heroes” once raided you. Their **bloodlines** still hold power. Without the staff you can still call a **few** fiblets and grow that remnant (hub capacity). Goal: get your strength back, take revenge, **reclaim the staff**.

---

## 4. Then — the raid

Five humans raided the castle, killed you, and **stole the Summoner’s Staff**. They wanted **the magic that did not exist on Earth before you**, and they already hated what wasn’t them. They thought that magic **was the fiblets themselves**. They **never learned about the cores**.

As you died you sent **one fiblet of each type** out with each core to hide them in the wilderness around the castle — that’s why five cores sit in five lands (radial world, GDD §11). In human memory the raiders are “heroes.”

The five bloodlines are still around. The **leader** (Area 5 main boss) still holds the staff. The other four slavers do **not** each need a staff — the leader (and the original raid) is why fiblets can still be called into the world; the five use them as labour.

---

## 5. Two places (lean 2026-10-08 / 09)

- **This game = Earth.** Earth had **no magic** until you arrived.
- **Home = the other world / the other realm** (unnamed). Worse than Earth: bigger beasts, **non-fiblet magic users**.
- You are their king / leader. **You** were running from something in the realm (**what** is still open). You took a **host** — as many fiblets as you could at the time — and built a seat here. Plan: **bring the rest over later**. Humans killed you first.
- Most of the people **still wait at home**, which is why summoning still reaches them.
- Humans hated you on day one **and** wanted the magic.
- **Do not** use souls-in-a-well. The crossing / portal from the realm is **not** a playable Earth dungeon.

**Ending lean:** go back to the realm. Original plan was evacuate-to-Earth; Earth turned out to be the trap — both can be true. **Sequel hook** = take control of home — **not this game**. Reclaiming the staff is how you **open the way home**. Extra combat kit / a playable home-world map is **not** this game. Extra party size / NG+ / ending cinematic still TBD (GDD §11).

---

## 6. Cores, soak, typed lands

Fiblets have magic **without** a core, but not full strength. Returning the core to the **hub shrine** is how that type reaches potential (upgrade ranks). Slavers never knew the cores existed — they hunt people, not dens.

The five cores were **hidden on your last order**, not dropped at random. Wildlife found the dens. Centuries of leak warped that land. Soak varies:

- Starting **Rats** barely drew any → tiny white Essence.
- Later elites more.
- The **mid-boss nested on the core** is the most changed and yields the **Type Essence core**.

White Essence = leaked magic scraps (your power in the land). Drop **amounts** TBD in playtests — don’t invent a second loot table.

**Couriers:** they hid the cores first. Opening Stone is **not** automatically the Stone courier. Courier fates (caught by which slaver, dead, etc.) still **open**.

Area 1 mountain goat = **example** mid-boss, not a locked roster. Wild land colours follow **cores** (`COLOUR_PALETTE.md`), not necessarily the forge at the far end of the area.

---

## 7. The lie in the summon

With the stolen staff, humans kept calling fiblets from the realm. On the other side it **felt like you** calling them to Earth — the rescue they were waiting for. By the time they came through, they saw it wasn’t you. **Too late.** Chains.

That’s why enslaved fiblets “won’t serve” — they were **tricked**, not hired. Real magic, never full potential without the cores.

**Enslaved fiblets (2026-10-08):** chained labour + elemental tools. On that slaver’s death they **let you absorb** that type.

**Still open (gameplay — GDD §11):** chained labour vs combat — scenery/NPCs in the arena (you don’t kill “your” Fire fiblets) vs forced to fight you until the slaver dies. Unlock still only on slaver kill.

---

## 8. Opening / ghost-wake (lean 2026-10-09)

A Stone fiblet that **escaped the leader’s mines** reaches the ruins and **lets itself be absorbed** — that **resurrects you as a ghost**. Then you can summon Stone, weakly. Wrecked throne, statue of your former self.

Not told in a cutscene; placement + later relic text. Player creature/theme still open (GDD §3.2 / §11). Absorb VFX not built.

You only summon a type after you have **absorbed** it. Capacity caps *how many*. Hub “summon more” is remnant summoning **without** the staff — real creatures from home, only a few at a time.

---

## 9. Route, slavers, relics (mechanics live in GDD §4 / §9)

Story shape for the map. Numbers / phase order: GDD.

**You walk the warped land of the type you already have** (mid-boss = that land’s **core**). **Main boss at the end sits in a different environment.** Beat them → **absorb the next type**. Die before a slaver kill = no absorb.

| Stretch | Lean / lock | Seat / job |
|---|---|---|
| **Opening** | Stone absorb (mine escapee) | Ruined castle hub, geographic centre |
| **Area 1** | Stone country (goat / Stone core) → **fiery forge** | **Fire slaver** (smith). Absorb Fire. **Master Shield** (parry later; **one-off**). Stone-only until that kill. |
| **Area 2** | **Lean 2026-10-09:** Nature slaver at the end (farms) | Enter Fire land with Fire already unlocked; Tab around here |
| **Area 3** | **Lightning slaver locked 2026-10-09** | Nature land → tech hold / pads. Absorb Lightning. Extra reward **lean:** tech item **and/or** teleporter / map-access (fits hub Lightning-pad shortcut). Not a second shield. |
| **Area 4** | **Lean:** Ice usurper, high mountains | Someone **betrayed the Ice hero’s lineage**, took the Ice fiblets, hid alpine. Boss = **usurper**, not necessarily the original bloodline. No labour pitch required. Absorb last type (Ice on this lean). |
| **Area 5** | Last type’s **core**, then **rich capital** | **Stone leader** + remaining Stones + **Staff**. No sixth type. |

Swap Area 2 / 4 if Nature lifesteal is ever made a **passive on basics** — then delay Nature. **Nature lifesteal = charged special only** (not every basic peck) so it can sit earlier.

**Don’t clone the shield** (lean 2026-10-09): five identical “boss drops a player toy” beats would feel samey. Absorb / core / staff already differ by role. Extra per-slaver kit only if a later area *needs* one.

Stage 2 **code** (parry) still **Phase 5**. Story grant = Master Shield from Area 1 Fire slaver.

Fortress names are examples only.

---

## 10. Still open — do not invent in implementation

- **What you were running from** in the realm; realm look and proper name.
- **Five courier fates** (opening Stone is the mine escapee, not automatically the Stone courier).
- **Chained labour vs combat** in slaver arenas (GDD §11).
- **Staff after the last fight** as extra kit / NG+ / cinematic — story lean is “opens the way home,” not a sixth combat form and not a playable second world (GDD §11).
- Area 3 prize = **tech relic vs teleporter** (pick when that area is built).
- Area 2 / 4 Nature-then-Ice is a **lean**, not a lock.
- Castle / overlord / five “heroes” / most Relic copy.
- **Core presentation** (mid-boss den vs floating on the shrine).
- White Essence **drop amounts** (soak story is the lean; numbers in playtests).
- Player creature / theme (armour-stage lean already in GDD §3.2).
