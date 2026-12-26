Shader "LastLift/Surface" {
 Properties { _MainTex ("Texture", 2D)="white" {} _Color("Tint", Color)=(1,1,1,1) }
 SubShader {
Pass{
 Cull Off ZWrite Off
 Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4 _Color;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(appdata_base i){v2f o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord;return o;}
 float4 frag(v2f i):SV_Target{return tex2D(_MainTex,i.uv)*_Color;}
 ENDCG
}
}
}
