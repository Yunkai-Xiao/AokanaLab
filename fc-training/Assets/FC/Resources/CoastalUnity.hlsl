#ifndef FC_COASTAL_UNITY_INCLUDED
#define FC_COASTAL_UNITY_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

TEXTURE2D(_SkyPanorama);
SAMPLER(sampler_SkyPanorama);

TEXTURE2D(_GroveShade);
SAMPLER(sampler_GroveShade);
float4 _ShadeProjection;
TEXTURE2D(_Sand); SAMPLER(sampler_Sand);
TEXTURE2D(_Waves); SAMPLER(sampler_Waves);
TEXTURE2D(_ReflectionTerrain); SAMPLER(sampler_ReflectionTerrain);
float4 _ReflectionProjection;

float4 SampleReflectionTerrain(float2 p)
{
    return SAMPLE_TEXTURE2D_LOD(_ReflectionTerrain,sampler_ReflectionTerrain,(p-_ReflectionProjection.xy)*_ReflectionProjection.zw,0);
}

float3 SampleWaves(float2 uv)
{
    return SAMPLE_TEXTURE2D(_Waves,sampler_Waves,float2(uv.x,1.0-uv.y)).rgb*2.0-1.0;
}

float3 SampleSand(float2 uv)
{
    float3 c = SAMPLE_TEXTURE2D(_Sand,sampler_Sand,float2(uv.x,1.0-uv.y)).rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
        c = LinearToSRGB(c);
    #endif
    return c;
}

float SampleGroveShade(float2 p)
{
    float2 uv = (p - _ShadeProjection.xy) * _ShadeProjection.zw;
    return SAMPLE_TEXTURE2D(_GroveShade, sampler_GroveShade, uv).r;
}

float3 SampleCoastalSky(float2 uv)
{
    float3 sampleColor = SAMPLE_TEXTURE2D(_SkyPanorama, sampler_SkyPanorama, float2(uv.x, 1.0 - uv.y)).rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
        return LinearToSRGB(sampleColor);
    #else
        return sampleColor;
    #endif
}

float4 CoastalOutput(float3 srgb)
{
    #ifndef UNITY_COLORSPACE_GAMMA
        srgb = SRGBToLinear(srgb);
    #endif
    return float4(srgb, 1);
}

#define COAST_ATAN atan2
#define COAST_FWIDTH fwidth
#include "CoastalSwell.hlsl"
#include "CoastalLight.hlsl"
#endif
