using System.Collections;
using UnityEngine;

// Feel-only: tiny nudge of the attacker toward the victim on a successful hit, then ease back.
// Prefer assigning a sprite/visual child so feet + Rigidbody stay planted; if Visual is empty,
// uses this Transform and moves via Rigidbody2D when present (so physics stays in sync).
// Orchestrators call Play after a hit — never writes gameplay outcomes.
public class AttackLunge : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float distance = 0.12f;
    [SerializeField] private float outDuration = 0.04f;
    [SerializeField] private float returnDuration = 0.08f;

    private Rigidbody2D rb;
    private HitStopLock hitStopLock;
    private Coroutine lungeRoutine;
    private Vector2 lungeHome;
    private Vector3 visualRestLocal;

    private void Awake()
    {
        if (visual == null)
        {
            visual = transform;
        }

        hitStopLock = GetComponent<HitStopLock>();

        // Only drive physics when lunging the root body — a sprite child uses localPosition only.
        if (visual == transform)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    private void OnDisable()
    {
        StopLungeAndRestore();
    }

    // Nudges toward a world-space point (usually the victim), then returns to where we started.
    public void Play(Vector2 towardWorldPosition)
    {
        if (visual == null || distance <= 0f) return;

        Vector2 from = rb != null ? rb.position : (Vector2)visual.position;
        Vector2 direction = towardWorldPosition - from;
        if (direction.sqrMagnitude < 0.0001f) return;

        direction.Normalize();

        if (lungeRoutine != null)
        {
            StopCoroutine(lungeRoutine);
            RestoreHome();
        }

        // Capture home NOW (not Awake) — Awake was spawn pos and teleported fighters across the room.
        lungeHome = from;
        visualRestLocal = visual.localPosition;
        lungeRoutine = StartCoroutine(LungeRoutine(direction));
    }

    private IEnumerator LungeRoutine(Vector2 worldDirection)
    {
        Vector2 peak = lungeHome + worldDirection * distance;

        float outSeconds = Mathf.Max(0.0001f, outDuration);
        float elapsed = 0f;
        while (elapsed < outSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / outSeconds);
            SetLungePosition(Vector2.Lerp(lungeHome, peak, t));
            yield return null;
        }

        SetLungePosition(peak);

        // Hold the strike pose for local hit-stop (pair freeze) so impact reads, then ease back.
        while (hitStopLock != null && hitStopLock.IsFrozen)
        {
            yield return null;
        }

        float returnSeconds = Mathf.Max(0.0001f, returnDuration);
        elapsed = 0f;
        while (elapsed < returnSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnSeconds);
            SetLungePosition(Vector2.Lerp(peak, lungeHome, t));
            yield return null;
        }

        RestoreHome();
        lungeRoutine = null;
    }

    private void SetLungePosition(Vector2 worldPosition)
    {
        if (rb != null)
        {
            rb.MovePosition(worldPosition);
            return;
        }

        Vector3 worldOffset = (Vector3)(worldPosition - lungeHome);
        Vector3 localOffset = visual.parent != null
            ? visual.parent.InverseTransformVector(worldOffset)
            : worldOffset;
        visual.localPosition = visualRestLocal + localOffset;
    }

    private void RestoreHome()
    {
        if (rb != null)
        {
            rb.MovePosition(lungeHome);
            return;
        }

        visual.localPosition = visualRestLocal;
    }

    private void StopLungeAndRestore()
    {
        if (lungeRoutine == null) return;

        StopCoroutine(lungeRoutine);
        lungeRoutine = null;

        if (visual != null)
        {
            RestoreHome();
        }
    }
}
