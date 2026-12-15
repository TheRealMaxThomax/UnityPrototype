# Game Lore

Working story bible. **How the game plays** stays in `GameDesignDocument.md`. **Player-facing names** also sit in `NAMING_CANON.md`. Code / layers / prefabs stay `Minion` even when copy says Fiblets.

**Status words used here:**
- **Locked** — do not silently reverse.
- **Lean** — current direction; can still change if something fights play.
- **Open** — do not invent in implementation.

> **2026-10-30 rewrite (lean, not fully locked).** The old "Summoner's Staff / another realm / Earth-has-no-magic" premise is **superseded** by a native dark-fantasy world built on **five cores + five rings**. This is the current direction; details may still shift. Treat the core model (core/ring/essence/sanctuary) and the opening as **lean**, the broad shape as settled-until-it-isn't.

---

## 1. How the player learns it (locked 2026-10-09)

The person holding the controller starts knowing **nothing**. The character (the Summoner) **remembers**.

Lore drips through relic / item descriptions, environment, and pickups. A small cast of castle residents gives short conversations (not dialogue trees), but much remains environmental storytelling. The opening does **not** recap the betrayal in full.

---

## 2. Working player-facing names

| Copy | Notes |
|---|---|
| **Fiblets** | Minions. Code stays `Minion`. |
| **The Summoner** | The player (a ghost returning as its former self). |
| **Core** (Type Essence core) | Source + blueprint for one Fiblet type; hidden in the wild, leaks power. |
| **Ring** | Forged channel for a core; summons + commands that Fiblet type. |
| **Essence** | Fuel used to create / empower Fiblets. |
| **Essence Phial** | Small leather-strapped glass vessel the Summoner carries Essence in **outside the hub**. Dropped on death (the bloodstain) — walk back and reclaim it. Goblin-crafted gear flavour. Code stays `EssenceBloodstain`. |
| **Sanctuary** | Castle room housing a recovered core + its upgrades. |
| **Master Shield** | Major Relic that grants **parry** (Stage 2). |
| **ring bearer** | A descended hero / family head holding a stolen ring. |

Still unnamed until content pass: castle, the five original "heroes" and their modern families, most Relic identities, resident names.

---

## 3. Now (working premise, 2026-10-30 — lean)

Long ago a powerful **Summoner** forged **five living cores** and **five matching rings** to create and command the **Fiblets** — elemental servants with names and personalities. **Five heroes** killed the Summoner and each stole a **ring**, enslaving the Fiblets that remained. The **cores** were hidden in the wilderness, where their leaking power **corrupts a beast** that finds them — that creature becomes each region's **mid-boss**.

The world is **inherently magical** (dark fantasy): goblins, undead, witches, constructs, monsters and magical wildlife all exist naturally, unrelated to the Fiblets.

Reborn as a **ghost**, the Summoner must reclaim the five rings, recover the five cores, restore the castle sanctuaries, and free — or command — the creations stolen from them.

---

## 4. The four-way model (the load-bearing split)

- **Core** — the *source and blueprint* for one Fiblet type. Stays wild/hidden after the Summoner's death; leaks power; corrupts the beast that settles on it (the mid-boss). **Recovering it unlocks that type's Ult (charged special) + upgrade tree** — without it, the type fights with basic attacks only.
- **Ring** — the *forged channel* that safely draws a core's power, summons that Fiblet type, and commands it. **Ring = summon** (basic attacks). Each of the five heroes stole one.
- **Essence** — the *fuel* used to create and empower Fiblets.
  - **Essence Phial** — the *physical carried container*: holds Held Essence **outside the hub**; drops where the Summoner falls. The **altar orb** is the opposite half — it *banks* Essence **in the hub** (Stored, safe from death). Phial = carry, orb = bank. The Phial is a goblin-engineer-style crafted vessel (leather straps), tying into the Workshop's capacity upgrades.
- **Sanctuary** — the castle room that *houses a recovered core* and its upgrade tree.

The rings can remotely summon/control Fiblets but **cannot** reveal a core's location or contain it from a distance — which is why the cores stayed wild.

---

## 5. Why the "heroes" can enslave Fiblets (lean)

The Summoner forged each ring as an **unrestricted command tool**, never imagining another would wield one. A ring's wearer can:

- Summon its matching Fiblet type.
- Issue commands the Fiblets are **magically compelled** to obey.
- Sense their general presence.
- Brand summoned Fiblets with its authority.

Fiblets stay **conscious, with personalities**; they know they serve the wrong master but physically cannot resist a direct command — which makes fighting **controlled Fiblets** tragic, not willing. Under the **creator** they retain **free will** (a ring is their original connection, not suppression). The game does **not** philosophically interrogate this further — it reads simply: *free under the player, forcibly commanded under the heroes.*

**Controlled Fiblets** are visually unmistakable (binding aura, glowing restraint mark, collar/chain, ring-coloured tether, distressed animation). Defeating the bearer frees every survivor. The knife cuts physical restraints; **Spirit Sever** cuts a ring's magical control.

---

## 6. The five families (lean)

The current ring bearers are **descendants** of the original five heroes (a century or more later). Over generations the families became **empires**, drifted apart, and now openly fight — which is why the **Stone and Ice bearers** are at war.

---

## 7. The opening (lean)

1. The Stone and Ice ring bearers go to war over (among other things) **mineral deposits beneath a goblin mountain**.
2. A **rogue mountain goblin** — a former mine surveyor/engineer who sabotaged the Stone bearer's strip-mining and was branded a **traitor** — creates an opening amid the chaos.
3. The **Stone ring is knocked loose**, breaking its command over nearby Stone Fiblets.
4. One freed **Stone Fiblet** grabs the ring; separated from its false wearer, the ring **resonates/pulls toward its maker**.
5. The Fiblet follows that pull back to the ruined castle and returns the ring to the Summoner's corpse — **awakening the ghost**.
6. The player can now use Essence to summon Stone Fiblets.

The Stone bearer (wounded / occupied / doubting the Fiblet will survive) cannot pursue immediately — then realizes the creator has returned.

---

## 8. The final enemy = the Stone bearer (lean)

The final antagonist is the **Stone bearer who lost their ring at the start**. After losing the ring they hold **no supernatural Stone power** — only:

- Wealth and a masterwork arsenal.
- Elite mercenaries, armies, constructs and siege devices.
- Extensive preparation and arena mechanisms.
- Personal, elite swordsmanship.

Their loss makes the whole game **personal**: their empire spends it trying to recover the Stone ring. The resolution is defeating them and completing the set of five rings and cores — **not** reclaiming a staff.

---

## 9. Route (mechanics live in GDD §4 / §9)

Repeating structure per region:

1. Acquire a **ring** → unlock its Fiblet type.
2. Explore that type's territory (native inhabitants: goblins, bandits, undead, witches — *not* every enemy matches the element).
3. Find the wild **core**.
4. Defeat the creature consumed by it (the **mid-boss**).
5. Use the ring to safely **recover** the core.
6. Restore its **sanctuary** + upgrade the type.
7. Defeat the next **ring bearer** and claim the next ring.

Notes:
- **Nature lifesteal = charged special only** (not every basic peck) so it can sit earlier.
- **Don't clone the shield** (lean): five identical "boss drops a player toy" beats would feel samey. The rings/cores/sanctuaries already differ by role; extra per-bearer kit only if a later area needs one.
- Stage 2 **parry** story grant = **Master Shield** (a Major Relic), not a ring.

---

## 10. Castle residents & the rogue goblin (lean)

A small cast lives in the castle (one per major room), speaking in short conversations — not dialogue trees. The **rogue mountain goblin** is the first resident and the anchor:

- A former **mine surveyor / engineer / foreman** who witnessed the Stone bearer strip-mine the mountain, force Fiblets into dangerous tunnels, collapse goblin settlements, and **pay goblin leaders** to look away.
- They **sabotaged** the operation → branded a traitor.
- They run the **Restoration Workshop** (castle room rebuilding + global upgrades).
- They voice the free-will difference: *"Same stone bodies. Different eyes… Yours play when you aren't watching."* and the darker *"They look free now. But they still obey you."* (ambiguous, left unanswered).

Also carried here as story colour (mechanics in GDD §4/§11): **persistent Fiblets** (named individuals), the mundane-reward layers (materials → hats, collections, bestiary, memorial), and the **music band**.

---

## 11. Still open — do not invent in implementation

- Original heroes alive vs. descendants — **lean: descendants** (§6).
- Whether crafted hats auto-return on death — **resolved: yes** (one-of-each).
- Exact resident identities and recruitment order; which rooms/services ship.
- The Summoner's exact former self / ghost presentation (armour-stage lean in GDD §3.2).
- Whether the player's appearance upgrade is per-ring-milestone (lean) — GDD §3.2.
- Castle / five-original-"heroes" / Relic copy names.
