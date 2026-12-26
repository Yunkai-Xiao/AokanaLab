Shader "LastLift/Cloth" {
Properties { _Echo ("Trace",Float)=0 }
SubShader{
Tags { "Queue"="Geometry" }
Pass {
 Cull Off
 ZWrite On
 Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct In {float4 pos:POSITION;float3 normal:NORMAL;float4 col:COLOR;};
 struct Out {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float4 col:COLOR;float3 world:TEXCOORD1;};
 float _Echo;
 Out vert(In input){
    Out o;o.pos=UnityObjectToClipPos(input.pos);
    o.normal=UnityObjectToWorldNormal(input.normal);
    o.col=input.col;o.world=mul(unity_ObjectToWorld,input.pos).xyz;return o;
 }
 float4 frag(Out i):SV_Target{
    float3 n=normalize(i.normal);
    float3 v=float3(0,.48,-.877);
    float rim=pow(1-saturate(abs(dot(n,v))),2.4);
    float3 gold=normalize(float3(-i.world.x*.31,1,1.4));
    float light=saturate(dot(n,gold));
    float front=saturate(dot(n,normalize(float3(.32,1,-.64))));
    float side=saturate(dot(n,normalize(float3(-1,.5,-.26))));
    float3 col=i.col.rgb*(float3(.42,.45,.52)+float3(.71,.66,.56)*front+.28*side);
    col+=float3(1,.63,.29)*(light*.24+rim*.9*light)+rim*float3(.12,.35,.54)*side;
    col+=pow(saturate(dot(normalize(gold+v),n)),20)*float3(.31,.20,.12);
    if(_Echo>.1){
        float scan=step(.56,frac((i.world.y+_Time.y*.08)*38));
        float3 tint=_Echo>1.5?float3(1,.57,.16):float3(.12,.79,1);
        return float4(tint*(.48+front*.31+rim*.64+scan*.16),.18+.26*rim+.08*scan);
    }
    return float4(col,1);
 }
 ENDCG
}
}
}
