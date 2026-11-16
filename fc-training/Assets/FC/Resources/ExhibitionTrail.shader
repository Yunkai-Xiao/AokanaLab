Shader "FC/ExhibitionTrail"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct In { float3 p: POSITION; half4 color: COLOR; };
            struct Out { float4 p: SV_POSITION; half4 color: COLOR; };
            Out Vert(In i)
            {
                Out o;
                o.p = TransformObjectToHClip(i.p);
                o.color = i.color;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.color.rgb = SRGBToLinear(o.color.rgb);
                #endif
                return o;
            }
            half4 Frag(Out i): SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
