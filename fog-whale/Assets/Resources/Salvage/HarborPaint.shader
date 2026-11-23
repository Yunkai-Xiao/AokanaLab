Shader "FogWhale/Harbor Paint" {
    Properties { _Unlit ("Flat ink", Float) = 0 }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Unlit;
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; };
            struct Pixel { float4 position:SV_POSITION; float4 tint:COLOR; float3 local:TEXCOORD0; };
            Pixel vert(Input v) {
                Pixel o;
                o.position = UnityObjectToClipPos(v.vertex);
                float3 n = UnityObjectToWorldNormal(v.normal);
                float sun = dot(n, normalize(float3(-0.46,0.79,-0.39)));
                float rim = saturate(dot(n, normalize(float3(0.5,0.38,0.63))));
                float3 shaded = v.color.rgb * (0.80 + 0.18 * sun + 0.035 * rim);
                shaded += float3(.037,.021,.005) * saturate(sun) + float3(.002,.013,.018) * saturate(-sun);
                o.tint = float4(lerp(shaded,v.color.rgb,_Unlit),1);
                o.local = v.vertex.xyz;
                return o;
            }
            fixed4 frag(Pixel i) : SV_Target {
                float3 rgb = i.tint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                rgb = GammaToLinearSpace(rgb);
                #endif
                return fixed4(rgb,1);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Color"
}
