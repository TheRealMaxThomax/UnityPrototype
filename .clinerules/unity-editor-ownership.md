# Editor Ownership

Who owns Unity editor assets (scenes/prefabs/ScriptableObject instances) and how the agent proposes changes to them.

Max owns all Unity Editor-side wiring. Never silently modify scene/prefab state to "make things work."

- **Never** call `AddComponent<T>()` in `Awake()`/`Start()` to compensate for a missing prefab component. Use `GetComponent<T>()` + `[RequireComponent]`, or log a clear warning naming the GameObject and the component to add manually.
- **Do not edit** `.unity` scenes, `.prefab` files, Animator Controllers/clips, Materials, meshes, or ScriptableObject **asset instances** (`.asset` files under `Assets/Data/`) without Max explicitly saying yes in that chat.
- **Exception:** ScriptableObject **class definitions** (`.cs` files under `Assets/Scripts/Data/`) are ordinary code — write these freely. Only the created asset *instances* (values filled in via the Inspector) are protected.
- Instead of editing a protected asset, describe the change: which asset, which property, which value, expected result.
- When a new script needs manual wiring, give numbered editor steps (which prefab/GameObject, which script, what to drag where) in the same reply.
- Never patch scenes/prefabs silently just to get a task to "work" — flag the gap instead.
