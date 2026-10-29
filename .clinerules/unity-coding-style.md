# Coding Style

Core coding discipline — simplicity, scope, and when reusable systems are justified.

- Use the simplest fix that solves the task. Keep edits small and focused — no big rewrites unless asked.
- Do not build a generic/reusable system for a need that has only appeared once — **unless** it's content already confirmed to repeat by design (e.g. the 5 minion types, 10 bosses, 5 gate types covered by `Docs/GameDesignDocument.md` Section 10's data-driven architecture). That confirmed repetition is a standing exception to "wait for the pattern to repeat 2-3 times" — it's known scope, not speculation.
- **Built-ins vs. packages vs. custom code:**
  - Prefer Unity built-ins (Rigidbody2D, Animator, Input System, Tilemap, uGUI) for foundational systems Max is still learning — input, movement/physics, animation, core UI. This is what tutorials/docs are built around.
  - For narrower, well-solved gaps outside Unity's built-in scope (pathfinding, tweening, save serialization, etc.), **search for an existing package/asset first** whenever a new system is needed or an existing one needs to get meaningfully better — before building it custom. Report back what's found (license — must allow commercial use, cost, how actively maintained, a brief recommendation) and decide together before adopting or building from scratch.
  - Cost isn't a hard blocker — Max will pay if the time saved/capability gained justifies it. Always surface the price so it's his call; never assume free-only.
  - Whichever is chosen, say briefly why.
- Before coding: explain the plan in plain English. After coding: explain what changed, why, the risk, and quick manual test steps.
- If replacing an existing fix, say what's changing and why, and re-test the old bug path.
- Use accessible language — Max is new to the Unity editor; avoid unexplained jargon.
