using UnityEngine;

// Shared world-space snap to the project's art grid (PPU 16 — one sprite pixel = 1/16 unit).
// Use for feel/UI draw positions so pixel glyphs stay consistent. Gameplay movement stays free-float.
public static class PixelSnap
{
    public const float PixelsPerUnit = 16f;
    public const float PixelSize = 1f / PixelsPerUnit;

    public static float Snap(float worldValue)
    {
        return Mathf.Round(worldValue / PixelSize) * PixelSize;
    }

    public static Vector2 Snap(Vector2 worldPosition)
    {
        return new Vector2(Snap(worldPosition.x), Snap(worldPosition.y));
    }

    public static Vector3 Snap(Vector3 worldPosition)
    {
        return new Vector3(Snap(worldPosition.x), Snap(worldPosition.y), worldPosition.z);
    }
}
