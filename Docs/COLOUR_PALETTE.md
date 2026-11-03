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

- **Muted body** mid `#594680` (row 6; H 260 / S 45 / V 50). Eyes/trim one step punchier on that row. Later armour / helmet stay **cool grey** (row 5) so stages read as earth plate over a ghost.
- **Hero / loud** `#884dff` — summon puff, absorb burst, Staff reclaim flare. One swatch on the loud row; not a minion ready-outline.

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
| Player / wraith mid | `#594680` |
| Player hero (summon / absorb / Staff) | `#884dff` |
| Reach ring idle | Faded white (low alpha) |
| Reach ring combat | `#884dff` line + soft purple glow (same swatch as the hover cursor glow) |

Essence loud colour TBD (muted + soft white glow OK). Optional tiny wraith glitter on pickups — do **not** recolour white Essence to purple.

**Ambient motes (2026-10-22):** tinted per land in three tiers — `_Far` = **faded** land colour (Stone = faded brown-white), `_Near` = between, `_Core` = that land’s **peak** colour (boss arena; peak also leaks onto arena objects / the mid-boss). Atmosphere only, not the white Essence pickup. Stone peak hex: add to the swatch table when picked.

**Hit sparks (plan 2026-10-22):** custom sprites in a few red/yellow shades so they read on any backdrop (incl. peak-colour boss arenas). Until drawn, current white sparks stay.
