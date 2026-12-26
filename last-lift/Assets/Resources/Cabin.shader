Shader "LastLift/Cabin" {
 Properties {
    _MainTex("Lobby", 2D)="white" {}
    _Part("Surface", Float)=0
    _Open("Opening", Float)=0
 }
 SubShader {
 Pass {
    Cull Off ZWrite On
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
    sampler2D _MainTex;
    float _Part,_Open;
    struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 p:TEXCOORD1;};
    v2f vert(appdata_base v){
        v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;
        o.p=mul(unity_ObjectToWorld,v.vertex).xyz;return o;
    }
    float glow(float t,float r){return exp(-abs(t)*r);}
    float strip(float d,float size){
        float aa=max(.0004,fwidth(d)*.6);
        return 1.-smoothstep(size-aa,size+aa,abs(d));
    }
    float3 wall(float2 uv,float3 p,float side){
        float3 brass=float3(1,.72,.35);
        float edge=min(uv.x,1.-uv.x);
        float rail=p.y-1.01;
        float2 walnut=float2(lerp(.386,.614,uv.x),lerp(.588,.773,uv.y));
        // Slide the original wood grain vertically to keep the handrail level across walls.
        walnut.y=.648+rail*(side>.5?.085:.081);
        float3 col=tex2D(_MainTex,walnut).rgb;
        col*=.69+.31*smoothstep(0.,.18,edge);
        col*=.59+.37*saturate(uv.y)+.15*glow(rail,3.);
        col=lerp(col,float3(.065,.07,.074),1.-smoothstep(.08,.105,p.y));
        col+=brass*(.5*strip(p.y-.115,.013)+.35*glow(p.y-.14,12.));
        col+=brass*(.45*glow(rail,18.)+.4*strip(rail-.02,.012));
        col+=brass*(.8*glow(edge-.033,65.)+.45*strip(edge-.033,.005));
        col+=float3(.99,.69,.31)*glow(1.-uv.y,14.);
        if(side>.5){
            col*=.79;
            float lamp=glow(frac(uv.x*3+.05)-.5,10.);
            col+=float3(.94,.61,.32)*lamp*smoothstep(.38,1.,uv.y);
        }
        return col;
    }
    float3 floorTile(float2 uv,float3 p){
        float3 amber=float3(1.,.63,.22);
        float2 inset=min(uv,1.-uv)*float2(6.,4.65);
        float edge=min(inset.x,inset.y);
        float3 stone=tex2D(_MainTex,float2(.115+uv.x*.764,.011+uv.y*.36)).rgb;
        float3 col=float3(.088,.113,.138)+stone*float3(.33,.32,.31);
        float2 tiled=abs(frac(uv*float2(6.,5.)+.5)-.5);
        float seam=min(tiled.x,tiled.y);
        col*=1.-.37*strip(seam,.008);
        col+=amber*(glow(inset.x,2.6)*.44+glow(inset.y,3.)*.32);
        col+=amber*(strip(edge-.24,.022)*.78+strip(edge-.32,.008)*.53);
        col+=float3(1,.89,.55)*strip(edge-.054,.035);
        col+=amber*(.28*glow(abs(p.x)-1.81,4.)+.19*glow(p.x,1.7))*smoothstep(-.3,4.65,p.z);
        for(int i=0;i<4;i++){
            float z=p.z-.78-i*.94;
            float lane=abs(p.x)-2.36;
            float chevron=strip(z+.58*abs(lane),.045)*step(abs(lane),.19);
            col+=float3(.96,.83,.5)*(chevron*.95+glow(z,8.)*glow(lane,8.)*.25);
        }
        float2 q=p.xz-float2(0,3.99);
        float diamond=abs(q.x)+abs(q.y);
        col+=amber*(strip(diamond-.41,.025)*.97+strip(diamond-.32,.008)*.6+.46*glow(diamond,2.));
        return col;
    }
    float4 frag(v2f i):SV_Target{
        float2 uv=i.uv;float3 p=i.p;
        if(_Part<.5)return float4(floorTile(uv,p),1.);
        if(_Part<2.5)return float4(wall(uv,p,step(1.5,_Part)),1.);
        if(_Part<3.5){
            float2 at=float2(.325+uv.x*.35,.841+uv.y*.092);
            return tex2D(_MainTex,at);
        }
        float3 metal=tex2D(_MainTex,uv).rgb;
        return float4(metal,1.);
    }
    ENDCG
 }
 }
}
