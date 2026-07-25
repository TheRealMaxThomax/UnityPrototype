# Session Notes

Day-to-day continuity — where we left off, immediate next step. Not for design decisions (those live in `GameDesignDocument.md` Section 11).

## Last session (2026-07-25)

Phase 2 Stone special **A + A2 stun** playable. Slice B planned / logged — not built yet.

**Built**

- Damage flash (Visual-child fix), `StunState`, Stone slam stun, knockback/knockup.

**Logged (GDD) — Slice B + art**

- All minion types: **shared base sprite sheet/anim**; per-type **recolour** (optional horns later).
- Slice B: `MinionSpecialCharge` + charge-gated `F` + consume on leap start + custom **Shader Graph** ready outline (glow only when full).
- B2: stun stars. Later: charge bar with hold-to-reveal-all HP.

**Deferred**

- Slice B implement; B2 stun stars; Slice C polish; Tab filter; etc.

## Next step

1. Implement Slice B — charge → gate `F` → Shader Graph ready outline.
