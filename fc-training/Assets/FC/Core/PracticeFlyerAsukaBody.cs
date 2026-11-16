using System;
using System.Numerics;

namespace FC.Core
{
    public static partial class PracticeFlyer
    {
        private sealed partial class Figure
        {
            private const int AsukaRed = 0xd94860, AsukaWine = 0x8f3049, AsukaInk = 0x3e3448;
            private const int AsukaWhite = 0xfff5f0, AsukaSilver = 0xd5d2db;
            private static readonly Vector3 AsukaDorsal = Vector3.Normalize(V(0,.86f,-.51f));

            public void AsukaBody()
            {
                bone = 255;
                AsukaJacket();
                for (int side = -1; side <= 1; side += 2)
                {
                    AsukaSleeve(side);
                    AsukaLeggings(side);
                }
                bone = 255;
            }

            // Longitudinal tailoring landmarks: half-width, back depth, front depth and seam centre.
            // The chest and back have different sections, so the front zip and yoke follow the garment.
            private static readonly Vector4[] AsukaBodice =
            {
                new Vector4(.092f,.063f,.061f,-.015f), new Vector4(.146f,.090f,.077f,-.004f),
                new Vector4(.154f,.094f,.081f,.007f), new Vector4(.130f,.079f,.072f,.008f),
                new Vector4(.111f,.068f,.062f,.004f), new Vector4(.113f,.070f,.063f,.001f),
                new Vector4(.129f,.077f,.079f,.000f), new Vector4(.149f,.086f,.095f,.008f),
                new Vector4(.163f,.092f,.100f,.015f), new Vector4(.174f,.091f,.093f,.014f),
                new Vector4(.167f,.083f,.081f,.013f), new Vector4(.126f,.066f,.061f,.009f),
                new Vector4(.061f,.048f,.046f,.006f)
            };

            private static Vector3 AsukaJerseyPoint(float t, float a)
            {
                t = Math.Max(0, Math.Min(1, t));
                float index = t * (AsukaBodice.Length-1);
                int i = Math.Min(AsukaBodice.Length-2,(int)index);
                Vector4 section = Vector4.Lerp(AsukaBodice[i], AsukaBodice[i+1], index-i);
                float across = Sin(a), depth = Cos(a);
                var centre = Vector3.Lerp(V(0,-.075f,-.229f), V(0,.262f,.357f), t) + AsukaDorsal * section.W;
                float ridge = 1f - .105f * (float)Math.Exp(-across*across/.044f) * Sin(t*(float)Math.PI);
                return centre + Vector3.UnitX * (across*section.X)
                    + AsukaDorsal * (depth > 0 ? depth*section.Y : depth*section.Z*ridge);
            }

            private static Vector3 JerseyNormal(float t,float a)
            {
                return Vector3.Normalize(Vector3.Cross(AsukaJerseyPoint(t+.001f,a)-AsukaJerseyPoint(t-.001f,a),
                    AsukaJerseyPoint(t,a+.003f)-AsukaJerseyPoint(t,a-.003f)));
            }

            private void JerseyPanel(int color, int rows, int columns, float lift, Func<float,float,Vector2> pattern)
            {
                var previous = new Vertex[columns+1];
                var current = new Vertex[columns+1];
                for (int y = 0; y <= rows; y++)
                {
                    for (int x = 0; x <= columns; x++)
                    {
                        var cut = pattern(y/(float)rows,x/(float)columns);
                        var normal = JerseyNormal(cut.X,cut.Y);
                        current[x] = new Vertex(AsukaJerseyPoint(cut.X,cut.Y) + normal*lift, color, bone, default, normal);
                        if (x==0 || y==0) continue;
                        Tri(previous[x-1],current[x-1],current[x]);
                        Tri(previous[x-1],current[x],previous[x]);
                    }
                    var swap=previous; previous=current; current=swap;
                }
            }

            private void AsukaJacket()
            {
                JerseyPanel(AsukaRed,36,56,0,(t,u)=>new Vector2(t,Tau*u));
                float pi = Tau*.5f;
                for (int side=-1; side<=1; side+=2)
                {
                    // Pearl raglan from nape to underarm, interrupted by the dark triangular inset
                    // visible either side of the red chest on the portrait.
                    float s=side;
                    Vector2 Raglan(float height,float u)
                    {
                        float a=.22f+2.11f*u;
                        float hem, top;
                        if (a < 1.62f)
                        {
                            float along=(a-.22f)/1.40f;
                            hem=.84f-.057f*along;
                            top=.985f-.034f*along;
                        }
                        else
                        {
                            float along=(a-1.62f)/.71f;
                            // The wide neckline panel sweeps down to a point beside the front placket.
                            hem=.783f+.155f*along;
                            top=hem+.20f*(1f-along);
                        }
                        return new Vector2(hem+(top-hem)*height,a*s);
                    }
                    JerseyPanel(AsukaInk,15,44,.0022f,(t,u)=> {
                        var cut=Raglan(t,u); cut.X-=.022f*Sin(pi*u); return cut;
                    });
                    JerseyPanel(AsukaWhite,15,44,.0038f,Raglan);
                    // Triangular vent on the forward face of the yoke, with a white ledge below.
                    JerseyPanel(AsukaInk,10,28,.0057f,(height,u)=> {
                        float a=1.42f+.55f*u;
                        float baseT=.819f+.046f*u;
                        return new Vector2(baseT+height*.092f*(1-u)*(1-u),a*s);
                    });
                    // Slim red saddle line on the forward shoulder, curving up towards the collar.
                    JerseyPanel(AsukaRed,3,26,.0061f,(height,u)=> {
                        float a=1.44f+.99f*u;
                        return new Vector2(.917f+.019f*u+.011f*height,a*s);
                    });
                    // Narrow burgundy side inset and its pink coverstitch continue below the yoke.
                    JerseyPanel(AsukaWine,20,9,.0009f,(height,u)=> {
                        float a=1.42f+.33f*u+.17f*Sin(pi*height);
                        return new Vector2(.045f+.59f*height,s*a);
                    });
                    JerseyPanel(0xf28692,16,2,.0018f,(height,u)=>new Vector2(.09f+.52f*height,
                        s*(1.74f+.16f*Sin(pi*height)+.016f*u)));
                    AsukaJacketTail(side);
                }
                JerseyPanel(AsukaWine,3,48,.0015f,(height,u)=>new Vector2(.045f+.026f*height+.011f*Cos(Tau*u),Tau*u));
                JerseyPanel(AsukaInk,32,4,.0023f,(t,u)=>new Vector2(.055f+.933f*t,pi+(u-.5f)*.083f));
                JerseyPanel(AsukaSilver,32,4,.0031f,(t,u)=>new Vector2(.055f+.933f*t,pi+(u-.5f)*.042f));
                var back = AsukaJerseyPoint(.70f,0)+AsukaDorsal*.007f;
                var spine = Vector3.Normalize(V(0,.51f,.86f));
                Badge(back,spine,.058f,.073f,AsukaInk);
                Badge(back+AsukaDorsal*.002f,spine,.052f,.066f,AsukaWhite);
                Badge(back+AsukaDorsal*.004f,spine,.036f,.049f,0xe7a856);
                Badge(back+AsukaDorsal*.006f,spine,.018f,.026f,0xffe7a9);

                // Narrow stand collar with a gentle V at the throat and a separate inner facing.
                var centre=AsukaJerseyPoint(1,0)-AsukaDorsal*.051f;
                Vector3 Collar(float a,float h,float inset=0)
                {
                    float rise=.048f+.019f*Cos(a)+.026f*Sin(a)*Sin(a);
                    return centre + V(0,.93f,1.15f)*(h*rise)+Vector3.UnitX*Sin(a)*(.067f+.007f*h-inset)
                        + AsukaDorsal*Cos(a)*(.055f+.006f*h-inset);
                }
                for (int k=0;k<36;k++)
                {
                    float a=-3.082f+6.164f*k/36,b=-3.082f+6.164f*(k+1)/36;
                    Vector3 Edge(float angle,float h,float inset=0)
                    {
                        // Keep the two throat corners apart at the top and nearly closed at the zipper.
                        return Collar(angle*(1-.078f*h),h,inset);
                    }
                    Quad(Edge(a,0),Edge(a,.09f),Edge(b,.09f),Edge(b,0),AsukaWine);
                    Quad(Edge(a,.09f),Edge(a,.76f),Edge(b,.76f),Edge(b,.09f),0xbe4058);
                    Quad(Edge(a,.76f),Edge(a,.84f),Edge(b,.84f),Edge(b,.76f),AsukaWhite);
                    Quad(Edge(a,.84f),Edge(a,.90f),Edge(b,.90f),Edge(b,.84f),AsukaWine);
                    Quad(Edge(a,.90f),Edge(a,.95f),Edge(b,.95f),Edge(b,.90f),AsukaSilver);
                    Quad(Edge(a,.95f),Edge(a,1),Edge(b,1),Edge(b,.95f),AsukaRed);
                    Quad(Edge(a,1),Edge(a,1,.003f),Edge(b,1,.003f),Edge(b,1),AsukaSilver);
                    Quad(Edge(a,1,.003f),Edge(a,.05f,.003f),Edge(b,.05f,.003f),Edge(b,1,.003f),AsukaWine);
                    if(k==0 || k==35)
                    {
                        float angle=k==0?a:b;
                        Braid(AsukaWhite,.0016f,Edge(angle,.04f),Edge(angle,.52f),Edge(angle,.88f));
                    }
                }
                var zip=AsukaJerseyPoint(.981f,pi)-AsukaDorsal*.006f;
                Braid(AsukaSilver,.0026f,AsukaJerseyPoint(.965f,pi)-AsukaDorsal*.004f,
                    AsukaJerseyPoint(.985f,pi)-AsukaDorsal*.006f,Collar(pi,0));
                FittedShell(AsukaSilver,12,Ring(zip-spine*.021f,.004f,.003f),Ring(zip-spine*.013f,.006f,.004f),
                    Ring(zip,.005f,.004f),Ring(zip+spine*.006f,.007f,.004f));
                Sweep(Skin,28,Ring(V(0,.257f,.357f),.047f,.047f,31),Ring(V(0,.295f,.395f),.044f,.046f,31),
                    Ring(V(0,.330f,.430f),.046f,.049f,31),Ring(V(0,.365f,.445f),.051f,.052f,31));
            }

            private void AsukaJacketTail(int side)
            {
                const int cols=8, rows=12;
                var prev=new Vertex[cols+1];
                var next=new Vertex[cols+1];
                for(int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows;
                    for(int i=0;i<=cols;i++)
                    {
                        float u=i/(float)cols;
                        var root=AsukaJerseyPoint(.24f,side*(.65f+1.04f*u));
                        var tip=V(side*(.105f+.090f*u),.009f-.014f*u,-.345f+.089f*u);
                        var p=Vector3.Lerp(root,tip,t);
                        p.Y+=.025f*Sin(t*Tau*.5f)+.012f*Sin(u*Tau)*t;
                        p.X+=side*.020f*Sin(t*Tau*.5f);
                        var n=Vector3.Normalize(AsukaDorsal+Vector3.UnitX*(side*(.5f+u*.45f)));
                        int c=i==cols-1?AsukaWhite:i==cols?AsukaInk:i<2?AsukaWine:AsukaRed;
                        next[i]=new Vertex(p,c,(byte)(70+20*t),default,n);
                        if(i==0 || j==0) continue;
                        Tri(prev[i-1],next[i-1],next[i]); Tri(prev[i-1],next[i],prev[i]);
                    }
                    var swap=prev; prev=next; next=swap;
                }
            }
            private void AsukaSleeve(int side)
            {
                bool reaching = side > 0;
                var shoulder=V(side*.162f,.211f,.274f);
                var elbow=reaching ? V(.291f,.184f,.466f) : V(-.342f,.158f,.120f);
                var wrist=reaching ? V(.330f,.228f,.674f) : V(-.517f,.116f,.028f);
                var upper=Vector3.Normalize(elbow-shoulder);
                var lower=Vector3.Normalize(wrist-elbow);
                var sleeveTop=Vector3.Normalize(Vector3.UnitY-upper*upper.Y);
                Vector3 Bicep(float t) => Vector3.Lerp(shoulder,elbow,t)
                    + sleeveTop*(.009f*Sin(t*Tau*.5f)) + Vector3.UnitX*(side*.005f*Sin(t*Tau*.5f));
                Vector3 Forearm(float t) => Vector3.Lerp(elbow,wrist,t)
                    + Vector3.UnitY*(.006f*Sin(t*Tau*.5f));
                bone=10;
                // The sleeve head rises from the armhole, with a flatter triceps and a close cuff.
                FittedShell(AsukaWhite,24,
                    Ring(shoulder-upper*.048f,.038f,.034f,10),Ring(shoulder-upper*.014f,.054f,.051f,10),
                    Ring(Bicep(.055f),.063f,.062f,10),Ring(Bicep(.16f),.068f,.064f,10),
                    Ring(Bicep(.27f),.063f,.059f,10),Ring(Bicep(.43f),.054f,.051f,10),
                    Ring(Bicep(.58f),.050f,.047f,10),Ring(Bicep(.76f),.043f,.041f,10),
                    Ring(Bicep(.94f),.035f,.036f,10),Ring(elbow,.034f,.036f,10),
                    Ring(Forearm(.10f),.040f,.040f,11),Ring(Forearm(.23f),.045f,.043f,11),
                    Ring(Forearm(.36f),.047f,.042f,11),Ring(Forearm(.52f),.043f,.036f,11),
                    Ring(Forearm(.70f),.035f,.030f,11),Ring(Forearm(.87f),.028f,.024f,11),
                    Ring(wrist,.025f,.020f,11));
                bone=11;
                var lateral=Vector3.Normalize(Vector3.Cross(Vector3.UnitY,lower));
                var dorsal=Vector3.Normalize(Vector3.Cross(lower,lateral));
                // The trailing hand turns edge-on to the wind, while the scoring hand presents its palm.
                float twist=reaching?.14f:-.64f;
                var across=lateral*Cos(twist)+dorsal*Sin(twist);
                var top=dorsal*Cos(twist)-lateral*Sin(twist);
                Vector3 Hand(float x,float y,float z) => wrist+across*(side*x)+top*y+lower*z;
                Vector3 Palm(float t,float a)
                {
                    float breadth=.023f+.014f*Sin(t*2.33f);
                    float thickness=.012f+.005f*Sin(t*(float)Math.PI);
                    return Hand(Sin(a)*breadth-.005f*Sin(t*Tau*.5f),Cos(a)*thickness-.004f*t,
                        .076f*t+.005f*(1-Sin(a)*Sin(a))*t);
                }
                const int handCols=24;
                for(int j=0;j<6;j++)
                for(int k=0;k<handCols;k++)
                {
                    float a=Tau*k/handCols,b=Tau*(k+1)/handCols;
                    float t0=j/6f,t1=(j+1)/6f;
                    int c=j==0?AsukaWine:Math.Abs(Cos(a))>.64f && j>1 && j<5?0x5b4656:AsukaInk;
                    Quad(Palm(t0,a),Palm(t1,a),Palm(t1,b),Palm(t0,b),c);
                }
                // Staggered metacarpal arch. Each finger emerges from its own fingerless glove cap.
                for(int i=0;i<4;i++)
                {
                    float x=(i-1.5f)*.0176f;
                    float length=i==0?.068f:i==1?.074f:i==2?.068f:.053f;
                    float width=i==3?.0069f:.0081f;
                    float arc=-.004f*Math.Abs(i-1);
                    float curl=reaching?.008f+.004f*i:.015f+.005f*i;
                    Vector3 Joint(float t) => Hand(x + x*t*(reaching?.23f:.13f), -.003f-curl*t*t,
                        .073f+arc+length*t);
                    FittedShell(AsukaInk,10,Ring(Joint(-.08f),width*1.14f,width*1.29f),
                        Ring(Joint(.12f),width*1.12f,width*1.23f),Ring(Joint(.23f),width*1.04f,width*1.11f));
                    FittedShell(Skin,12,Ring(Joint(.18f),width*.95f,width),Ring(Joint(.43f),width*.95f,width*.99f),
                        Ring(Joint(.56f),width*.96f,width*.97f),Ring(Joint(.76f),width*.77f,width*.81f),
                        Ring(Joint(.91f),width*.73f,width*.73f),Ring(Joint(1),width*.23f,width*.27f));
                }
                FittedShell(AsukaInk,12,Ring(Hand(-.020f,0,.022f),.014f,.013f),
                    Ring(Hand(-.033f,-.004f,.031f),.012f,.012f),Ring(Hand(-.039f,-.007f,.043f),.010f,.010f));
                FittedShell(Skin,12,Ring(Hand(-.037f,-.007f,.040f),.010f,.010f),
                    Ring(Hand(-.045f,-.011f,.053f),.009f,.0086f),Ring(Hand(-.050f,-.015f,.070f),.0072f,.007f),
                    Ring(Hand(-.049f,-.018f,.080f),.0035f,.0038f));
            }

            private void AsukaLeggings(int side)
            {
                bool raised=side>0;
                var hip=V(side*.091f,-.024f,-.152f);
                var knee=raised? V(.164f,-.115f,-.492f):V(-.119f,-.158f,-.522f);
                var ankle=raised? V(.202f,.110f,-.756f):V(-.150f,-.095f,-.904f);
                var thigh=Vector3.Normalize(knee-hip);
                var shin=Vector3.Normalize(ankle-knee);
                Vector3 Upper(float t) => Vector3.Lerp(hip,knee,t)+V(side*.009f,-.007f,.002f)*Sin(t*Tau*.5f);
                Vector3 Calf(float t) => Vector3.Lerp(knee,ankle,t)+V(side*.003f,.011f,-.002f)*Sin(t*Tau*.5f);
                bone=20;
                FittedShell(AsukaWine,24,Ring(hip-thigh*.044f,.063f,.064f,20),
                    Ring(Upper(.04f),.082f,.078f,20),Ring(Upper(.17f),.088f,.085f,20),
                    Ring(Upper(.30f),.084f,.086f,20),Ring(Upper(.46f),.074f,.080f,20),
                    Ring(Upper(.65f),.062f,.071f,20),Ring(Upper(.80f),.054f,.059f,20),
                    Ring(Upper(.94f),.047f,.050f,20),Ring(knee,.046f,.050f,20),
                    Ring(Calf(.07f),.043f,.046f,21),Ring(Calf(.19f),.049f,.053f,21),
                    Ring(Calf(.32f),.055f,.065f,21),Ring(Calf(.46f),.053f,.062f,21),
                    Ring(Calf(.62f),.044f,.048f,21),Ring(Calf(.80f),.032f,.035f,21),
                    Ring(ankle,.027f,.029f,21));
                bone=21;
                // Short fitted boot with an open red topline. The calf remains legible above the shaft.
                var heel=ankle+V(0,.016f,-.056f);
                var toe=ankle+V(side*.009f,-.133f,.062f);
                FittedShell(AsukaWhite,24,Ring(Calf(.63f),.048f,.053f),Ring(Calf(.68f),.049f,.054f),
                    Ring(Calf(.82f),.042f,.046f),Ring(ankle,.041f,.041f),
                    Ring(Vector3.Lerp(ankle,heel,.64f),.047f,.039f),Ring(heel,.043f,.034f));
                Sweep(AsukaRed,20,Ring(Calf(.62f),.048f,.052f),Ring(Calf(.66f),.0505f,.055f));
                // The instep narrows at the arch before widening over the ball of the foot.
                FittedShell(AsukaWhite,20,Ring(heel,.043f,.035f),Ring(Vector3.Lerp(heel,toe,.17f),.047f,.042f),
                    Ring(Vector3.Lerp(heel,toe,.36f),.042f,.040f),Ring(Vector3.Lerp(heel,toe,.59f),.047f,.037f),
                    Ring(Vector3.Lerp(heel,toe,.76f),.052f,.032f),Ring(Vector3.Lerp(heel,toe,.92f),.046f,.024f),
                    Ring(toe,.031f,.015f),Ring(toe+V(0,-.006f,.002f),.009f,.010f));
                var tread=V(0,-.008f,-.026f);
                FittedShell(AsukaInk,18,Ring(heel+tread,.047f,.023f),
                    Ring(Vector3.Lerp(heel,toe,.2f)+tread,.050f,.025f),Ring(Vector3.Lerp(heel,toe,.45f)+tread,.045f,.019f),
                    Ring(Vector3.Lerp(heel,toe,.72f)+tread,.055f,.020f),Ring(toe+tread,.034f,.014f));
                var outer=side*Vector3.UnitX;
                Braid(AsukaRed,.0042f,Calf(.67f)+outer*.049f,Calf(.78f)+outer*.045f,
                    ankle+outer*.042f,Vector3.Lerp(heel,toe,.52f)+outer*.046f);
                var latch=ankle+outer*.044f-shin*.026f;
                Sweep(AsukaWine,16,Ring(latch,.015f,.017f),Ring(latch+outer*.005f,.015f,.017f));
                Sweep(AsukaSilver,16,Ring(latch+outer*.005f,.009f,.011f),Ring(latch+outer*.008f,.009f,.011f));
                var pack=heel+V(0,0,-.046f);
                FittedShell(0xa89cae,18,Ring(heel,.039f,.035f),Ring(pack,.046f,.030f),
                    Ring(pack+V(0,0,-.027f),.039f,.023f));
                for(int j=-1;j<=1;j+=2)
                {
                    var rail=heel+V(j*.038f,-.003f,-.060f);
                    Braid(Glow,.0057f,rail,Vector3.Lerp(heel,toe,.35f)+V(j*.041f,-.010f,-.054f),
                        Vector3.Lerp(heel,toe,.76f)+V(j*.045f,-.011f,-.044f));
                }
            }
        }
    }
}
