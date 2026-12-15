using UnityEngine;

// Shared helpers for Custom/MinionReadyOutline — property IDs + sprite UV rect for sheet-bleed clamp.
public static class SpriteOutlineUtil
{
    public static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");
    public static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    public static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
    public static readonly int SpriteUVMinId = Shader.PropertyToID("_SpriteUVMin");
    public static readonly int SpriteUVMaxId = Shader.PropertyToID("_SpriteUVMax");
    public static readonly int BendId = Shader.PropertyToID("_Bend");
    public static readonly int BendCurveId = Shader.PropertyToID("_BendCurve");

    // Custom/GrassBend: tip offset in whole pixels (+right / -left), bend curve (1 = straight, >1 = tip moves most)
    // + the sprite's UV rect (row maths).
    public static void WriteBend(SpriteRenderer renderer, MaterialPropertyBlock block, float bendPixels, float bendCurve)
    {
        if (renderer == null || block == null) return;

        renderer.GetPropertyBlock(block);
        block.SetFloat(BendId, bendPixels);
        block.SetFloat(BendCurveId, bendCurve);
        WriteSpriteUVRect(renderer, block);
        renderer.SetPropertyBlock(block);
    }

    public static void WriteOutline(
        SpriteRenderer renderer,
        MaterialPropertyBlock block,
        bool enabled,
        Color color,
        float widthPixels)
    {
        if (renderer == null || block == null) return;

        renderer.GetPropertyBlock(block);
        block.SetFloat(OutlineEnabledId, enabled ? 1f : 0f);
        block.SetColor(OutlineColorId, color);
        block.SetFloat(OutlineWidthId, Mathf.Max(0f, widthPixels));
        WriteSpriteUVRect(renderer, block);
        renderer.SetPropertyBlock(block);
    }

    // Clamp outline neighbor samples to this sprite slice (stops bleed into the next frame).
    public static void WriteSpriteUVRect(SpriteRenderer renderer, MaterialPropertyBlock block)
    {
        if (block == null) return;

        Sprite sprite = renderer != null ? renderer.sprite : null;
        if (sprite == null)
        {
            block.SetVector(SpriteUVMinId, new Vector4(0f, 0f, 0f, 0f));
            block.SetVector(SpriteUVMaxId, new Vector4(1f, 1f, 0f, 0f));
            return;
        }

        Vector2[] uvs = sprite.uv;
        float minU = uvs[0].x;
        float maxU = uvs[0].x;
        float minV = uvs[0].y;
        float maxV = uvs[0].y;
        for (int i = 1; i < uvs.Length; i++)
        {
            minU = Mathf.Min(minU, uvs[i].x);
            maxU = Mathf.Max(maxU, uvs[i].x);
            minV = Mathf.Min(minV, uvs[i].y);
            maxV = Mathf.Max(maxV, uvs[i].y);
        }

        // Tiny inset so float error doesn't accept the first texel of the next slice.
        const float eps = 1e-5f;
        block.SetVector(SpriteUVMinId, new Vector4(minU + eps, minV + eps, 0f, 0f));
        block.SetVector(SpriteUVMaxId, new Vector4(maxU - eps, maxV - eps, 0f, 0f));
    }
}
