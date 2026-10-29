# Animation & Audio

Animation timing and audio playback conventions.

**Scope:** applies when working on gameplay scripts (`Assets/Scripts/**/*.cs`). Not needed for docs-only or art-only tasks.

- Prefer animation events for gameplay timing over hardcoded clip-length guesses. If a timer fallback is unavoidable, mark it clearly as temporary.
- Play sounds from the correct transform (player/weapon/hit point) — not world origin by accident.
- Stop/dispose looping sounds and effects on cancel, disable, and destroy — never leave orphaned loops running.
