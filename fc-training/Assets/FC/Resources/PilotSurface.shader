Shader "FC/PilotSurface"
{
    Properties
    {
        _MainTex ("Facial feature atlas", 2D) = "white" {}
        _HairTex ("Hair paint", 2D) = "white" {}
        _CrownTex ("Frontal hair painting", 2D) = "white" {}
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
            #include "PilotFace.hlsl"
            #include "PilotRig.hlsl"
            #include "PilotFabric.hlsl"
            #include "PilotHair.hlsl"
            float4 _Body, _Flow, _Propulsion, _Dynamics, _Turn;
            float _Pilot;
            TEXTURE2D(_HairTex);
            SAMPLER(sampler_HairTex);
            TEXTURE2D(_CrownTex); SAMPLER(sampler_CrownTex);
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct In { float3 p: POSITION; float4 color: COLOR; float2 uv: TEXCOORD0; float3 normal: NORMAL; };
            struct Out { float4 p: SV_POSITION; half3 color: COLOR; float3 local: TEXCOORD0; float tag: TEXCOORD1; float2 hairUV: TEXCOORD2; float3 normal: TEXCOORD3; float sun: TEXCOORD4; float facing: TEXCOORD5; };
            Out Vert(In i)
            {
                float tag = round(i.color.a * 255);
                Out o;
                float3 posedNormal = i.normal;
                float3 p = pilotAnimate(i.p, posedNormal, tag, _Body, _Flow, _Propulsion, _Dynamics, _Turn, _Pilot);
                o.p = TransformObjectToHClip(p);
                o.hairUV = i.uv;
                o.normal = i.normal;
                float3 worldNormal = TransformObjectToWorldNormal(posedNormal);
                o.sun = dot(worldNormal,float3(-.48,.79,.38));
                o.facing = dot(worldNormal, normalize(_WorldSpaceCameraPos - TransformObjectToWorld(p)));
                o.color = i.color.rgb;
                o.tag = tag;
                o.local = i.p;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.color = SRGBToLinear(o.color);
                #endif
                return o;
            }
            half4 Frag(Out i): SV_Target
            {
                int index = (int)round(i.tag) - 100;
                if (index >= 0 && index < 4)
                {
                    float2 uv = pilotFaceUV(i.local, index);
                    float blink = pilotBlink(_Flow.z, index);
                    half3 face = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,float2(uv.x,1-uv.y)).rgb;
                    float3 mouth = pilotMouthSample(uv,index,_Flow.w);
                    if (mouth.z > 0.0)
                        face = lerp(face,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,float2(mouth.x,1-mouth.y)).rgb,mouth.z);
                    #ifndef UNITY_COLORSPACE_GAMMA
                        i.color = SRGBToLinear(pilotSkin(LinearToSRGB(i.color), eyelidPaint(LinearToSRGB(face),uv,index,blink), i.local, normalize(i.normal), i.sun, i.facing, blink, i.hairUV.y, index));
                    #else
                        i.color = pilotSkin(i.color, eyelidPaint(face,uv,index,blink), i.local, normalize(i.normal), i.sun, i.facing, blink, i.hairUV.y, index);
                    #endif
                }
                else if (round(i.tag) == 31)
                {
                    i.color = pilotNeck(i.local, i.sun);
                    #ifndef UNITY_COLORSPACE_GAMMA
                        i.color = SRGBToLinear(i.color);
                    #endif
                }
                else if (i.hairUV.x > .001)
                {
                    float2 atlas = crownPaintUV(i.local, _Pilot);
                    float3 crown = SAMPLE_TEXTURE2D(_CrownTex,sampler_CrownTex,float2(atlas.x,1-atlas.y)).rgb;
                    float3 paint = SAMPLE_TEXTURE2D(_HairTex,sampler_HairTex,float2(i.hairUV.x,1 - i.hairUV.y)).rgb;
                    #ifndef UNITY_COLORSPACE_GAMMA
                        i.color = SRGBToLinear(pilotHair(LinearToSRGB(i.color), LinearToSRGB(paint), i.hairUV, i.sun, _Pilot, LinearToSRGB(crown), i.local));
                    #else
                        i.color = pilotHair(i.color, paint, i.hairUV, i.sun, _Pilot, crown, i.local);
                    #endif
                }
                else if (i.tag < 100 || i.tag > 220)
                {
                    #ifndef UNITY_COLORSPACE_GAMMA
                        i.color = SRGBToLinear(pilotUniform(LinearToSRGB(i.color),i.local,normalize(i.normal),round(i.tag),i.sun,_Pilot));
                    #else
                        i.color = pilotUniform(i.color,i.local,normalize(i.normal),round(i.tag),i.sun,_Pilot);
                    #endif
                }
                return half4(i.color,1);
            }
            ENDHLSL
        }
    }
}
