using System;
using System.Numerics;

namespace FC.Core
{
    public static partial class PracticeFlyer
    {
        private sealed partial class Figure
        {
            // Each cutting line is the valley between two locks. The lower edge is part of
            // the crown mesh itself, so the forehead stays continuous as the camera orbits it.
            private static readonly float[] AsukaPartLines =
            {
                -3.141593f,-2.46f,-1.85f,-1.30f,-.90f,-.63f,-.36f,.14f,.37f,.70f,1.02f,1.42f,1.86f,2.46f,3.141593f
            };
            private static readonly float[] AsukaHairline =
            {
                2.08f,2.01f,1.91f,1.69f,1.63f,1.38f,1.06f,1.43f,1.14f,1.43f,1.63f,1.78f,1.94f,2.02f,2.08f
            };
            private static readonly float[] AsukaTipLatitude =
            {
                2.20f,2.25f,2.30f,2.07f,1.80f,1.49f,1.72f,1.61f,1.47f,1.87f,2.12f,2.29f,2.26f,2.22f
            };
            private static readonly float[] AsukaTipPart =
            {
                .58f,.36f,.47f,.70f,.28f,.69f,.52f,.26f,.62f,.71f,.32f,.43f,.65f,.56f
            };

            private int AsukaHairstyle()
            {
                AsukaCrown();
                // A few independently falling filaments break the clean edge of the main bangs.
                AsukaSilk(V(.075f,.13f,.091f), V(.094f,.115f,.130f), V(.100f,.040f,.131f),
                    V(.076f,.009f,.137f), .0025f, .0010f, 0xe68b86, Vector3.UnitZ, 0f);
                AsukaSilk(V(-.045f,.151f,.101f), V(-.038f,.115f,.149f), V(-.028f,.063f,.151f),
                    V(-.039f,.039f,.143f), .0022f, .0010f, 0xf4a39b, Vector3.UnitZ, 0f);
                // The central curtain divides into a heavy swept lock and two finer
                // ends. They leave the brow on different arcs instead of a comb edge.
                AsukaSilk(V(.015f,.179f,.052f), V(.049f,.141f,.148f), V(.030f,.045f,.155f),
                    V(.006f,.007f,.144f), .0120f,.0018f,0xf5a096,Vector3.UnitZ,0f);
                AsukaSilk(V(-.022f,.176f,.060f), V(-.009f,.104f,.158f), V(.004f,.055f,.158f),
                    V(-.016f,-.002f,.145f),.0064f,.0016f,0xf8aaa1,Vector3.UnitZ,0f);
                AsukaSilk(V(-.070f,.146f,.070f), V(-.096f,.112f,.130f), V(-.076f,.055f,.136f),
                    V(-.069f,.024f,.129f),.0031f,.0012f,0xf9a29c,Vector3.UnitZ,0f);
                int fringeEnd = Vertices.Count;
                AsukaLooseHair(-1);
                AsukaLooseHair(1);
                AsukaSideTail();
                // The single arcing cowlick splits just above its root.
                AsukaSilk(V(.008f,.189f,-.005f), V(.015f,.231f,-.011f), V(-.027f,.317f,-.025f),
                    V(-.113f,.267f,-.025f), .0054f,.0019f,0xf29b97,Vector3.UnitZ,.035f);
                AsukaSilk(V(.009f,.187f,-.009f), V(.036f,.250f,-.017f), V(.020f,.280f,-.028f),
                    V(-.014f,.301f,-.037f), .0038f,.0015f,0xe8938c,Vector3.UnitZ,.045f);
                return fringeEnd;
            }

            private void AsukaCrown()
            {
                const int rows=17, columns=10;
                for (int piece=0; piece<AsukaTipLatitude.Length; piece++)
                {
                    float a0=AsukaPartLines[piece], a1=AsukaPartLines[piece+1];
                    var previous=new Vertex[columns+1];
                    var next=new Vertex[columns+1];
                    for (int j=0; j<=rows; j++)
                    {
                        float t=j/(float)rows;
                        for (int i=0; i<=columns; i++)
                        {
                            float u=i/(float)columns;
                            float tip=AsukaTipPart[piece];
                            float lobe=u<tip ? u/tip : (1f-u)/(1f-tip);
                            lobe=(float)Math.Pow(lobe, u<tip ? .65f : .88f);
                            float rim=AsukaHairline[piece]*(1-u)+AsukaHairline[piece+1]*u;
                            rim+= (AsukaTipLatitude[piece]-rim)*lobe;
                            float phi = .014f + (rim-.014f)*t;
                            float a = a0 + (a1-a0)*u;
                            // The off-centre whorl turns before the cut falls over the brow.
                            a += .33f*Cos(a*.78f)*Sin(t*(float)Math.PI) + .19f*Sin(a)*(1f-t) - .085f*lobe*t*t;
                            if(piece==6) a += .14f*lobe*t*t;
                            float arch=Sin((float)Math.PI*u);
                            float loft=.007f*arch*Sin(phi) + .0016f*Sin(2f*a)*Sin(phi);
                            var n=V(Sin(phi)*Sin(a),Cos(phi),Sin(phi)*Cos(a));
                            var p=HeadCenter + V((.150f+loft)*n.X + .014f*Cos(phi)*Cos(phi),
                                .021f+(.174f+loft)*n.Y, -.005f+(.147f+loft)*n.Z);
                            var across=V(Cos(a),0,-Sin(a));
                            var normal=Vector3.Normalize(n - across*(.16f*Cos((float)Math.PI*u)));
                            float seam=(float)Math.Pow(1-arch,12)*Math.Min(1,t*2);
                            int colour=Shade(0xf6a09b,1-.19f*seam-.046f*(1-n.Y));
                            var uv=new Vector2(.03f+.94f*(a0+3.141593f+(a1-a0)*u)/Tau,.025f+.83f*phi/2.45f);
                            next[i]=new Vertex(p,colour,30,uv,normal);
                            if(i==0) continue;
                            if(j==0)
                            {
                                var top=new Vertex(HeadCenter+V(.014f,.195f,-.005f),0xe99393,30,uv,Vector3.UnitY);
                                Tri(top,next[i-1],next[i]);
                            }
                            else
                            {
                                Tri(previous[i-1],next[i-1],next[i]);
                                Tri(previous[i-1],next[i],previous[i]);
                            }
                        }
                        var swap=previous; previous=next; next=swap;
                    }
                }
            }

            // Closed lenticular sections keep a paper-thin, curved edge in profile and
            // a broad brushed surface head-on. The inner face falls into plum shadow.
            private void AsukaSilk(Vector3 p0,Vector3 p1,Vector3 p2,Vector3 p3,
                float width,float depth,int dye,Vector3 outward,float sway)
            {
                const int sides=10,steps=15;
                var previous=new Vertex[sides];
                var next=new Vertex[sides];
                float patch=.5f+.32f*Sin(21*p0.X+29*p0.Y+8*p3.X);
                for(int j=0;j<=steps;j++)
                {
                    float t=j/(float)steps, u=1f-t;
                    var centre=p0*(u*u*u)+p1*(3*u*u*t)+p2*(3*u*t*t)+p3*(t*t*t);
                    var tangent=Vector3.Normalize((p1-p0)*(u*u)+(p2-p1)*(2*t*u)+(p3-p2)*(t*t));
                    var guide=Vector3.Lerp(outward,Vector3.UnitY,.46f*t*sway);
                    var cross=Vector3.Cross(tangent,guide);
                    if(cross.LengthSquared()<.0001f) cross=Vector3.Cross(tangent,Vector3.UnitX);
                    var across=Vector3.Normalize(cross);
                    var normal=Vector3.Normalize(Vector3.Cross(across,tangent));
                    float shoulder=Math.Max(0,1f-t*t);
                    float scale=.008f+shoulder*(.042f+1.00f*Sin(2.68f*t));
                    float thick=depth*(.015f+shoulder*(.055f+.99f*Sin(2.8f*t)));
                    float wide=width*scale;
                    byte tag=sway<=0 ? (byte)30 : (byte)(160+Math.Round(t*t*60*sway));
                    for(int i=0;i<sides;i++)
                    {
                        float a=Tau*i/sides;
                        float x=Cos(a), z=Sin(a);
                        var pos=HeadCenter+centre+across*(wide*x)+normal*(thick*z);
                        var facing=Vector3.Normalize(normal*z + across*(x*thick/wide));
                        float back=Math.Max(0,-z);
                        float edge=(float)Math.Pow(Math.Abs(x),7);
                        float value=1.01f-.24f*back-.23f*edge+ .065f*Math.Max(0,z)*Sin(3.14f*t);
                        int colour=Shade(dye,value);
                        next[i]=new Vertex(pos,colour,tag,new Vector2(patch+width*2.5f*x,.035f+.92f*t),facing);
                    }
                    if(j>0)
                        for(int i=0;i<sides;i++)
                        {
                            int k=(i+1)%sides;
                            Tri(previous[i],next[i],next[k]); Tri(previous[i],next[k],previous[k]);
                        }
                    var swap=previous; previous=next; next=swap;
                }
            }

            private void AsukaLooseHair(int side)
            {
                float s=side;
                // Front locks sink towards the chest, then lift clear of the shoulders.
                var cheek=V(s*.7f,.14f,.70f);
                AsukaSilk(V(s*.088f,.148f,-.012f),V(s*.199f,.083f,-.018f),
                    V(s*.172f,-.056f,-.072f),V(s*.117f,-.173f,-.213f),.049f,.012f,0xc67985,cheek,.31f);
                AsukaSilk(V(s*.074f,.161f,-.039f),V(s*.173f,.110f,-.094f),
                    V(s*.177f,-.024f,-.100f),V(s*.146f,-.145f,-.288f),.061f,.016f,0xe99594,cheek,.40f);
                AsukaSilk(V(s*.105f,.139f,.062f), V(s*.171f,.065f,.098f), V(s*.142f,-.079f,.130f),
                    V(s*.091f,-.131f,.064f),.025f,.0075f,0xf7a49e,cheek,.08f);
                AsukaSilk(V(s*.132f,.092f,.043f), V(s*.186f,-.003f,.093f), V(s*.106f,-.155f,.090f),
                    V(s*.161f,-.239f,-.084f),.020f,.0058f,0xe98b90,cheek,.19f);
                AsukaSilk(V(s*.135f,.086f,.044f), V(s*.179f,-.052f,.128f), V(s*.116f,-.159f,.083f),
                    V(s*.137f,-.188f,.023f),.0041f,.0015f,0xffb5a8,cheek,.12f);

                // The nape forms a continuous fan, with outer coral locks crossing the
                // darker inner layer. The guides converge in groups before separating.
                for(int k=0;k<6;k++)
                {
                    float t=k/5f, a=1.40f+t*1.70f;
                    float stagger=Sin(2.4f*k+.60f*s);
                    float ridge=.032f*stagger;
                    var root=V(s*.101f*Sin(a),.137f+.012f*t,.095f*Cos(a)-.002f);
                    var comb=V(s*(.235f-.155f*t),.020f+.020f*t,-.049f-.20f*t);
                    var wave=V(s*(.178f-.15f*t+.05f*stagger),-.245f+.135f*t,-.345f-.13f*t);
                    var tip=V(s*(.345f-.315f*t+.027f*stagger),-.25f+.075f*t+ridge,-.83f-.105f*t+.13f*stagger);
                    int tint=k==0?0xf9a89c:k==1?0xc36e7c:k==2?0xf8a5a1:k==3?0xd17b8c:0xe18f94;
                    var outward=V(s*(.95f-.80f*t),.36f+.62f*t,.12f);
                    AsukaSilk(root,comb,wave,tip,.043f+.015f*t,.013f,tint,outward,.90f+.1f*t);
                    if(k==1 || k==4)
                        AsukaSilk(root,comb+V(s*.021f,0,.018f),wave+V(s*.070f,.041f,-.012f),
                            tip+V(s*.048f,.009f,-.08f),.009f,.0032f,0xf8b0a5,outward,1f);
                }
                AsukaSilk(V(s*.150f,.025f,-.018f), V(s*.182f,-.091f,.035f), V(s*.126f,-.251f,-.13f),
                    V(s*.281f,-.300f,-.57f),.028f,.006f,0xf7a29a,cheek,.72f);
            }

            private void AsukaSideTail()
            {
                var knot=V(-.148f,.099f,-.066f);
                // This tied section arches out of the knot before falling behind the ear.
                for (int i=0;i<4;i++)
                {
                    float t=i/3f;
                    var root=knot+V(-.006f,.013f*t,-.007f*t);
                    var crest=knot+V(-.111f,.089f-.028f*t,-.095f-.073f*t);
                    var fall=V(-.265f+.068f*t,-.147f+.050f*t,-.364f-.06f*t);
                    var tip=V(-.364f+.152f*t,-.121f-.045f*t,-.653f+.066f*Cos(i*2));
                    AsukaSilk(root,crest,fall,tip,.037f-.006f*t,.012f,
                        i==0?0xffb6a9:i==2?0xba6572:0xe78b8c,V(-.52f,.69f,.5f),.94f);
                }
                AsukaSilk(knot,knot+V(-.132f,.110f,-.043f),V(-.311f,-.081f,-.259f),
                    V(-.234f,-.225f,-.421f),.008f,.0026f,0xf6a29a,V(-.30f,.6f,.6f),.65f);
                AsukaBowLeaf(knot,V(-.044f,.055f,.010f),V(-.041f,.088f,.032f),V(-.083f,.103f,.039f),.028f);
                AsukaBowLeaf(knot,V(-.024f,-.010f,.046f),V(-.065f,-.033f,.084f),V(-.083f,-.069f,.067f),.037f);
                AsukaBowLeaf(knot,V(-.040f,-.017f,-.024f),V(-.083f,-.056f,-.093f),V(-.109f,-.085f,-.130f),.021f);
                Orb(HeadCenter+knot+V(-.007f,.001f,.010f),V(.014f,.013f,.014f),0xf3ecf6);
            }

            private void AsukaBowLeaf(Vector3 knot,Vector3 first,Vector3 second,Vector3 end,float width)
            {
                const int rows=14,cols=6;
                var previous=new Vertex[cols+1];
                var next=new Vertex[cols+1];
                for(int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows,u=1f-t;
                    var p=HeadCenter+knot+first*(3*u*u*t)+second*(3*t*t*u)+end*(t*t*t);
                    var tangent=Vector3.Normalize(first*(u*u)+(second-first)*(2*u*t)+(end-second)*(t*t));
                    var n=Vector3.Normalize(V(-.46f+.12f*t,.16f,.87f));
                    var across=Vector3.Normalize(Vector3.Cross(tangent,n));
                    float body=Sin((float)Math.PI*t);
                    for(int i=0;i<=cols;i++)
                    {
                        float v=2f*i/cols-1f;
                        bool lower=end.Y<0;
                        float w=.03f+.12f*u+body*(.66f+.64f*t)+(lower ? .37f*t*t : 0);
                        float hem=lower ? width*(.42f*Math.Abs(v)-.20f*v)*t*t*t : 0f;
                        var pos=p+tangent*hem+across*(width*w*v)+n*(body*width*(.28f*(1-Math.Abs(v))+.17f*v));
                        var normal=Vector3.Normalize(n+across*(.37f*v));
                        int colour=v<-.35f ? 0xd4cede : v<0f ? 0xb9acc9 : v<.34f ? 0xe3deee : 0xfffbfa;
                        next[i]=new Vertex(pos,colour,30,default,normal);
                        if(j==0 || i==0) continue;
                        Tri(previous[i-1],next[i-1],next[i]); Tri(previous[i-1],next[i],previous[i]);
                    }
                    var swap=previous;previous=next;next=swap;
                }
            }
        }
    }
}
