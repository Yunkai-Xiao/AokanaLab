using System;
using UnityEngine;

public sealed partial class SalvageTable
{
    WreckDive dive;
    Texture2D divePlate;
    bool diveRetreat;
    Vector2 diveFrom;
    float diveSwamAt;
    static readonly Vector2[] Stations = {
        new Vector2(554,326), new Vector2(268,326), new Vector2(843,326), new Vector2(1124,326),
        new Vector2(268,510), new Vector2(554,510), new Vector2(843,510), new Vector2(1124,510)
    };
    static readonly Color DeepSea=C("#122F3D"), Lantern=C("#F7C572"), TankBlue=C("#8BD1C8"), WreckRust=C("#C36E47");

    void StartWreck(int seed,bool equipped)
    {
        dive=new WreckDive(seed,equipped); diveRetreat=false; diveFrom=Stations[0];diveSwamAt=-10;
        if(divePlate==null)divePlate=PaintWreck();
    }

    void DrawWreck()
    {
        if(dive==null)return;
        GUI.color=Color.white;GUI.DrawTexture(R(0,0,W,H),divePlate,ScaleMode.StretchToFill);
        Type(R(52,13,478,57),"沉船潜水",39,Cream,true);
        Type(R(54,70,450,28),"八舱货轮  /  潜水作业剖面",17,TankBlue);
        Type(R(588,22,115,33),"剩余空气",19,Cream,true);
        for(int i=0;i<dive.MaxAir;i++)
        {
            var segment=R(709+i*24,28,16,25);
            var paint=i<dive.Air?(dive.Air<=3?WreckRust:TankBlue):Fade(Cream,.2f);
            Block(segment,paint);Block(R(segment.x+4,segment.y-3,8,3),paint);
        }
        Type(R(962,20,124,40),dive.Air+" / "+dive.MaxAir,24,Cream,true);
        if(!dive.Ended)
        {
            var escape=R(1220,25,171,45);Frame(escape,Fade(Cream,.6f));Type(escape,diveRetreat?"收起撤退绳":"拉紧撤退绳",18,Cream,false,TextAnchor.MiddleCenter);
            if(Hit(escape))diveRetreat=!diveRetreat;
        }
        DrawDiveDrop(WreckDive.LeftTube,254);
        DrawDiveDrop(WreckDive.RightTube,1135);
        Type(R(485,136,476,29),dive.DropUsed?"备用气瓶已经投放":"甲板员 · 选一根投放管，只能投一瓶",18,Cream,false,TextAnchor.MiddleCenter);
        Type(R(518,164,410,27),dive.DroppedAt>=0?"气瓶在"+WreckDive.Names[dive.DroppedAt]:"经过气瓶的船舱可补三格气",15,TankBlue,false,TextAnchor.MiddleCenter);

        for(int a=0;a<WreckDive.RoomCount;a++)for(int b=a+1;b<WreckDive.RoomCount;b++)
        {
            if(!dive.Connected(a,b)&&!dive.IsGate(a,b))continue;
            Vector2 p=Stations[a],q=Stations[b];
            var mid=(p+q)*.5f;
            if(dive.IsGate(a,b))
            {
                bool active=!dive.Ended&&dive.HasBar&&!dive.GateOpen&&(dive.Room==a||dive.Room==b);
                Stroke(p.x,p.y,q.x,q.y,dive.GateOpen?TankBlue:WreckRust,7);
                var gate=R(mid.x-60,mid.y-17,120,34);
                Block(gate,DeepSea);Frame(gate,active?Lantern:WreckRust,2);
                Type(gate,dive.GateOpen?"舱门已开":active?"撬开 · 1 气":"锁闭舱门",15,active?Lantern:Cream,true,TextAnchor.MiddleCenter);
                if(active&&!diveRetreat&&Hit(gate)){dive.OpenGate();Chime(land);}
            }
            else
            {
                Stroke(p.x,p.y,q.x,q.y,DeepSea,15);
                Stroke(p.x,p.y,q.x,q.y,(a==dive.Room||b==dive.Room)?Lantern:Fade(TankBlue,.66f),2);
            }
        }
        for(int r=0;r<WreckDive.RoomCount;r++)DrawDiveRoom(r);
        float f=Mathf.SmoothStep(0,1,(Time.unscaledTime-diveSwamAt)*3.5f);
        Vector2 diver=Vector2.Lerp(diveFrom,Stations[dive.Room],f)+new Vector2(-71,13);
        DrawDiver(diver);

        Block(R(0,666,W,144),DeepSea);Block(R(0,666,W,3),Lantern);
        if(dive.Ended)
        {
            Type(R(53,683,240,68),dive.Success?"货物出水":"船员归队",32,Cream,true);
            Type(R(307,680,743,76),dive.Summary,21,TankBlue,false,TextAnchor.MiddleLeft,true);
            if(DiveKnob(R(1126,700,248,63),"返回甲板",true))
            {bool ok=dive.Success;int coins=dive.Coins;string note=dive.Summary;dive=null;CompleteJob(ok,coins,note);}
            return;
        }
        if(diveRetreat)
        {
            Type(R(53,689,755,67),"现在拉绳会丢下网袋，全员立即返回。",23,Cream,true);
            if(DiveKnob(R(836,700,211,63),"继续潜水",false))diveRetreat=false;
            if(DiveKnob(R(1082,700,290,63),"弃货返回甲板",true)){dive.Retreat();diveRetreat=false;Chime(splash);}
            return;
        }
        Type(R(51,681,239,55),"网袋   "+dive.Bag.Count+" / 2",27,Cream,true);
        Type(R(53,739,300,39),dive.Bag.Count==0?"尚未装货":string.Join("、",dive.Bag),16,TankBlue);
        Type(R(356,680,748,44),dive.Message,20,Cream,true,TextAnchor.MiddleLeft,true);
        Type(R(356,729,724,45),"点有灯的相邻舱移动，点所在舱内的物件取用。回潜水钟交货。",17,TankBlue,false,TextAnchor.MiddleLeft,true);
        if(dive.Room==WreckDive.Entry&&dive.Bag.Count>0)
        {
            if(DiveKnob(R(1116,698,264,64),"升钟交货  "+dive.Coins+" 币",true)){dive.Surface();Chime(till);}
        }
        else Type(R(1147,691,241,79),"袋中货值  "+dive.Coins+" 币",22,Lantern,true,TextAnchor.MiddleRight);
    }

    bool DiveKnob(Rect rect,string label,bool bright)
    {
        Block(rect,bright?(rect.Contains(pointer)?Cream:Lantern):DeepSea);Frame(rect,bright?Lantern:Cream,2);
        Type(rect,label,23,bright?DeepSea:Cream,true,TextAnchor.MiddleCenter);return Hit(rect);
    }

    void DrawDiveDrop(int tube,float x)
    {
        bool available=!dive.Ended&&!diveRetreat&&!dive.DropUsed;
        var r=R(x-112,129,224,56);
        Ring(new Vector2(x-81,154),14,available?Lantern:TankBlue,4,18);
        Stroke(x-91,163,x-71,146,Cream,3);
        Type(R(x-59,131,171,47),(available?"投气瓶到":"投放管 · ")+WreckDive.Names[tube],16,available?Lantern:TankBlue,true);
        if(available&&r.Contains(pointer))Stroke(x-62,176,x+93,176,Lantern,2);
        if(available&&Hit(r)){dive.SendTank(tube);Chime(splash);}
    }

    void DrawDiveRoom(int r)
    {
        var p=Stations[r];
        var room=R(p.x-111,p.y-66,222,132);
        bool here=dive.Room==r, can=!dive.Ended&&!diveRetreat&&dive.Connected(dive.Room,r);
        Color wall=here?Lantern:can?TankBlue:C("#7E9991");
        // The room faces interrupt the tunnel strokes, leaving only their doorways exposed.
        Block(R(room.x+6,room.y,room.width-12,room.height),DeepSea);
        Block(R(room.x,room.y+7,room.width,room.height-14),DeepSea);
        Stroke(room.x+8,room.y,room.xMax-8,room.y,wall,3);Stroke(room.x+9,room.yMax,room.xMax-9,room.yMax,Fade(wall,.64f),2);
        Stroke(room.x,room.y+8,room.x+8,room.y,wall,2);Stroke(room.xMax-8,room.y,room.xMax,room.y+8,wall,2);
        Stroke(room.x,room.y+8,room.x,room.yMax-7,Fade(wall,.64f),2);Stroke(room.xMax,room.y+8,room.xMax,room.yMax-7,Fade(wall,.64f),2);
        if(can||here)
        {
            var lamp=new Vector2(room.x+22,room.y+24);
            Ring(lamp,8,wall,2,15);Block(R(lamp.x-3,lamp.y-3,6,6),wall);
        }
        Type(R(room.x+38,room.y+3,174,40),WreckDive.Names[r],24,here?Lantern:Cream,true);
        DrawCabinIcon(r,p+new Vector2(-67,16),Fade(TankBlue,here?.22f:.65f));
        float y=room.y+46;
        bool act=here&&!dive.Ended&&!diveRetreat;
        if(r==0)DiveThing(p.x-29,y,dive.Bag.Count>0?"升钟交货":"上浮绞盘",act&&dive.Bag.Count>0,()=>dive.Surface());
        if(dive.FindAt(r)!=null){DiveThing(p.x-29,y,dive.FindAt(r)+"  "+dive.ValueAt(r),act&&dive.Bag.Count<2,()=>dive.Gather());y+=30;}
        if(r==dive.ToolRoom&&!dive.HasBar){DiveThing(p.x-29,y,"取撬棍",act,()=>dive.PickBar());y+=30;}
        if(dive.HasTank(r)){DiveThing(p.x-29,y,"换气  +4",act&&dive.Air<dive.MaxAir,()=>dive.Breathe(false));y+=30;}
        if(dive.DroppedAt==r){DiveThing(p.x-29,y,"备用瓶  +3",act&&dive.Air<dive.MaxAir,()=>dive.Breathe(true));y+=30;}
        if(y==room.y+46&&r!=0)Type(R(p.x-26,y,121,30),"通道",15,Fade(TankBlue,.65f));
        if(can&&room.Contains(pointer))
        {
            Stroke(room.x+20,room.yMax-8,room.xMax-18,room.yMax-8,Lantern,3);
            if(Hit(room))
            {
                diveFrom=Stations[dive.Room];diveSwamAt=Time.unscaledTime;
                dive.Move(r);Chime(winch);
            }
        }
    }

    void DiveThing(float x,float y,string label,bool active,Func<bool> use)
    {
        var r=R(x,y,135,28);
        if(active){Block(r,Fade(Lantern,r.Contains(pointer)?.31f:.14f));Stroke(x,y+26,x+128,y+26,Lantern,1);}
        Type(R(x+4,y,131,28),label,16,active?Lantern:TankBlue,active);
        if(active&&Hit(r)&&use())Chime(land);
    }

    void DrawDiver(Vector2 p)
    {
        Stroke(p.x-7,p.y+20,p.x-13,p.y+36,Lantern,5);Stroke(p.x+4,p.y+20,p.x+10,p.y+33,Lantern,5);
        Block(R(p.x-10,p.y+5,19,18),WreckRust);Block(R(p.x-16,p.y+4,6,15),TankBlue);
        Ring(p,13,Lantern,5,22);Block(R(p.x-7,p.y-5,15,8),TankBlue);Stroke(p.x+8,p.y+10,p.x+19,p.y+6,Lantern,4);
        for(int i=0;i<3;i++){float t=Mathf.Repeat(Time.unscaledTime*.45f+i*.34f,1);Ring(p+new Vector2(14+Mathf.Sin(t*5)*4,-12-t*25),2+t*2,Fade(TankBlue,1-t),1,8);}
    }

    void DrawCabinIcon(int r,Vector2 p,Color c)
    {
        float x=p.x,y=p.y;
        switch(r)
        {
            case 0: Ring(p,15,c,3,20);Stroke(x-19,y+13,x+20,y+13,c,4);Stroke(x,y-26,x,y-13,c,3);break;
            case 1: for(int i=0;i<2;i++){Stroke(x-20,y-8+i*17,x+21,y-8+i*17,c,4);Block(R(x-17,y-14+i*17,10,6),c);}Stroke(x-20,y-20,x-20,y+16,c,3);break;
            case 2: Stroke(x-16,y+17,x+9,y-10,c,5);Stroke(x+9,y-10,x+20,y-11,c,4);Stroke(x+9,y-10,x+6,y-20,c,4);break;
            case 3: Block(R(x-18,y+6,39,5),c);Stroke(x-12,y+5,x+11,y-10,c,4);Block(R(x+8,y-13,12,6),c);break;
            case 4: for(int i=0;i<3;i++)Stroke(x-19+i*2,y+i*5,x+20-i*2,y+i*5,c,2);Ring(p+new Vector2(3,-7),12,c,2,20);break;
            case 5: Ring(p,17,c,4,18);for(int i=0;i<6;i++){float a=i*Mathf.PI/3;Stroke(x,y,x+Mathf.Cos(a)*17,y+Mathf.Sin(a)*17,c,2);}break;
            case 6: Frame(R(x-19,y-17,41,35),c,3);Ring(p,8,c,2,16);Stroke(x+14,y-9,x+14,y+8,c,3);break;
            default: for(int i=0;i<3;i++){float a=i*Mathf.PI*2/3;Stroke(x,y,x+Mathf.Cos(a)*17,y+Mathf.Sin(a)*17,c,7);}Ring(p,4,c,2,12);break;
        }
    }

    Texture2D PaintWreck()
    {
        // A single textured print keeps the copper hull, caustics and seafloor fixed
        // behind the moving diver. Rasterize at half size like a screen-printed plate.
        const int width=720,height=405;
        var pixels=new Color32[width*height];
        var random=new System.Random(513);
        Color surface=C("#29636C"),bottom=C("#0B2536");
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)
        {
            float d=(float)y/height;
            float light=Mathf.Pow(Mathf.Max(0,Mathf.Sin(x*.041f+y*.056f)+.6f*Mathf.Sin(x*.062f+y*.082f)),3)*.025f*(1-d);
            var v=Color.Lerp(surface,bottom,d)+Color.white*(light+random.Next(-8,9)/900f);v.a=1;pixels[(height-1-y)*width+x]=v;
        }
        void Poly(Vector2[] points,Color colour)
        {
            float minY=height,maxY=0;
            foreach(var v in points){minY=Mathf.Min(minY,v.y);maxY=Mathf.Max(maxY,v.y);}
            int[] intersections=new int[points.Length];
            for(int y=Math.Max(0,(int)minY);y<=Math.Min(height-1,(int)maxY);y++)
            {
                int n=0;
                for(int i=0,j=points.Length-1;i<points.Length;j=i++)
                {
                    var a=points[i];var b=points[j];if((a.y>y)==(b.y>y))continue;
                    intersections[n++]=(int)(a.x+(y-a.y)*(b.x-a.x)/(b.y-a.y));
                }
                Array.Sort(intersections,0,n);
                for(int i=0;i+1<n;i+=2)for(int x=Math.Max(0,intersections[i]);x<=Math.Min(width-1,intersections[i+1]);x++)
                {var v=colour+Color.white*(random.Next(-5,6)/400f);v.a=1;pixels[(height-1-y)*width+x]=v;}
            }
        }
        Vector2[] Shape(params int[] coords){var vs=new Vector2[coords.Length/2];for(int i=0;i<vs.Length;i++)vs[i]=new Vector2(coords[i*2],coords[i*2+1]);return vs;}
        void Line(int x,int y,int tx,int ty,Color32 ink,int radius=0)
        {
            int steps=Math.Max(1,Math.Max(Math.Abs(tx-x),Math.Abs(ty-y)));
            for(int s=0;s<=steps;s++)
            {
                int px=x+(tx-x)*s/steps,py=y+(ty-y)*s/steps;
                for(int oy=-radius;oy<=radius;oy++)for(int ox=-radius;ox<=radius;ox++)
                {
                    int sx=px+ox,sy=py+oy;
                    if(sx>=0&&sx<width&&sy>=0&&sy<height)pixels[(height-1-sy)*width+sx]=ink;
                }
            }
        }
        var rig=C("#425651");var copper=C("#A58462");
        // Surviving deckhouse, snapped mast, rail stanchions and the bell's guide cable.
        Poly(Shape(167,125,172,106,210,104,213,123),C("#594B43"));
        for(int x=177;x<204;x+=10)Poly(Shape(x,108,x+6,108,x+5,115,x-1,115),C("#233F45"));
        Poly(Shape(350,115,342,88,351,84,364,115),C("#674B3D"));
        Line(343,87,352,84,copper,1);
        Line(493,121,478,81,rig,1);Line(478,81,560,120,rig);Line(478,81,427,119,rig);
        Line(278,84,278,131,copper);Line(281,84,281,130,rig);
        for(int i=0;i<8;i++){int x=84+i*9;Line(x,128-i,x,122-i,rig);if(i>0)Line(x-9,123-i,x,122-i,rig);}
        Poly(Shape(12,121,87,132,130,117,169,121,190,115,211,120,313,119,325,109,374,110,390,119,573,119,613,108,674,102,658,217,638,279,599,300,528,308,279,313,155,307,93,289,55,251,36,192),C("#88624F"));
        Poly(Shape(17,129,90,139,156,125,192,124,320,126,387,127,563,126,665,110,649,218,627,274,599,290,502,299,281,305,157,298,100,281,61,245),C("#493E39"));
        Poly(Shape(58,199,90,205,612,201,652,187,648,200,613,211,90,213,62,208),C("#AC7D55"));
        Poly(Shape(68,220,96,235,120,270,155,290,110,281,81,265),C("#6B5045"));
        for(int x=84;x<644;x+=17)
        {
            int y=208-(x>600?(x-600)/3:0);
            Line(x,y,x+1,y,copper);Line(x,y-3,x+1,y-3,rig);
        }
        Line(46,161,82,228,copper);Line(43,169,77,233,rig,1);
        Line(661,132,646,166,rig);Line(646,166,658,178,rig);Line(658,178,673,181,rig);
        for(int i=0;i<20;i++)
        {
            int x=random.Next(60,680),y=random.Next(80,108);
            if(x>177&&x<530)continue;
            Line(x,y,x+3,y-1,C("#537B77"));Line(x+4,y-1,x+5,y-2,C("#537B77"));
        }
        Poly(Shape(0,341,41,328,93,340,155,321,198,324,234,315,279,321,333,314,394,323,446,311,505,321,569,307,624,306,664,296,719,302,719,405,0,405),C("#193F44"));
        for(int i=0;i<140;i++)
        {
            int x=random.Next(720),y=random.Next(310,340),len=random.Next(3,22);
            Poly(Shape(x,y,x+2,y-len,x+5,y-len/2,x+4,y),i%3==0?C("#4F7566"):C("#315F59"));
        }
        var texture=new Texture2D(width,height,TextureFormat.RGB24,false){name="沉船铜版剖面",filterMode=FilterMode.Bilinear,hideFlags=HideFlags.DontSave};
        texture.SetPixels32(pixels);texture.Apply(false,true);return texture;
    }
}
