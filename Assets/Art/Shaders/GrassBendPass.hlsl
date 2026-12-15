#ifndef GRASS_BEND_PASS_INCLUDED
#define GRASS_BEND_PASS_INCLUDED

#pragma multi_compile_instancing

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// Lit variant (Universal2D pass only): pixels are multiplied by the scene's 2D lights, exactly like
// Sprite-Lit-Default. The UniversalForward fallback pass leaves GRASS_BEND_LIT undefined and stays unlit.
#ifdef GRASS_BEND_LIT
// Not Core2D.hlsl: it declares its own PerDrawSprite instancing buffer, which would clash with ours below.
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/InputData2D.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/SurfaceData2D.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"
#endif

// Kept outside a UnityPerMaterial CBUFFER so per-tuft MaterialPropertyBlock values apply reliably.
float4 _Color;
float _Bend;
float _RootRows;
float _BendCurve;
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
#ifdef GRASS_BEND_LIT
    half2 lightingUV : TEXCOORD1;
#endif
    UNITY_VERTEX_OUTPUT_STEREO
};

Varyings GrassVertex(Attributes input)
{
    Varyings output = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    output.positionCS = TransformObjectToHClip(input.positionOS);
    output.uv = input.uv;
#ifdef GRASS_BEND_LIT
    output.lightingUV = half2(ComputeScreenPos(output.positionCS / output.positionCS.w).xy);
#endif
    output.color = input.color * _Color * _RendererColor;
    return output;
}

float4 GrassFragment(Varyings input) : SV_Target
{
    float2 texel = _MainTex_TexelSize.xy;

    // Which pixel row of THIS sprite is this fragment on? (0 = bottom row.)
    // Uses the sprite's own UV rect, so packed sprite sheets work.
    float rows = max(1.0, round((_SpriteUVMax.y - _SpriteUVMin.y) / texel.y));
    float row = floor((input.uv.y - _SpriteUVMin.y) / texel.y);

    // 0 on the root rows, rising to 1 on the top row.
    float rise = max(1.0, rows - _RootRows);
    float t = saturate((row + 1.0 - _RootRows) / rise);
    t = pow(t, max(0.01, _BendCurve));

    // Whole texels only -> pure integer slide, no interpolation, no blur.
    float shift = round(_Bend * t);

    // Positive bend = row slides right, so read the texture from the left.
    float2 sampleUV = float2(input.uv.x - shift * texel.x, input.uv.y);

    // Outside this sprite's own slice counts as empty (stops bleed from neighbouring sprites on the sheet).
    float inside = (sampleUV.x >= _SpriteUVMin.x && sampleUV.x <= _SpriteUVMax.x) ? 1.0 : 0.0;

    float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, sampleUV) * inside;
    float4 color = tex * input.color;

#ifdef GRASS_BEND_LIT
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
