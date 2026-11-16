Shader "FC/CoastalDaylight"
{
    Properties { _SkyPanorama ("Painted sky", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "CoastalUnity.hlsl"
            struct Attributes { float3 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings result;
                result.positionCS = TransformObjectToHClip(input.positionOS);
                result.direction = input.positionOS;
                return result;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                return CoastalOutput(coastSky(input.direction, _Time.y));
            }
            ENDHLSL
        }
    }
}
