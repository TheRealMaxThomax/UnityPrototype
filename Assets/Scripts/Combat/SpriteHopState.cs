using UnityEngine;

// Shared hop height written by leap/knockback gameplay; SpriteHopFeel reads it to lift Visual.
// On any actor that can leave the ground visually (Stone, Rat, …).
public class SpriteHopState : MonoBehaviour
{
    public float Height { get; private set; }

    public void SetHeight(float height)
    {
        Height = Mathf.Max(0f, height);
    }

    public void Clear()
    {
        Height = 0f;
    }

    private void OnDisable()
    {
        Height = 0f;
    }
}
