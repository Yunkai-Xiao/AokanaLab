Shader "FC/PointField"
{
    Properties
    {
        _Phase ("Lifetime fraction", Float) = 0
        _Back ("Back touch", Float) = 0
        _FieldTint ("Field tint", Vector) = (1,1,1,1)
        _PoleAxis ("Projected pole", Vector) = (0,1,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "PointField.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Phase, _Back;
                float4 _FieldTint, _PoleAxis;
            CBUFFER_END
            struct In { float3 p: POSITION; float2 uv: TEXCOORD0; };
            struct Out { float4 p: SV_POSITION; float2 uv: TEXCOORD0; };
            Out Vert(In i) { Out o; o.p = TransformObjectToHClip(i.p); o.uv = i.uv; return o; }
            half4 Frag(Out i): SV_Target
            {
                half4 field = pointField(i.uv, _Phase, _Back, _FieldTint.rgb, _PoleAxis.xy);
                #ifndef UNITY_COLORSPACE_GAMMA
                    field.rgb = SRGBToLinear(field.rgb);
                #endif
                return field;
            }
            ENDHLSL
        }
    }
}
