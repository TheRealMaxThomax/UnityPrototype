using UnityEngine;
using UnityEngine.Serialization;

// Feel-only: shows a hand-drawn "E" key sprite above an interactable while its CanInteract is true
// (IInteractable: ScenePortal = in range AND facing the door; EssenceBloodstain = in range), and hides it
// otherwise. Reads it; never writes gameplay truth.
// The sprite fades in/out and bobs gently; the bob offset snaps to the 1/16 pixel grid (PixelSnap) like
// EssenceBobFeel, so it steps in whole pixels instead of gliding.
// Mount on a GameObject with a SpriteRenderer using Assets/Art/UI/Interactable/E_Interact.
// The key follows the interactable's POSITION only (never its rotation/scale), but if this object is a child of
// something that rotates (e.g. a wobbling phial), keep it off that rotating object or the key tilts too.
[RequireComponent(typeof(SpriteRenderer))]
public class InteractPrompt : MonoBehaviour
{
    [Tooltip("The interactable this key follows: drag the object that has its script (ScenePortal, EssenceBloodstain, ...).")]
    [FormerlySerializedAs("portal")]
    [SerializeField] private Component interactable;
    [Tooltip("Resting spot of the key, relative to the interactable object (world units, 16 = one tile).")]
    [FormerlySerializedAs("offsetFromPortal")]
    [SerializeField] private Vector2 offsetFromInteractable = new Vector2(0f, 1f);
    [Tooltip("How far up and down the key travels from its resting spot (0.125 = 2 pixels each way).")]
    [SerializeField] private float bobHeight = 0.125f;
    [Tooltip("Seconds for one full up-and-down cycle. Bigger = slower, lazier float.")]
    [SerializeField] private float bobPeriod = 1.5f;
    [Tooltip("Seconds to fade in/out. 0 = instant pop.")]
    [SerializeField] private float fadeDuration = 0.15f;
    [Tooltip("AmbientFX draws over everything (walls, actors) so the key is never hidden behind the gate art.")]
    [SerializeField] private string sortingLayerName = "AmbientFX";
    [SerializeField] private int sortingOrder = 20;

    private SpriteRenderer spriteRenderer;
    private IInteractable target;
    private Color baseColor;
    private float alpha;
    private float bobPhaseSeconds;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        spriteRenderer.sortingOrder = sortingOrder;

        int layerId = SortingLayer.NameToID(sortingLayerName);
        if (SortingLayer.IsValid(layerId))
        {
            spriteRenderer.sortingLayerID = layerId;
        }
        else
        {
            Debug.LogWarning($"InteractPrompt on '{name}': Sorting Layer '{sortingLayerName}' doesn't exist — " +
                "type an existing layer name in Sorting Layer Name.", this);
        }

        if (spriteRenderer.sprite == null)
        {
            Debug.LogWarning($"InteractPrompt on '{name}' has no Sprite on its Sprite Renderer — drag " +
                "Assets/Art/UI/Interactable/E_Interact into the Sprite slot.", this);
        }

        target = InteractableLookup.Find(interactable);
        if (target == null)
        {
            Debug.LogWarning($"InteractPrompt on '{name}' has no Interactable (or the object has no interactable " +
                "script like ScenePortal / EssenceBloodstain) — drag the object that has it into the Interactable " +
                "slot. The prompt will never show until then.", this);
        }

        SetAlpha(0f);
    }

    private void LateUpdate()
    {
        if (target == null || interactable == null) return;

        float goal = target.CanInteract ? 1f : 0f;
        float next = fadeDuration > 0f
            ? Mathf.MoveTowards(alpha, goal, Time.unscaledDeltaTime / fadeDuration)
            : goal;
        SetAlpha(next);

        if (alpha <= 0f)
        {
            // Hidden: restart the bob so every appearance begins at the same point of the wave.
            bobPhaseSeconds = 0f;
            return;
        }

        bobPhaseSeconds += Time.deltaTime;
        float period = Mathf.Max(0.01f, bobPeriod);
        float wave = Mathf.Sin(bobPhaseSeconds / period * Mathf.PI * 2f); // -1 .. 1

        // Snap the resting spot and the bob offset separately, so the key steps in whole pixels.
        Vector3 rest = PixelSnap.Snap(interactable.transform.position + (Vector3)offsetFromInteractable);
        rest.z = transform.position.z;
        transform.position = rest + Vector3.up * PixelSnap.Snap(wave * bobHeight);
    }

    private void SetAlpha(float value)
    {
        alpha = value;
        Color c = baseColor;
        c.a = baseColor.a * alpha;
        spriteRenderer.color = c;
        // Fully hidden = renderer off, so an invisible key costs nothing and can't catch a stray frame.
        spriteRenderer.enabled = alpha > 0f;
    }
}
