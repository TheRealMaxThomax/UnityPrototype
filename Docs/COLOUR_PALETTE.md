# Colour Palette

**Mood:** dual-register — muted world, loud FX only.  
**Strip:** `Assets/Art/Colour Palette/Master_colour_palette.aseprite` (+ `.png`)

## Rules

| | Use for |
|---|---|
| **Muted** | Bodies, walls, cloth, armour, HP bars, most of the world |
| **Loud** | Hit sparks, telegraphs, Essence/Relic glow, element *special* peaks, minion **ready-special outline** (type colour — Stone orange, Ice blue, etc.; Shader Graph outline when special full) |

- Pick colours only from the master strip.
- Shade with **darker swatches on the same row** (grey row = steel/armour/Rat, not universal shadow).
- Eyes/trim can be slightly punchy muted — still below loud.
- New colour needed → add it to the strip first.
- ~3–5 colours per small sprite.

## Families (areas match minion hue)

Stone (Area 1) · Fire · Ice · Lightning · Nature  
**Player / wraith** is **not** a sixth land — other-realm remnant, not a typed biome.

- **Muted body** is **grey / cool-grey** with **white** (essence) accents — the Summoner reads as colourless so the five typed lands keep the colour spectrum. Eyes/trim = white (essence). Later armour / helmet stay cool grey so stages read as earth plate over a ghost.
- **Player identity (2026-12-11):** moved off the old purple scheme entirely. **White = essence = the Summoner's ally-side language** (cursor glow, reach ring, minion `!`, player accents); **grey = the player body** so he never melts into the white glow. No hero-purple loud swatch remains.

**Minions:** same base sprite sheet for all types — swap to that family’s muted body colours (+ loud ready-outline colour when special is full). Optional later: horn/accessory variants per type; silhouette stays shared.

**Floors vs minions (2026-10-06):** outdoor ground ≈ **one step darker** than that area’s minion body so the minion still pops. Caves/interiors go darker still. Quiet vs busy paint + Random Brush: `MAP_DESIGN.md` §8 Ground floors.

## Handy swatches

| Role | Hex |
|---|---|
| HP healthy | `#408060` |
| HP missing | `#8c322a` |
| Hit spark | White |
| Damage number popups | White (loud FX; same register as hit sparks) |
| Damage flash (body tint) | `#8c322a` (same swatch as HP missing — locked; not Fire peak) |
| Target Lock outline | White (steady; not a minion-type ready colour) |
| Fire peak | `#cc2d1f` |
| Lightning / temp telegraph | `#e6c317` |
| Nature peak | `#24b36b` |
| Ice peak | `#7fa9d4` |
| Ice mid | `#466380` |
| Player / wraith mid | cool grey (was `#594680` before the purple removal) |
| Player hero (summon / absorb / Staff) | white (was `#884dff`) |
| Reach ring idle | Faded white (low alpha) |
| Reach ring combat | White line + soft white glow (same register as the hover cursor glow) |

Essence loud colour TBD (muted + soft white glow OK). Optional tiny wraith glitter on pickups — do **not** recolour white Essence.

**Castle exterior walls (2026-12-11):** moved off the old purple style and off pure stone-brown. Now **cool grey-blue** — a neutral grey with a slight blue tinge, using the blue colour line's unsaturated/greyed swatches. This sits against the warm brown Stone terrain without blending into it (warm wilderness vs. cool man-made stone), and stays distinct across all five typed lands. **Castle stone ground:** now the same cool-grey family as the walls (one step darker) so floor reads as the same material in shadow, instead of an unrelated cold grey that clashed with the brown.

**Ambient motes (2026-10-22):** tinted per land in three tiers — `_Far` = **faded** land colour (Stone = faded brown-white), `_Near` = between, `_Core` = that land’s **peak** colour (boss arena; peak also leaks onto arena objects / the mid-boss). Atmosphere only, not the white Essence pickup. Stone peak hex: add to the swatch table when picked.

**Hit sparks (plan 2026-10-22):** custom sprites in a few red/yellow shades so they read on any backdrop (incl. peak-colour boss arenas). Until drawn, current white sparks stay.
