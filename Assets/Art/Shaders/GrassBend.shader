// Pixel-perfect grass bend: every row of the sprite slides sideways by a WHOLE texel (no rotation,
// no resampling, no blur). Bottom _RootRows rows stay fixed; the shift grows row by row up to _Bend at the tip.
// _Bend (texels, +right / -left) is written per tuft by LongGrassFeel through a MaterialPropertyBlock.
// Lit by the scene's 2D lights like Sprite-Lit-Default. Does NOT support SpriteRenderer Flip.
Shader "Custom/GrassBend"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _RootRows ("Root Rows (fixed, px)", Float) = 3
        _BendCurve ("Bend Curve (1 = straight, >1 = tip moves most)", Float) = 1
        [HideInInspector] _Bend ("Bend (px at tip)", Float) = 0
        [HideInInspector] _SpriteUVMin ("Sprite UV Min", Vector) = (0, 0, 0, 0)
        [HideInInspector] _SpriteUVMax ("Sprite UV Max", Vector) = (1, 1, 0, 0)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [HideInInspector] _AlphaTex ("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            Name "GrassBend"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex GrassVertex
            #pragma fragment GrassFragment

            // Lit: shaded by the scene's 2D lights (Global Light 2D, torches).
            #define GRASS_BEND_LIT 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "GrassBendPass.hlsl"
            ENDHLSL
        }

        // Some URP setups draw sprites without Universal2D — keep an unlit forward pass too.
        Pass
        {
            Name "GrassBendForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex GrassVertex
            #pragma fragment GrassFragment
            #include "GrassBendPass.hlsl"
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}
