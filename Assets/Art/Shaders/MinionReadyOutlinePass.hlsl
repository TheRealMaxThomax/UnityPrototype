#ifndef MINION_READY_OUTLINE_PASS_INCLUDED
#define MINION_READY_OUTLINE_PASS_INCLUDED

#pragma multi_compile_instancing

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float4 _Color;
float4 _OutlineColor;
float _OutlineWidth;
float _OutlineEnabled;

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
    UNITY_VERTEX_OUTPUT_STEREO
};

Varyings UnlitVertex(Attributes input)
{
    Varyings output = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    output.positionCS = TransformObjectToHClip(input.positionOS);
    output.uv = input.uv;
    output.color = input.color * _Color * _RendererColor;
    return output;
}

float SampleAlpha(float2 uv)
{
    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).a;
}

float4 UnlitFragment(Varyings input) : SV_Target
{
    float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
    float4 color = tex * input.color;

    // Props kept outside UnityPerMaterial CBUFFER so MaterialPropertyBlock toggles reliably.
    if (_OutlineEnabled > 0.5 && color.a < 0.1)
    {
        float2 px = _MainTex_TexelSize.xy * max(0.0, _OutlineWidth);
        float outlineAlpha = 0.0;
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( px.x,  0)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2(-px.x,  0)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( 0,  px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( 0, -px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( px.x,  px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2(-px.x,  px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2( px.x, -px.y)));
        outlineAlpha = max(outlineAlpha, SampleAlpha(input.uv + float2(-px.x, -px.y)));

        if (outlineAlpha > 0.1)
        {
            float4 outline = _OutlineColor;
            outline.a *= outlineAlpha;
            outline.rgb *= outline.a;
            return outline;
        }
    }

    color.rgb *= color.a;
    return color;
}

#endif
