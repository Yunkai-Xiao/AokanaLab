using System;
using UnityEngine;

public sealed partial class SalvageTable
{
    ReefTow tow;
    Texture2D towSeascape,towMotor,towFishing;
    int towHeading=-1,towFocus=0,towLastHeading=-1,towLastBoat=-1;
    bool towGiveUp;
    float towMovedAt=-10;
    TowPosition towPrevious;
    string towMessage="";
    const float TowX=48,TowY=113,TowW=1015,TowH=560;

    void StartTow(int seed,bool equipped)
    {
        tow=new ReefTow(seed,equipped);towHeading=-1;towGiveUp=false;towLastHeading=towLastBoat=-1;
        towMovedAt=-10;towFocus=0;towPrevious=tow.State;
        towMessage="把蓝色渔船拖进红白泊位。";
        if(towSeascape!=null)Destroy(towSeascape);
        towSeascape=TowEngraver.Chart(tow);
        if(towMotor==null){towMotor=TowEngraver.Boat(true);towFishing=TowEngraver.Boat(false);}
    }

    static Vector2 TowPoint(int cell)=>new Vector2(TowX+(cell%ReefTow.Width+.5f)*TowW/ReefTow.Width,TowY+(cell/ReefTow.Width+.5f)*TowH/ReefTow.Height);
    static string TowGrid(int cell)=>((char)('A'+cell%ReefTow.Width)).ToString()+(1+cell/ReefTow.Width);
    static int TowPointerCell(Vector2 p){
        var rect=R(TowX,TowY,TowW,TowH);
        if(!rect.Contains(p))return -1;
        return (int)((p.y-TowY)/TowH*ReefTow.Height)*ReefTow.Width+(int)((p.x-TowX)/TowW*ReefTow.Width);
    }
    static float TowAngle(int from,int to)
    {
        var d=TowPoint(to)-TowPoint(from);return Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg;
    }
    void TowAim(int cell)
    {
        if(tow.Won||tow.Lost||!tow.CanHelm(tow.State,cell))return;
        towHeading=cell;towFocus=0;towGiveUp=false;
        if(!tow.Preview(tow.State,cell,TowLine.Long).Allowed)towFocus=1;
    }
    void TowApply(int mode)
    {
        if(towHeading<0||tow.Won||tow.Lost)return;
        var start=tow.State;var o=tow.Move(towHeading,(TowLine)mode);
        if(!o.Allowed){towMessage=o.Note;return;}
        towPrevious=start;towMovedAt=Time.unscaledTime;
        if(start.Tug!=o.End.Tug)towLastHeading=(int)TowAngle(start.Tug,o.End.Tug);
        if(start.Boat!=o.End.Boat)towLastBoat=(int)TowAngle(start.Boat,o.End.Boat);
        towMessage=o.Note;
        if(o.Strike)Chime(splash);else if(o.Recovered||tow.Won)Chime(till);else Chime(winch);
        towHeading=-1;towFocus=0;
    }
    void TowUndo()
    {
        towHeading=-1;towGiveUp=false;
        if(tow.Undo()){towPrevious=tow.State;towMovedAt=-10;towLastHeading=towLastBoat=-1;towMessage="两船已回到上一步。";}
    }
    void TowFinish(bool success)
    {
        int pay=success?tow.Pay:0;
        string summary=success?tow.ChartName+"救援完成，渔船平安进港。"+(tow.State.Buoy?"途中还回收了航标灯。":""):
            tow.Lost?"缆绳擦伤了船壳，港口接手救援。":"船员向岸站移交了救援。";
        towGiveUp=false;towHeading=-1;
        if(towSeascape!=null){Destroy(towSeascape);towSeascape=null;}
        CompleteJob(success,pay,summary);
    }
    bool TowButton(Rect r,string text,bool strong=false,bool enabled=true)
    {
        bool hot=r.Contains(pointer)&&enabled;
        Block(r,!enabled?C("#58706A"):strong?(hot?Pale:Brass):(hot?Jade:SeaInk));
        Frame(r,strong?Brass:Fade(Cream,.65f));
        Type(r,text,19,strong&&enabled?Night:Cream,true,TextAnchor.MiddleCenter);
        return enabled&&Hit(r);
    }
    void DrawTow()
    {
        if(tow==null)return;
        var state=tow.State;
        Block(R(0,0,W,H),Night);
        Type(R(43,13,665,65),"牵引搁浅渔船",43,Cream,true);
        Type(R(736,19,648,49),tow.ChartName+"   /   港口领航图",25,Brass,true,TextAnchor.MiddleRight);
        Stroke(44,85,1396,85,Fade(Cream,.55f),1);
        Block(R(TowX-5,TowY-5,TowW+10,TowH+10),C("#A77E51"));
        GUI.color=Color.white;GUI.DrawTexture(R(TowX,TowY,TowW,TowH),towSeascape);
        TowLandmarks();
        int under=TowPointerCell(pointer);
        bool live=!tow.Won&&!tow.Lost&&!towGiveUp;
        for(int i=0;i<ReefTow.Width*ReefTow.Height;i++){
            if(!live || !tow.CanHelm(state,i))continue;
            var p=TowPoint(i);bool stays=i==state.Tug,active=i==towHeading;
            if(!stays){
                Ring(p,active?22:15,active?Copper:under==i?Ink:Fade(Ink,.55f),active?3:1.7f,18);
                if(!active){Stroke(p.x-4,p.y,p.x+4,p.y,SeaInk);Stroke(p.x,p.y-4,p.x,p.y+4,SeaInk);}
            }
        }
        TowDrawRoute();
        var legend=R(1088,109,310,566);Block(legend,Cream);Block(R(1088,109,310,6),Brass);
        Type(R(1112,130,252,52),tow.Won?"救援完成":tow.Lost?"岸站接手":"拖缆记录",32,Ink,true);
        Type(R(1113,185,252,38),"航步  "+tow.Steps+"     船壳  "+state.Hull+" / 2",19,SeaInk);
        Stroke(1113,236,1372,236,Rule);
        if(tow.Won||tow.Lost){
            Type(R(1113,250,260,112),tow.Won?"渔船已经进港。":"船壳已经受损，港口派出了接应船。",23,Ink,true,TextAnchor.UpperLeft,true);
            Type(R(1113,396,260,86),tow.Won?"救援费 10 币"+(state.Buoy?"\n航标灯 +5 币":"")+(state.Hull==2?"\n完好交船 +2 币":""):"可以撤一步，再试另一条航线。",18,SeaInk,false,TextAnchor.UpperLeft,true);
            if(TowButton(R(1111,502,262,60),tow.Won?"回港领款  "+tow.Pay+" 币":"移交岸站",true)){TowFinish(tow.Won);return;}
        } else {
            Type(R(1113,249,256,51),towHeading<0?"船长 · 选舵位":"缆手 · 选绳长",25,Copper,true);
            string briefing=towHeading<0?"点拖船旁的圆圈。拖船可过浅滩，渔船只走深水。":"放缆可留两格余量。收缆会提早拉动渔船。";
            Type(R(1113,312,256,88),briefing,21,Ink,false,TextAnchor.UpperLeft,true);
            Stroke(1114,411,1370,411,Rule);
            Type(R(1113,424,251,39),"港口泊位    "+TowGrid(tow.Port),19,SeaInk,true);
            Type(R(1113,472,256,71),state.Buoy?"航标灯已回收  +5 币":"任选   拖船经过 "+TowGrid(tow.Marker)+"\n领回航标灯  +5 币",17,SeaInk,false,TextAnchor.UpperLeft,true);
            Type(R(1113,556,252,57),"箭头只推刚进入的渔船。\n稳缆钩可以抵消横流。",16,SeaInk,false,TextAnchor.UpperLeft,true);
        }
        if(TowButton(R(1112,616,125,40),"撤一步",false,tow.Steps>0)){TowUndo();return;}
        if(TowButton(R(1249,616,126,40),towGiveUp?"继续救援":"移交救援",false,!tow.Won&&!tow.Lost)){towGiveUp=!towGiveUp;towHeading=-1;return;}
        if(towGiveUp){
            Type(R(53,700,670,69),"把这单交还岸站？本次没有救援费。",25,Cream,true);
            if(TowButton(R(816,702,263,61),"确认移交",true)){TowFinish(false);return;}
            if(TowButton(R(1095,702,278,61),"继续救援"))towGiveUp=false;
        }
        else if(!tow.Won&&!tow.Lost&&towHeading>=0){
            string[] actions={"1  放缆","2  收缆","3  稳缆钩 ×"+state.Brakes};
            for(int i=0;i<3;i++){
                var o=tow.Preview(state,towHeading,(TowLine)i);var r=R(49+i*291,703,271,60);
                if(r.Contains(pointer)&&o.Allowed)towFocus=i;
                if(TowButton(r,actions[i],i==towFocus,o.Allowed)){TowApply(i);return;}
            }
            if(TowButton(R(937,704,180,57),"改舵位")){towHeading=-1;return;}
            var forecast=tow.Preview(state,towHeading,(TowLine)towFocus);
            Type(R(51,767,1317,37),"推演   "+forecast.Note,18,forecast.Strike?Brass:Cream);
        }else{
            Type(R(49,697,1055,45),towMessage,23,Cream,true);
            if(live)Type(R(51,748,1294,41),"点圆圈或按方向键定舵   ·   缆手按 1 / 2 / 3 选绳   ·   空格停船收缆   ·   Z 撤一步",17,Fade(Cream,.78f));
        }
        if(live && under>=0 && Event.current.type==EventType.MouseUp && Event.current.button==0 && tow.CanHelm(state,under)){
            Event.current.Use();TowAim(under);return;
        }
        var e=Event.current;if(e.type!=EventType.KeyDown)return;
        if(e.keyCode==KeyCode.Z){e.Use();TowUndo();return;}
        if(!live)return;
        switch(e.keyCode){
            case KeyCode.LeftArrow:TowAim(ReefTow.Delta(state.Tug,-1,0));break;
            case KeyCode.RightArrow:TowAim(ReefTow.Delta(state.Tug,1,0));break;
            case KeyCode.UpArrow:TowAim(ReefTow.Delta(state.Tug,0,-1));break;
            case KeyCode.DownArrow:TowAim(ReefTow.Delta(state.Tug,0,1));break;
            case KeyCode.Space:TowAim(state.Tug);break;
            case KeyCode.Alpha1:TowApply(0);break;case KeyCode.Alpha2:TowApply(1);break;case KeyCode.Alpha3:TowApply(2);break;
            case KeyCode.Escape:towHeading=-1;break;
            default:return;
        }e.Use();
    }

    void TowLandmarks()
    {
        var port=TowPoint(tow.Port);
        Type(R(port.x-66,port.y+29,132,26),"渔船泊位",16,Copper,true,TextAnchor.MiddleCenter);
        var marker=TowPoint(tow.Marker);
        if(!tow.State.Buoy){
            Ring(marker,10,Brass,4,16);Block(R(marker.x-3,marker.y-19,6,11),Copper);
            Type(R(marker.x-53,marker.y+15,106,24),"航标灯",15,Night,true,TextAnchor.MiddleCenter);
        }
        for(int col=0;col<ReefTow.Width;col++)
            Type(R(TowX+col*TowW/7+7,TowY+3,21,24),((char)('A'+col)).ToString(),12,Fade(Ink,.65f));
        for(int row=0;row<ReefTow.Height;row++)
            Type(R(TowX+6,TowY+row*TowH/5+22,17,19),(row+1).ToString(),12,Fade(Ink,.65f));
        for(int cell=0;cell<ReefTow.Width*ReefTow.Height;cell++)
            if(tow.Tile(cell)==':'){
                var p=TowPoint(cell);Type(R(p.x-35,p.y+15,70,22),"浅滩",14,SeaInk,true,TextAnchor.MiddleCenter);
            }
    }
    void TowDrawRoute()
    {
        var s=tow.State;float anim=Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-towMovedAt)/.35f));
        Vector2 tug=Vector2.Lerp(TowPoint(towPrevious.Tug),TowPoint(s.Tug),anim);
        Vector2 boat=Vector2.Lerp(TowPoint(towPrevious.Boat),TowPoint(s.Boat),anim);
        if(towHeading>=0){
            var t=TowPoint(towHeading);Stroke(tug.x,tug.y,t.x,t.y,Fade(Cream,.85f),4);
            var o=tow.Preview(s,towHeading,(TowLine)towFocus);
            if(o.Allowed){
                Vector2 b=TowPoint(o.End.Boat);
                if(o.End.Boat!=s.Boat){Stroke(boat.x,boat.y,b.x,b.y,Fade(Brass,.9f),4);Ring(b,26,Copper,3,18);}
                if(o.Strike){Ring(t,27,Copper,3,16);}
            }
        }
        Vector2 m=(tug+boat)*.5f+Vector2.down*(ReefTow.Distance(s.Tug,s.Boat)<2?13:3);
        for(int i=0;i<2;i++){
            Color c=i==0?Ink:CordColour();float w=i==0?6:2.5f;
            Stroke(tug.x,tug.y,m.x,m.y,c,w);Stroke(m.x,m.y,boat.x,boat.y,c,w);
        }
        TowSprite(boat,towFishing,towLastBoat==-1?TowAngle(s.Boat,s.Tug):towLastBoat,87);
        TowSprite(tug,towMotor,towLastHeading==-1?TowAngle(s.Boat,s.Tug):towLastHeading,96);
        if(towHeading==s.Tug)Ring(tug,43,Brass,2,24);
    }
    static Color CordColour()=>C("#EDCF84");
    void TowSprite(Vector2 p,Texture tex,float angle,float size)
    {
        var store=GUI.matrix;
        GUI.matrix=store*Matrix4x4.TRS(p,Quaternion.Euler(0,0,angle),Vector3.one);
        GUI.color=Color.white;GUI.DrawTexture(R(-size*.5f,-size*.5f,size,size),tex);
        GUI.matrix=store;
    }
    // A single baked chart keeps shoreline stipple and bathymetry out of the GUI event loop.
    sealed class TowEngraver
    {
        readonly int width,height;
        readonly Color32[] pixels;
        readonly System.Random r;
        TowEngraver(int w,int h,int seed){width=w;height=h;pixels=new Color32[w*h];r=new System.Random(seed);}
        static Color32 Tone(string html)=>C("#"+html);
        void Put(int x,int y,Color32 col){if(x>=0&&x<width&&y>=0&&y<height)pixels[(height-1-y)*width+x]=col;}
        void Dot(int x,int y,int rad,Color32 col)
        {
            for(int v=-rad;v<=rad;v++)for(int u=-rad;u<=rad;u++)
                if(u*u+v*v<=rad*rad)Put(x+u,y+v,col);
        }
        void Line(float x,float y,float xx,float yy,Color32 c,int rad=0)
        {
            int n=Mathf.Max(1,Mathf.CeilToInt(Mathf.Max(Mathf.Abs(xx-x),Mathf.Abs(yy-y))));
            for(int i=0;i<=n;i++){
                int px=Mathf.RoundToInt(Mathf.Lerp(x,xx,(float)i/n)),py=Mathf.RoundToInt(Mathf.Lerp(y,yy,(float)i/n));
                if(rad==0)Put(px,py,c);else Dot(px,py,rad,c);
            }
        }
        void Rect(int x,int y,int w,int h,Color32 c)
        {
            for(int i=Mathf.Max(0,y);i<Mathf.Min(height,y+h);i++)
                for(int j=Mathf.Max(0,x);j<Mathf.Min(width,x+w);j++)Put(j,i,c);
        }
        void Oval(float cx,float cy,float rx,float ry,Color32 c){
            for(int y=Mathf.Max(0,(int)(cy-ry));y<Mathf.Min(height,cy+ry);y++){
                float frac=(y-cy)/ry,b=Mathf.Sqrt(Mathf.Max(0,1-frac*frac))*rx;
                for(int x=Mathf.Max(0,(int)(cx-b));x<Mathf.Min(width,cx+b);x++)Put(x,y,c);
            }
        }
        void Poly(Vector2[] p,Color32 c)
        {
            int y0=height-1,y1=0;foreach(var v in p){y0=Mathf.Min(y0,(int)v.y);y1=Mathf.Max(y1,(int)v.y);}
            var cuts=new float[p.Length];
            for(int y=Mathf.Max(0,y0);y<=Mathf.Min(height-1,y1);y++){
                int n=0;
                for(int i=0,j=p.Length-1;i<p.Length;j=i++){
                    var a=p[i];var b=p[j];
                    if((a.y>y)==(b.y>y))continue;
                    cuts[n++]=a.x+(y-a.y)*(b.x-a.x)/(b.y-a.y);
                }
                Array.Sort(cuts,0,n);
                for(int i=0;i+1<n;i+=2)
                    for(int x=Mathf.Max(0,Mathf.CeilToInt(cuts[i]));x<=Mathf.Min(width-1,(int)cuts[i+1]);x++)Put(x,y,c);
            }
        }
        static Vector2 V(float x,float y)=>new Vector2(x,y);
        Texture2D Finish(string label){
            var tex=new Texture2D(width,height,TextureFormat.RGBA32,false){name=label,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(pixels);tex.Apply(false,true);return tex;
        }

        public static Texture2D Chart(ReefTow model)
        {
            const int w=1008,h=550,cw=w/7,ch=h/5;
            var a=new TowEngraver(w,h,model.Port*199+model.Marker);
            var wave=Tone("86AEA2");var thin=Tone("76998D");var grid=Tone("91AA97");
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                float v=y/(float)h;
                int grain=a.r.Next(-3,4)+(x%4==0?1:0);
                a.Put(x,y,new Color32((byte)(150+v*9+grain),(byte)(184+v*4+grain),(byte)(167+v*5+grain),255));
            }
            for(int i=0;i<1820;i++){
                int x=a.r.Next(w),y=a.r.Next(h),len=a.r.Next(2,16);
                a.Line(x,y,x+len,y-1,wave);if(i%9==0)a.Line(x+len+3,y-1,x+len+7,y-1,thin);
            }
            for(int j=1;j<7;j++)for(int y=0;y<h;y+=8)a.Line(j*cw,y,j*cw,y+3,grid);
            for(int j=1;j<5;j++)for(int x=0;x<w;x+=8)a.Line(x,j*ch,x+3,j*ch,grid);
            for(int idx=0;idx<w/cw*(h/ch);idx++){
                int x=idx%7*cw+cw/2,y=idx/7*ch+ch/2;
                char tile=model.Tile(idx);
                if(tile=='#')a.Island(x,y);
                if(tile==':')a.Shoal(x,y);
                if("^v<>".IndexOf(tile)>=0){
                    int next=model.DriftTo(idx);if(next<0)continue;
                    Vector2 dir=V(next%7-idx%7,next/7-idx/7);
                    Vector2 perp=V(-dir.y,dir.x);
                    for(int j=-1;j<=1;j++){
                        var s=V(x,y)+perp*j*9+dir*(j==0?9:0);
                        var left=s-dir*19;var tip=s+dir*17;
                        a.Line(left.x,left.y,tip.x,tip.y,Tone("457E7D"),1);
                        var wing=tip-dir*7+perp*4;a.Line(wing.x,wing.y,tip.x,tip.y,Tone("457E7D"),1);
                    }
                }
                if(tile=='H')a.Port(x,y);
            }
            return a.Finish("Reef pilot chart");
        }
        void Island(int x,int y)
        {
            var coast=new Vector2[19];
            float phase=(float)r.NextDouble()*6;
            for(int i=0;i<coast.Length;i++){
                float t=2*Mathf.PI*i/coast.Length,f=.74f+.12f*Mathf.Sin(t*3+phase)+.14f*(float)r.NextDouble();
                coast[i]=V(Mathf.Cos(t)*63*f,Mathf.Sin(t)*48*f);
            }
            void Zone(float size,Color32 color,int dy=0){
                var path=new Vector2[coast.Length];for(int i=0;i<path.Length;i++)path[i]=V(x,y+dy)+coast[i]*size;
                Poly(path,color);
            }
            Zone(1.22f,Tone("82A99A"));Zone(1.13f,Tone("C5C8A4"));Zone(1.03f,Tone("597D72"));
            Zone(.97f,Tone("DFC993"),-1);Zone(.78f,Tone("ACAD78"),-3);Zone(.66f,Tone("9CA473"),-6);
            for(int i=0;i<15;i++){
                int xx=x+r.Next(-24,24),yy=y+r.Next(-14,14),hh=r.Next(5,12);
                var c=Tone(i%3!=0?"637D65":"788C69");
                Poly(new[]{V(xx-3,yy+1),V(xx,yy-hh),V(xx+4,yy+1)},c);
                Line(xx,yy,xx,yy+3,Tone("8F8869"));
            }
        }
        void Shoal(int x,int y)
        {
            Color32 rim=Tone("B6BE98"),sand=Tone("D0C49D"),grit=Tone("AA9F77");
            Oval(x,y,52,28,rim);Oval(x-2,y+1,43,20,sand);
            for(int i=0;i<102;i++){
                int xx=r.Next(-41,42),yy=r.Next(-19,20);
                if(xx*xx/1681f+yy*yy/361f<1)Put(x+xx,y+yy,grit);
            }
            for(int i=0;i<5;i++){int xx=x+r.Next(-24,25),yy=y+r.Next(-8,9);Line(xx-4,yy+2,xx+2,yy-2,grit);}
        }
        void Port(int x,int y)
        {
            Color32 red=Tone("A34F37"),cream=Tone("F1E1B8"),wood=Tone("775F47");
            Rect(x-43,y-29,9,58,wood);Rect(x-43,y-30,69,8,wood);Rect(x-43,y+22,69,8,wood);
            for(int j=0;j<9;j++){Rect(x-40+j*8,y-28,5,5,cream);Rect(x-40+j*8,y+23,5,5,cream);}
            for(int j=0;j<3;j++){Rect(x-43,y-23+j*17,8,7,red);}
            Dot(x+24,y-25,5,red);Dot(x+24,y+25,5,red);
        }
        public static Texture2D Boat(bool tug)
        {
            var a=new TowEngraver(96,96,1);var ink=Tone("263F42");var cream=Tone("F8E5BA");
            var edge=tug?Tone("B3543E"):Tone("407789");
            Vector2[] Hull(float dx,float dy,float scale){
                var outline=new[]{V(-34,-13),V(-26,-18),V(13,-18),V(29,-11),V(39,-1),V(29,9),V(16,16),V(-27,16),V(-36,9)};
                for(int j=0;j<outline.Length;j++)outline[j]=V(47+dx,47+dy)+outline[j]*scale;return outline;
            }
            a.Poly(Hull(1,4,1.07f),new Color32(39,66,62,70));a.Poly(Hull(0,0,1),ink);
            a.Poly(Hull(0,-1,.94f),edge);a.Poly(Hull(0,-1,.78f),tug?Tone("C79766"):Tone("D6B989"));
            if(tug){
                a.Rect(29,33,25,23,cream);a.Rect(34,31,23,18,edge);a.Rect(36,33,16,4,Tone("93ACA0"));
                a.Rect(53,38,4,8,ink);a.Oval(29,44,6,7,ink);a.Oval(29,42,4,5,Tone("C17A51"));
                a.Rect(62,43,14,4,ink); a.Dot(72,44,3,cream);
                a.Rect(17,44,5,3,cream);
            }else{
                a.Rect(16,39,31,15,Tone("8C7356"));
                for(int i=0;i<4;i++)a.Line(19+i*7,40,19+i*7,52,cream);
                a.Rect(45,35,17,18,cream);a.Rect(48,33,17,14,Tone("62909B"));
                a.Rect(59,36,3,6,ink);a.Dot(73,44,3,edge);
            }
            for(int j=0;j<2;j++){a.Oval(25+j*26,62,4,2,ink);a.Oval(24+j*26,30,4,2,ink);}
            return a.Finish(tug?"Rescue tug":"Stranded cutter");
        }
    }
}

