# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session
- Set up the Input Actions asset (`Assets/Settings/InputSystem_Actions.inputactions`) for the Phase 1 vertical slice: `Move`, `Point`, `Click`, `RightClick`, `MinionSelect` (Tab, Tap+Hold interactions).
- Built WASD player movement: `PlayerInputReader` + `PlayerMovement`. **Confirmed working.**
- Built the Stone minion's follow behavior: `MinionController` (state enum `Idle/Following/MovingToCommand/Attacking/Returning`). Fixed a physics snag (minion pushing the player) via new `Player`/`Minions` Physics2D layers with collision disabled between them. **Confirmed working.**
- Built the minion command system: `MinionCommandInputReader` + `MinionCommandManager`. Left-click-and-hold continuously re-aims the send command at the live cursor position, committing wherever you release (implemented `MovingToCommand`/`Returning` in `MinionController`); right-click recalls. Both on a `CommandCentre` GameObject. **Confirmed working.**
- Built `Health.cs` (`Assets/Scripts/Combat/`) — shared numeric HP component for any actor (player/minion/enemy/boss alike).
- Converted `Player` and `Stone`'s colliders from `BoxCollider2D` to small feet-anchored `CircleCollider2D` (Radius `0.15`, Offset `(0, -0.3)`), per the new collider convention (see below).
- Several design decisions discussed and locked into `GameDesignDocument.md`: shared numeric `Health` model with per-actor-type *display* only (Section 5.1); feet-anchored `CircleCollider2D` as the physical collider for every character; a **separate Trigger collider sized to the character's tile-grid footprint** (not the tiny feet-circle, and deliberately not a generous/forgiving radius) used only for click/attack-target detection — aiming is meant to stay a real skill (Section 12). Open questions added to Section 11: recall-timeout vs. permanent hold, exact heart/HP counts, minion collider crowding-size (tune once there's an enemy to swarm).
- Built `Enemy.cs` (`Assets/Scripts/Enemies/`) — single file, destroys itself on `Health.Died`, no movement/attacking back (Phase 2). Set up `BasicEnemy` prefab (placeholder built-in Square sprite, feet `CircleCollider2D` physical + tile-footprint `BoxCollider2D` Trigger, `Health`, `Enemy`, new `Enemies` Physics2D layer).
- Built minion basic attack: `MinionController`'s `Attacking` state (approaches target, deals `attackDamage` on a repeating `attackCooldown` timer until it dies, then resumes `Following`). Taught `MinionCommandManager` to tell "clicked an enemy" apart from "clicked ground" via `Physics2D.OverlapPoint` against a new Enemy Layer Mask slot, routing to `Attack` vs. `SendToPosition` accordingly. **Confirmed working** (attack, kill/destroy, ground-vs-enemy routing, and recall-mid-attack all tested in Play Mode).
- Added a Section 12 reminder in `GameDesignDocument.md` to set Pixels Per Unit = 16 (+ Filter Mode/Compression) on the first real art import, and to decide the Pixel Perfect Camera's matching PPU + Reference Resolution at the same time — not needed yet while only placeholder built-in sprites are in use.
- About to commit this session's work to git.

## Next step
Continue Phase 1 vertical slice (`GameDesignDocument.md` Section 9, item 1):
5. **Not started — last item:** one small hand-built area rounds out the Phase 1 checklist. Once that's in and playable end-to-end, Phase 1 (Section 9) can be checked off and Phase 2 ("Combat depth pass") starts.
