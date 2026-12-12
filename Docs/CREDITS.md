# Credits

Third-party assets used in this game, and the attribution each license requires.

**This file is the source of truth for the in-game Credits page / bundled `CREDITS` text file at ship time.** Keep it current whenever an asset is added, swapped or removed.

**How to add an entry:** paste the Freesound (or other) link into chat. Claude fetches the page and fills in the fields below, then notes what it's used for and whether it's wired up yet.

**What CC BY 4.0 requires (the "Attribution" sounds):** credit the creator, link the license, link the original sound, and say if you changed it (looped, trimmed, edited in Audacity, etc.). Commercial use is allowed.
**What CC0 requires:** nothing. Public domain, so no credit is needed. CC0 sounds are logged in a separate section only so we remember where they came from.

---

## Needs credit in-game (CC BY 4.0)

| Sound | Creator | File in project | Used for | Status | Links | Modified? |
|---|---|---|---|---|---|---|
| Priest Healing Aura Loop | EminYILDIRIM | `Assets/Audio/SFX/Environment/CastleHub/essenceorb_loop.wav` (original download: `560254__eminyildirim__priest-healing-aura-loop.wav`) | Essence orb hover hum (`ProximityAudioFeel` on `EssenceAltar`) | In use | [Sound](https://freesound.org/people/EminYILDIRIM/sounds/560254/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Yes: looped / edited in Audacity |
| Channeling Magic Texture | mikiko850 | *(original downloaded: `849806__mikiko850__channeling-magic-texture.wav`; edited version not made yet)* | Sound when spending Essence on upgrades at the essence orb. **Not built yet** — hook up when the Essence + spend system exists. | Planned | [Sound](https://freesound.org/people/mikiko850/sounds/849806/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Yes: will be edited in Audacity |
| WoodDoor_Creak_03 | Wavewire | `Assets/Audio/SFX/Environment/CastleHub/door_sound_enter.wav` (original download: `813652__wavewire__wooddoor_creak_03.wav`). *Inferred from file dates after the enter/exit swap — Max to confirm.* | Door sound when **entering** the castle (`StoneArea1` gate → `CastleHub`, plays on the E press), `ScenePortalSfxFeel` on the gate portal | In use | [Sound](https://freesound.org/people/Wavewire/sounds/813652/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Yes: edited in Audacity |

### Suggested in-game credit text (CC BY)

> "Priest Healing Aura Loop" by EminYILDIRIM (freesound.org/people/EminYILDIRIM/sounds/560254) — CC BY 4.0 — modified.
> "Channeling Magic Texture" by mikiko850 (freesound.org/people/mikiko850/sounds/849806) — CC BY 4.0 — modified.
> "WoodDoor_Creak_03" by Wavewire (freesound.org/people/Wavewire/sounds/813652) — CC BY 4.0 — modified.

*(Only list a sound here once it is actually in the shipped game. Remove the lines for any "Planned" sound you end up not using.)*

---

## No credit required (CC0 / public domain)

| Sound | Creator | File in project | Used for | Status | Links |
|---|---|---|---|---|---|
| *(fire loop — title not recorded)* | *(not recorded)* | `Assets/Audio/SFX/Environment/CastleHub/fire_loop.wav` | Brazier fire crackle (`ProximityAudioFeel` on the `Brazier` prefab) | In use | *(paste the Freesound link to fill in title / creator — optional, since CC0)* |
| Door 1.wav | Bane_Sound | `Assets/Audio/SFX/Environment/CastleHub/door_sound_exit.wav` | Door sound when leaving the castle (`CastleHub` exit → `StoneArea1`), `ScenePortalSfxFeel` on `HubExitPortal` | In use (edited in Audacity) | [Sound](https://freesound.org/people/Bane_Sound/sounds/542551/) · CC0 |

**Music:** all music is Max's own original work (made in FL Studio with Surge XT), so it needs no credit or license entry. If a music track ever uses a sampled or downloaded sound, log it above. Sound effects are the only assets downloaded from others.

Other CC0 assets already in the project: the `m5x7` pixel font (Daniel Linssen, CC0 — `Assets/Art/Fonts/`).

---

## Source unknown — please confirm

| File in project | Used for | What's needed |
|---|---|---|
| `Assets/Audio/SFX/Environment/CastleHub/410259__adrimb86__fairy_sound.wav` | Not wired to anything that I know of | If it's unused, it can stay as an unused download or be deleted. If it ships, it needs checking (a Freesound file named by adrimb86). |

---

## Not yet audited

Earlier-made sounds (combat hits, dash, death splat, minion special blip, `wind.wav`, etc. under `Assets/Audio/SFX/`) have not been checked here. If any came from Freesound or an asset pack, add them above. Environment tiles and sprites are Max's own art or leftover pack art (`GDD` §9 1.5 / `MAP_DESIGN.md`) — check the pack licenses before shipping.
