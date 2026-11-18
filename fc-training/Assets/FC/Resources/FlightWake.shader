Shader "FC/FlightWake"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct In { float3 position : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Out { float4 position : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            Out Vert(In v)
            {
                Out o;
                o.position = TransformObjectToHClip(v.position);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }
            half4 Frag(Out i) : SV_Target
            {
                float edge = abs(i.uv.y * 2.0 - 1.0);
                float core = 1.0 - smoothstep(.05, .43, edge);
                float halo = 1.0 - smoothstep(.18, 1.0, edge);
                float ageFade = smoothstep(0.0, .25, i.uv.x);
                half3 tint = lerp(i.color.rgb * .82, half3(1, .98, .95), .68 * core);
                #ifndef UNITY_COLORSPACE_GAMMA
                    tint = SRGBToLinear(tint);
                #endif
                return half4(tint, i.color.a * ageFade * (.64 * halo + .34 * core));
            }
            ENDHLSL
        }
    }
}
