Shader "FC/CoastColor"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _VertexColor ("Use vertex color", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _VertexColor;
            CBUFFER_END
            struct Attributes { float3 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.color = lerp(half4(1, 1, 1, 1), input.color, _VertexColor);
                #ifndef UNITY_COLORSPACE_GAMMA
                    output.color.rgb = SRGBToLinear(output.color.rgb);
                #endif
                return output;
            }
            half4 Frag(Varyings input) : SV_Target { return input.color * _Tint; }
            ENDHLSL
        }
    }
}
