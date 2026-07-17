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
- Nothing new committed to git since the "I just commited" checkpoint earlier — everything above is still uncommitted local work.

## Next step
Continue Phase 1 vertical slice (`GameDesignDocument.md` Section 9, item 1) — finishing "1 simple enemy type," in order:
1. **Not started:** `Enemy.cs` (`Assets/Scripts/Enemies/`) — single file, `[RequireComponent(typeof(Health))]`, destroys itself on `Health.Died`. No movement, no attacking back (that's Phase 2).
2. **Not started:** create the `Enemy` GameObject — placeholder sprite, small feet `CircleCollider2D` (physical, matching the new convention) *plus* a separate tile-footprint-sized `BoxCollider2D` set as a Trigger (for click/attack detection), `Health`, `Enemy`. New `Enemies` Physics2D layer.
3. **Not started:** minion basic attack — implement `MinionController`'s `Attacking` state (approach a target enemy, deal damage on a repeat timer until it dies).
4. **Not started:** teach `MinionCommandManager` to tell "clicked an enemy" (route to attack) apart from "clicked empty ground" (route to send-to-position, what exists now) — check the `Enemies`-layer Trigger collider at the click point.
5. After that: one small hand-built area rounds out the Phase 1 checklist.
