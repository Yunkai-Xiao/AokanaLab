Shader "FirstCheque/FilmInk" {
 SubShader { Tags {"Queue"="Background" "RenderType"="Transparent"}
  Pass { Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Input {float4 vertex:POSITION; float4 color:COLOR;};
   struct Output {float4 pos:SV_POSITION; float4 color:COLOR;};
   Output vert(Input v){Output o;o.pos=UnityObjectToClipPos(v.vertex);o.color=v.color;return o;}
   fixed4 frag(Output i):SV_Target{return i.color;}
   ENDCG
  }
 }
}
