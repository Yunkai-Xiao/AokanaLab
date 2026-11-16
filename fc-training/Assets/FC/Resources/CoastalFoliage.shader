Shader "FC/CoastalFoliage"
{
    Properties { _MainTex ("Canopy atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct In { float3 root: POSITION; float2 uv: TEXCOORD0; float2 offset: TEXCOORD1; };
            struct Out { float4 positionCS: SV_POSITION; float2 uv: TEXCOORD0; float haze: TEXCOORD1; };
            Out Vert(In input)
            {
                Out o;
                float3 root = TransformObjectToWorld(input.root);
                float3 eye = normalize(_WorldSpaceCameraPos - root + float3(0,0,.00001));
                float3 right = cross(eye, float3(0,1,0));
                right = dot(right,right) < .0001 ? float3(1,0,0) : normalize(right);
                float3 up = normalize(cross(right, eye));
                o.positionCS = TransformWorldToHClip(root + right * input.offset.x + up * input.offset.y);
                o.uv = input.uv;
                o.haze = .64 * saturate((distance(root, _WorldSpaceCameraPos) - 110) / 890);
                return o;
            }
            half4 Frag(Out i): SV_Target
            {
                half4 leaf = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                clip(leaf.a - .90);
                if (min(leaf.r, leaf.g) - leaf.b < .04 && leaf.r > .64) discard;
                return half4(lerp(leaf.rgb, half3(.48,.65,.72), i.haze), 1);
            }
            ENDHLSL
        }
    }
}
