using UnityEngine;

public sealed partial class SalvageHarbor
{
    Mesh crackedGlass;
    public void BreakGlass(int lane)
    {
        if(lane<0||lane>=loads.Length)return;
        if(crackedGlass==null){
            var shards=new HarborCraft();
            Hoop(shards,.035f,.27f,.026f,Cord);
            for(int i=0;i<9;i++){
                float az=i*.699f;var p=P(Mathf.Cos(az)*.23f,.05f,Mathf.Sin(az)*.17f);
                shards.Face(p+P(-.062f,0,.01f),p+P(.052f,0,-.031f),p+P(.018f,.076f+(i%3)*.028f,0),C(i%2==0?"74BDA5":"B5D5B5"));
            }
            crackedGlass=Store("Broken float and rope",shards);
        }
        foreach(var item in loads[lane]){
            var mf=item.GetComponent<MeshFilter>();
            if(mf.sharedMesh==goods[0]){mf.sharedMesh=crackedGlass;break;}
        }
    }

    void BuildBay()
    {
        // The shore is assembled in successive paper-like silhouettes. Depth is real:
        // parallax, hull rotation and clickable holds all share the same camera.
        var sky=new HarborCraft();
        Color32 peach=C("EEDBBA");
        sky.Quad(P(-60,-13,29),P(-60,16,29),P(60,16,29),P(60,-13,29),peach);
        sky.Taper(P(6.8f,.35f,25),P(6.8f,.35f,24.95f),1.37f,1.37f,C("F6E4B7"),48);
        for(int i=0;i<3;i++){
            float x=-10f+i*6.15f,y=2.55f+(i%2)*.60f,z=18+i;
            Cloud(sky,x,y,z,1.15f+i*.24f);
        }
        Finish("Evening sky, sun and clouds",sky,world.transform,flat);
        var hills=new HarborCraft();
        Ridge(hills,16.8f,new[]{.60f,1.10f,.72f,1.05f,2.02f,1.43f,.71f,.52f,.84f,1.24f,1.03f,.74f,1.81f,2.24f,1.64f,1.12f,.91f,.53f,.75f,.57f,.36f},C("C0BBA3"),37,-19);
        Ridge(hills,14.0f,new[]{.37f,.65f,.85f,.51f,.68f,1.13f,1.34f,.72f,.46f,.34f,.51f,.83f,.70f,1.21f,1.46f,1.08f,.62f,.50f,.30f,.18f,.19f},C("99ABA1"),34,-18);
        Ridge(hills,10.3f,new[]{.17f,.27f,.51f,1.07f,1.24f,.85f,.78f,.44f,.29f,.14f,.046f,.07f,.08f,.36f,.49f,.43f,.71f,.74f,.56f,.37f,.29f},C("739790"),30,-15);
        Ridge(hills,7.55f,new[]{.04f,.38f,.53f,.39f,.20f,.12f,.032f},C("608B81"),5.4f,4.92f);
        Finish("Layered tidal headlands",hills,world.transform,flat);
        var scenery=new HarborCraft();
        for(int i=0;i<45;i++){
            float xx=-13+i*.20f;
            float edge=Mathf.Lerp(.48f,.10f,(xx+13)/9f);
            Fir(scenery,xx,edge,9.0f+Mathf.Sin(i*12)*.20f,.28f+.43f*(.5f+.5f*Mathf.Sin(i*33.491f)),C(i%3==0?"527E76":"688A7D"));
        }
        for(int i=0;i<12;i++)Fir(scenery,7.20f+i*.22f,.34f,7.7f+i%3*.14f,.40f+.26f*Mathf.Sin(i*4),C("64867B"));
        // Light station on the outer headland, with its keeper's cottage.
        float lx=6.43f,lz=7.44f;
        scenery.Taper(P(lx,.35f,lz),P(lx,1.46f,lz),.27f,.19f,Milk,12);
        scenery.Taper(P(lx,1.03f,lz),P(lx,1.30f,lz),.239f,.209f,Red,12);
        scenery.Taper(P(lx,1.45f,lz),P(lx,1.51f,lz),.285f,.285f,Iron,12);
        scenery.Taper(P(lx,1.51f,lz),P(lx,1.76f,lz),.165f,.165f,Gold,10);
        for(int i=0;i<5;i++){
            float w=i*Mathf.PI*.4f;
            scenery.Rod(P(lx+Mathf.Sin(w)*.17f,1.51f,lz+Mathf.Cos(w)*.17f),P(lx+Mathf.Sin(w)*.17f,1.77f,lz+Mathf.Cos(w)*.17f),.016f,Iron);
        }
        scenery.Taper(P(lx,1.76f,lz),P(lx,1.99f,lz),.257f,.021f,Red,12);
        scenery.Rod(P(lx,1.97f,lz),P(lx,2.075f,lz),.013f,Iron);
        for(int i=0;i<2;i++)scenery.Box(P(lx,.65f+i*.53f,lz-.233f),P(.05f,.11f,.02f),Iron);
        Cottage(scenery,7.22f,.36f,7.55f,.78f);
        Cottage(scenery,-7.5f,.11f,7.4f,1.11f);Cottage(scenery,-8.68f,.13f,7.49f,.84f);
        for(int i=0;i<8;i++)scenery.Rod(P(-9.3f+i*.43f,-.07f,6.96f),P(-9.3f+i*.43f,.25f,6.96f),.047f,Timber);
        scenery.Box(P(-7.86f,.27f,7.03f),P(3.04f,.085f,.27f),Oak);
        // Lobster buoy and daymark flanking the foreground vessel.
        Buoy(scenery,-7.11f,-1.08f,.68f,Red);
        Buoy(scenery,6.90f,2.50f,.77f,C("CCA24F"));
        Finish("Lighthouse, fishing sheds and channel marks",scenery,world.transform);

        var gulls=new HarborCraft();
        for(int i=0;i<5;i++){
            float xx=-2.5f+i*.52f,yy=2.85f+Mathf.Sin(i*2)*.16f,zz=9.2f;
            float s=.7f-i*.052f;
            gulls.Face(P(xx,yy,zz),P(xx-.30f*s,yy+.093f*s,zz+.017f),P(xx-.13f*s,yy+.13f*s,zz),C("728D88"));
            gulls.Face(P(xx,yy,zz),P(xx+.084f*s,yy+.105f*s,zz+.017f),P(xx+.25f*s,yy+.066f*s,zz),C("718A84"));
        }
        birdFlock=Finish("Terns circling above the point",gulls,world.transform,flat);
        BuildWater();
        var wakes=new HarborCraft();
        for(int i=0;i<107;i++){
            float x=-11+Mathf.Repeat(Mathf.Sin(i*113.2f)*437.11f,22);
            float z=-7+Mathf.Repeat(Mathf.Sin(i*13.9f)*55.37f,16.8f);
            float y=.062f+.02f*Mathf.Sin(i*53.3f),l=.11f+Mathf.Repeat(i*.097f,.44f);
            wakes.Quad(P(x-l,y,z),P(x-l*.1f,y,z+.035f),P(x+l,y,z),P(x+.07f,y,z-.016f),C(i%4==0?"AEC5AD":"91B5A8"));
        }
        for(int i=0;i<27;i++){
            float xx=-5.80f+i*.445f,z=-1.05f-(.28f+.12f*Mathf.Sin(i*5.6f))*(1-Mathf.Abs(i-13)/15f);
            wakes.Quad(P(xx,.098f,z),P(xx+.34f,.099f,z+.025f),P(xx+.58f,.092f,z+.008f),P(xx+.22f,.093f,z-.06f),C("BDCCB2"));
        }
        waterTrails=Finish("Torn lines of foam",wakes,world.transform,flat);
        var wash=new HarborCraft();
        for(int i=0;i<13;i++){
            float xx=-.28f+i*.094f, yy=.16f+.72f*Mathf.Abs(Mathf.Sin(i*4.4f)), zz=-.6f+i%4*.31f;
            Color32 foam=C(i%3==0?"C0D4C5":"E3E4CA");
            wash.Face(P(xx-.081f,0,zz),P(xx+.09f+yy*.33f,yy,zz),P(xx+.10f,0,zz+.05f),foam);
            wash.Ellipsoid(P(xx+.1f+yy*.38f,yy+.13f,zz),P(.033f,.067f,.033f),foam,6,3);
        }
        splash=Finish("Bow wash",wash,world.transform,flat);splash.SetActive(false);
        var quay=new HarborCraft();
        for(int i=0;i<6;i++){
            float xx=6.47f+i*.60f;quay.Box(P(xx,.57f,.15f),P(.56f,.18f,1.94f),i%2==0?Oak:Timber);
            if(i%2==0)foreach(float zz in new[]{-.64f,.89f}){
                quay.Rod(P(xx-.14f,-.38f,zz),P(xx-.14f,.96f,zz),.101f,Timber,9);
                quay.Rod(P(xx-.14f,.86f,zz),P(xx-.14f,.97f,zz),.108f,Cream,9);
            }
        }
        quay.Box(P(8,.45f,-.78f),P(3.62f,.15f,.13f),C("815941"));
        Crew(quay,P(7.85f,.67f,-.40f),1.03f,Red);
        pier=Finish("Home pier and waiting keeper",quay,world.transform);
        pier.transform.localPosition=P(8,0,0);
    }

    void BuildWater()
    {
        const int columns=42,rows=30;
        var geo=new HarborCraft();
        Color32[] palette={C("548A87"),C("5E9290"),C("679B95"),C("629790"),C("689A94"),C("6EA099")};
        Vector3 Sample(int col,int row){
            float xx=-26+col*1.24f,zz=-13+row*.95f;
            float offsetX=.27f*Mathf.Sin(col*13.1f+row*61.7f);
            float offsetZ=.19f*Mathf.Sin(col*9.37f-row*3.72f);
            return P(xx+offsetX,0,zz+offsetZ);
        }
        for(int row=0;row<rows;row++)for(int col=0;col<columns;col++){
            Vector3 a=Sample(col,row),b=Sample(col+1,row),c=Sample(col+1,row+1),d=Sample(col,row+1);
            int noise=(col*31+row*17+col*row*3)%palette.Length;
            Color32 first=Color32.Lerp(palette[noise],C("A5B6A4"),Mathf.Clamp01((a.z-3)/21f));
            Color32 second=Color32.Lerp(first,palette[(noise+2)%6],.22f);
            if((row+col)%2==0){geo.Face(a,c,b,first);geo.Face(a,d,c,second);}
            else{geo.Face(a,d,b,first);geo.Face(b,d,c,second);}
        }
        waterMesh=Store("Triangulated swell",geo);waterMesh.MarkDynamic();
        Place("Tidal water",waterMesh,world.transform,flat);
        waterBasis=waterMesh.vertices;waterEdit=new Vector3[waterBasis.Length];
        AnimateWater(0);
    }
    void AnimateWater(float t)
    {
        for(int i=0;i<waterEdit.Length;i++){
            var v=waterBasis[i];
            v.y=.055f*Mathf.Sin(v.x*.83f+v.z*1.46f+t*1.48f)+.036f*Mathf.Sin(v.x*.46f-v.z*1.1f+t*.92f);
            waterEdit[i]=v;
        }
        waterMesh.vertices=waterEdit;
    }
    static void Ridge(HarborCraft a,float z,float[] heights,Color32 c,float length,float x0)
    {
        for(int i=1;i<heights.Length;i++){
            float x=x0+(i-1)*length/(heights.Length-1),x1=x0+i*length/(heights.Length-1);
            a.Quad(P(x,-.14f,z),P(x,heights[i-1],z),P(x1,heights[i],z),P(x1,-.14f,z),c);
        }
    }
    static void Cloud(HarborCraft a,float x,float y,float z,float s)
    {
        var col=C("F6E9CC");
        a.Ellipsoid(P(x,y,z),P(1.06f,.145f,.22f)*s,col,12,4);
        a.Ellipsoid(P(x-.12f*s,y+.090f*s,z),P(.48f,.23f,.21f)*s,col,11,4);
        a.Ellipsoid(P(x+.48f*s,y+.074f*s,z),P(.32f,.157f,.18f)*s,col,10,4);
    }
    static void Fir(HarborCraft a,float x,float y,float z,float h,Color32 c)
    {
        a.Taper(P(x,y,z),P(x,y+h,z),h*.205f,.0f,c,5);
        a.Taper(P(x,y+h*.28f,z),P(x,y+h*1.1f,z),h*.159f,.0f,c,5);
    }
    static void Cottage(HarborCraft a,float x,float y,float z,float s)
    {
        Vector3 Q(float dx,float dy,float dz)=>P(x+dx*s,y+dy*s,z+dz*s);
        a.Box(Q(0,.22f,0),P(.93f,.43f,.54f)*s,Cream);
        a.Quad(Q(-.54f,.43f,-.35f),Q(-.54f,.66f,.0f),Q(.54f,.66f,0),Q(.54f,.43f,-.35f),Red);
        a.Quad(Q(.54f,.43f,.35f),Q(.54f,.66f,.0f),Q(-.54f,.66f,.0f),Q(-.54f,.43f,.35f),C("9C5944"));
        a.Box(Q(-.23f,.17f,-.277f),P(.13f,.30f,.03f)*s,Iron);
        a.Box(Q(.16f,.25f,-.282f),P(.17f,.14f,.031f)*s,Ocean);
    }
    static void Buoy(HarborCraft a,float x,float z,float s,Color32 c)
    {
        Vector3 Q(float y)=>P(x,y*s,z);
        a.Taper(Q(-.06f),Q(.21f),.20f*s,.28f*s,c,9);
        a.Taper(Q(.21f),Q(.485f),.28f*s,.078f*s,c,9);
        a.Rod(Q(.47f),Q(1.12f),.033f*s,Iron,7);
        a.Ring(Q(1.0f),Vector3.back,.085f*s,.023f*s,c,9);
    }
}
