using UnityEngine;

// Feel-only: plays a one-shot "door shut" sound the moment a ScenePortal is used (E pressed on an
// Interact door, or walking into a WalkIn zone). Listens to ScenePortal.Triggered; never writes gameplay truth.
// The sound comes from a small temporary 2D AudioSource that survives the scene load, so it is not
// cut off when the next scene loads (a normal one-shot would be destroyed with the old scene).
// Put on the same object as the ScenePortal (e.g. the castle gate portal in StoneArea1).
[RequireComponent(typeof(ScenePortal))]
public class ScenePortalSfxFeel : MonoBehaviour
{
    [Tooltip("Empty = uses the ScenePortal on this same object.")]
    [SerializeField] private ScenePortal portal;
    [Tooltip("The door sound (e.g. door_open from Assets/Audio/SFX/Environment).")]
    [SerializeField] private AudioClip openSfx;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.8f;

    private bool warnedNoClip;

    private void Awake()
    {
        if (portal == null)
        {
            portal = GetComponent<ScenePortal>();
        }

        if (openSfx == null)
        {
            WarnNoClip();
        }
    }

    private void OnEnable()
    {
        if (portal != null)
        {
            portal.Triggered += HandleTriggered;
        }
    }

    private void OnDisable()
    {
        if (portal != null)
        {
            portal.Triggered -= HandleTriggered;
        }
    }

    private void HandleTriggered()
    {
        if (openSfx == null)
        {
            WarnNoClip();
            return;
        }

        GameObject host = new GameObject("PortalSfx_" + openSfx.name);
        DontDestroyOnLoad(host);

        AudioSource source = host.AddComponent<AudioSource>();
        source.clip = openSfx;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.loop = false;
        source.Play();

        // Real-time cleanup: the clip's own length, plus a little slack.
        Destroy(host, openSfx.length + 0.1f);
    }

    private void WarnNoClip()
    {
        if (warnedNoClip) return;

        warnedNoClip = true;
        Debug.LogWarning(
            $"ScenePortalSfxFeel on '{name}' has no Open Sfx — drag the door sound from Assets/Audio/SFX/Environment into that slot.",
            this);
    }
}
