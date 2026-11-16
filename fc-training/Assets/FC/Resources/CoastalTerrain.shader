Shader "FC/CoastalTerrain"
{
    Properties
    {
        _SkyPanorama ("Painted sky and reflection", 2D) = "white" {}
        _GroveShade ("Tree ground shade", 2D) = "black" {}
        _ShadeProjection ("Shade map origin and scale", Vector) = (0,0,1,1)
        _Sand ("Coastal sand", 2D) = "white" {}
        _Waves ("Wind wave slopes and crests", 2D) = "gray" {}
        _ReflectionTerrain ("Island color and elevation", 2D) = "black" {}
        _ReflectionProjection ("Island origin and scale", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "CoastalUnity.hlsl"
            struct Attributes { float3 positionOS : POSITION; float4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float4 color : COLOR; };
            Varyings Vert(Attributes input)
            {
                Varyings result;
                result.positionWS = TransformObjectToWorld(input.positionOS);
                if (input.color.a * 255.0 < 48.0)
                    result.positionWS.y += coastWaveHeight(result.positionWS.xz,_Time.y);
                result.positionCS = TransformWorldToHClip(result.positionWS);
                result.color = input.color;
                return result;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                return CoastalOutput(coastTerrain(input.positionWS, _WorldSpaceCameraPos, input.color.rgb,
                    input.color.a * 255.0, _Time.y));
            }
            ENDHLSL
        }
    }
}
