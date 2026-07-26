# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-26)

Player HP / defeat stub **verified playable**. C# SerializeField defaults synced to Rat/Stone prefab tunables.

**Built / verified**

- `PlayerHeartsHud` + `hearts` sheet (top-left; size/spacing/padding Inspector-tunable).
- Shared `Health` + Player invulnerability `0.5s`; start kit Player `4` / Rat `5`/`1` / Stone `10`/`1`.
- `DefeatHandler` + `DefeatScreenFeel` + `YouDied_sprite` — control lock → fade → freeze. Prefab Feel slot empty OK (auto-find).
- Player `DeathFeel` (squash/fade `2s` each) + `death_puff` — freeze mid-sequence intentional.

**Code defaults synced to Rat/Stone prefabs** (existing prefab overrides unchanged)

- `EnemyCombat`: aggro 5, attack range 1.2, attack speed 0.3
- `MinionController`: damage 1, range 1.2, speed 0.3, aggro 5
- `AttackLunge` 0.2 · `HitSparkOnAttack` destroy 0.25s · `DeathFeel` squash/fade 0.5s
- `StoneSpecial` leap 0.5 / hop 2 / stun 1 · `CombatKnockback` 2.5 / 0.25 / 1
- `StunStarsFeel` bob off · `DirectionalShadow` vertical offset 0.3125 · Stone ready outline colour

**Deferred**

- Death / combat SFX; damage number popups.
- Real defeat → base / Essence drop.
- Dodge; telegraphs; mini-boss; recruitment (Phase 3).

## Next step

Phase 2 leftover: **dodge** or **telegraphs** / mini-boss — pick when you start again.
