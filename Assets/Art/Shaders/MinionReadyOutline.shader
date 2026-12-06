Shader "Custom/MinionReadyOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1, 0.55, 0.15, 1)
        _OutlineWidth ("Outline Width (px)", Float) = 1
        [HideInInspector] _OutlineEnabled ("Outline Enabled", Float) = 0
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
            Name "MinionReadyOutline"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex UnlitVertex
            #pragma fragment UnlitFragment

            // Lit: body is shaded by the scene's 2D lights (Global Light 2D, torches).
            #define MINION_OUTLINE_LIT 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "MinionReadyOutlinePass.hlsl"
            ENDHLSL
        }

        // Some URP setups draw sprites without Universal2D — keep a forward pass too.
        Pass
        {
            Name "MinionReadyOutlineForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex UnlitVertex
            #pragma fragment UnlitFragment
            #include "MinionReadyOutlinePass.hlsl"
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}
