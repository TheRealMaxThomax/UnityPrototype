using UnityEngine;

// Shared hop height written by leap/knockback gameplay; feel scripts read Height / PeakHeight.
// PeakHeight is the planned apex for the current hop (so shadow/stretch normalize automatically).
// On any actor that can leave the ground visually (Stone, Rat, …).
public class SpriteHopState : MonoBehaviour
{
    public float Height { get; private set; }
    public float PeakHeight { get; private set; }

    // height = current lift; peakHeight = planned apex for this hop (e.g. knockupHeight / leap hopHeight).
    public void SetHeight(float height, float peakHeight)
    {
        Height = Mathf.Max(0f, height);
        PeakHeight = Mathf.Max(0f, peakHeight);
    }

    public void Clear()
    {
        Height = 0f;
        PeakHeight = 0f;
    }

    private void OnDisable()
    {
        Clear();
    }
}
