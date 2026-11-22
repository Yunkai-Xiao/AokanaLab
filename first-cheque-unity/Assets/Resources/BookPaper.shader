Shader "FirstCheque/BookPaper" {
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct In { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
   struct Out { float4 pos:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
   Out vert(In v){Out o;o.pos=UnityObjectToClipPos(v.vertex);o.color=v.color;o.uv=v.uv;return o;}
   fixed4 frag(Out i):SV_Target{
    float grain=frac(sin(dot(floor(i.uv*1.4),float2(12.9898,78.233)))*4213.47);
    return fixed4(i.color.rgb*(.983+grain*.026),1);
   }
   ENDCG
  }
 }
}
