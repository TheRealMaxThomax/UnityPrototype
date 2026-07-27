# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## This session (2026-07-27) — wrapped

**Combat SFX pass — good enough / playable**

- Death puff (`OneShotSfx` + Death Splat on `death_puff`)
- Hits: Rat/Stone `basic_hit`, Player `player_hit` via `SfxOnDamaged`
- Dodge `player_dash` on `PlayerDodgeFeel`
- Special ready `minion_special_charge` on `MinionSpecialReadyFeel`
- Stone slam `stone_special_slam.wav` on `stone_special_slam` via `OneShotSfx`
- Clips amplified in Audacity (recommended peak). Prototype loudness OK; not final release mix.
- Tooling: ChipTone for SFX; FL later for music / You Died; SFXCreator optional later

**Still deferred SFX:** You Died stinger, UI/command clicks (not needed for combat).

## Next session (priority order)

1. **Damage number popups** (Stardew-style float digits on hit — GDD §5.2)
2. **Hold-to-reveal HP bars** + minion special charge text e.g. **`4/10`** (type ready colour)
3. Then **Main castle hub / game start** → work through **Area 1**

## Deferred

- Telegraphs (with first special enemy / Area 1)
- Tab type-select (with 2nd minion type)
- Real defeat → base (after Hub)
- Mini-boss + recruitment systems in Area 1 / Phase 3
- **Audio Mixer master** + player volume sliders (Master / SFX / Music) — boost past raw clip level; rewire off bare `PlayClipAtPoint` into mixer groups. Post-combat-polish / settings work.
- You Died / defeat SFX (maybe FL Studio)
- UI / command SFX (send/recall) — optional polish
- **Optional tool:** Unity **SFXCreator** (~$10) — ChipTone-like inside Unity; skip while ChipTone is enough
