#ifndef MINION_READY_OUTLINE_PASS_INCLUDED
#define MINION_READY_OUTLINE_PASS_INCLUDED

#pragma multi_compile_instancing

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// Lit variant (Universal2D pass only): body pixels are multiplied by the scene's 2D lights
// (Global Light, torches...) exactly like Sprite-Lit-Default. Outline pixels stay a flat colour.
// The UniversalForward fallback pass leaves MINION_OUTLINE_LIT undefined and stays unlit.
#ifdef MINION_OUTLINE_LIT
// Not Core2D.hlsl: it declares its own PerDrawSprite instancing buffer, which would clash with ours below.
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/InputData2D.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/SurfaceData2D.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"
#endif

float4 _Color;
float4 _OutlineColor;
float _OutlineWidth;
float _OutlineEnabled;
float4 _SpriteUVMin;
float4 _SpriteUVMax;

TEXTURE2D(_MainTex);
SAMPLER(sampler_MainTex);
float4 _MainTex_TexelSize;

#ifdef UNITY_INSTANCING_ENABLED
    UNITY_INSTANCING_BUFFER_START(PerDrawSprite)
        UNITY_DEFINE_INSTANCED_PROP(float4, _RendererColor)
    UNITY_INSTANCING_BUFFER_END(PerDrawSprite)
    #define _RendererColor UNITY_ACCESS_INSTANCED_PROP(PerDrawSprite, _RendererColor)
#else
    float4 _RendererColor;
#endif

struct Attributes
{
    float3 positionOS : POSITION;
    float4 color : COLOR;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float4 color : COLOR;
    float2 uv : TEXCOORD0;
#ifdef MINION_OUTLINE_LIT
    half2 lightingUV : TEXCOORD1;
#endif
    UNITY_VERTEX_OUTPUT_STEREO
};

Varyings UnlitVertex(Attributes input)
{
    Varyings output = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    output.positionCS = TransformObjectToHClip(input.positionOS);
    output.uv = input.uv;
#ifdef MINION_OUTLINE_LIT
    output.lightingUV = half2(ComputeScreenPos(output.positionCS / output.positionCS.w).xy);
#endif
    output.color = input.color * _Color * _RendererColor;
    return output;
}

float SampleAlpha(float2 uv)
{
    // Ignore neighbors outside this sprite's UV rect (packed sheet bleed).
    if (uv.x < _SpriteUVMin.x || uv.x > _SpriteUVMax.x ||
        uv.y < _SpriteUVMin.y || uv.y > _SpriteUVMax.y)
    {
        return 0.0;
    }

    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).a;
}

float4 UnlitFragment(Varyings input) : SV_Target
{
    float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
    float4 color = tex * input.color;

    // Props kept outside UnityPerMaterial CBUFFER so MaterialPropertyBlock toggles reliably.
    if (_OutlineEnabled > 0.5 && color.a < 0.1)
    {
        // Cardinal-only (no diagonals) — avoids 1px "raised" bumps on noses/corners.
        float2 px = _MainTex_TexelSize.xy * max(0.0, _OutlineWidth);
        float outlineAlpha = 0.0;
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( px.x,  0)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2(-px.x,  0)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( 0,  px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( 0, -px.y)));

        if (outlineAlpha > 0.1)
        {
            float4 outline = _OutlineColor;
            outline.a *= outlineAlpha;
            outline.rgb *= outline.a;
            return outline;
        }
    }

#ifdef MINION_OUTLINE_LIT
    SurfaceData2D surfaceData;
    InputData2D inputData;
    InitializeSurfaceData(color.rgb, color.a, surfaceData);
    InitializeInputData(input.uv, input.lightingUV, inputData);
    color = CombinedShapeLightShared(surfaceData, inputData);
#endif

    color.rgb *= color.a;
    return color;
}

#endif
