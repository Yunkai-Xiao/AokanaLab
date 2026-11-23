using UnityEngine;

public sealed partial class SalvageHarbor
{
    static readonly Color32 Brass=C("DDA64B"),Gold=C("EAC96F"),Bronze=C("986136"),Iron=C("31494A"),
        Cream=C("F7E4AC"),Milk=C("FAECCE"),Red=C("CA5A43"),Timber=C("9C6549"),Oak=C("BE8E5D"),
        Ocean=C("377A7A"),Blue=C("397888"),Dark=C("253F43"),Cord=C("D8BE88");

    static void Lathe(HarborCraft a,float[] heights,float[] radii,Color32[] cs,int sides=16)
    {
        for(int i=0;i<heights.Length-1;i++)
            a.Taper(P(0,heights[i],0),P(0,heights[i+1],0),radii[i],radii[i+1],cs[Mathf.Min(i,cs.Length-1)],sides);
    }
    static void Hoop(HarborCraft a,float y,float radius,float wire,Color32 color)
        =>a.Ring(P(0,y,0),Vector3.up,radius,wire,color,18);
    static void Disk(HarborCraft a,float y,float z,float r,float thickness,Color32 c,int sides=22)
        =>a.Taper(P(0,y,z),P(0,y,z-thickness),r,r,c,sides);
    static void FaceRim(HarborCraft a,float y,float z,float radius,float tube,Color32 c)
        =>a.Ring(P(0,y,z),Vector3.back,radius,tube,c,24);

    HarborCraft BuildGood(int k)
    {
        var a=new HarborCraft();
        switch(k)
        {
            case 0: // Netted glass float, green with a curved specular highlight.
                a.Ellipsoid(P(0,.32f,0),P(.36f,.32f,.32f),C("67BCA2"),16,8);
                Hoop(a,.16f,.30f,.019f,Cord); Hoop(a,.45f,.325f,.019f,Cord);
                for(int i=0;i<8;i++){
                    float w=i*Mathf.PI/4,n=w+.26f;
                    Vector3 p=P(Mathf.Cos(w)*.14f,.035f,Mathf.Sin(w)*.14f),q=P(Mathf.Cos(n)*.34f,.30f,Mathf.Sin(n)*.30f);
                    a.Rod(p,q,.016f,Cord,5); a.Rod(q,P(Mathf.Cos(w)*.13f,.60f,Mathf.Sin(w)*.13f),.016f,Cord,5);
                }
                a.Ring(P(0,.66f,0),Vector3.back,.054f,.017f,Bronze,10);
                a.Ellipsoid(P(-.134f,.44f,-.246f),P(.064f,.030f,.014f),Cream,8,4);break;
            case 1:
                Lathe(a,new[]{.015f,.09f,.43f,.52f},new[]{.20f,.22f,.31f,.335f},new[]{Gold,Milk,Milk});
                Hoop(a,.51f,.318f,.024f,Gold);Hoop(a,.225f,.257f,.028f,Blue);
                a.Taper(P(0,.52f,0),P(0,.528f,0),.29f,.29f,C("AA9168"),20);
                a.Ring(P(.32f,.31f,0),Vector3.back,.16f,.043f,Milk,16);
                for(int i=0;i<8;i++){float w=i*.785f;a.Ellipsoid(P(.27f*Mathf.Cos(w),.31f,.27f*Mathf.Sin(w)),P(.035f,.036f,.035f),Blue,6,4);}
                break;
            case 2:
            case 4:
                bool compass=k==4;float center=.32f;
                Disk(a,center,.11f,.337f,.16f,compass?Iron:Bronze);
                Disk(a,center,-.045f,.323f,.029f,Gold);Disk(a,center,-.076f,.27f,.021f,compass?C("5C847A"):Cream);
                FaceRim(a,center,-.105f,.28f,.022f,Brass);
                for(int i=0;i<12;i++)
                {
                    float w=i*Mathf.PI/6,r=.226f,len=i%3==0?.047f:.020f;
                    a.Rod(P(Mathf.Sin(w)*r,center+Mathf.Cos(w)*r,-.109f),P(Mathf.Sin(w)*(r-len),center+Mathf.Cos(w)*(r-len),-.109f),.008f,compass?Milk:Dark,4);
                }
                if(compass){
                    a.Face(P(.045f,center,-.12f),P(-.071f,center+.219f,-.12f),P(-.04f,center,-.12f),Red);
                    a.Face(P(-.041f,center,-.12f),P(.062f,center-.213f,-.12f),P(.039f,center,-.12f),Milk);
                    a.Box(P(.0f,.014f,.04f),P(.48f,.042f,.22f),Iron);
                }else{
                    a.Rod(P(0,center,-.118f),P(.14f,center+.12f,-.118f),.013f,Dark,6);
                    a.Rod(P(0,center,-.119f),P(-.080f,center+.082f,-.119f),.020f,Dark,6);
                    a.Box(P(0,.651f,0),P(.09f,.070f,.08f),Brass);
                    a.Ring(P(0,.709f,0),Vector3.back,.055f,.014f,Bronze,12);
                }
                a.Ellipsoid(P(0,center,-.13f),P(.023f,.023f,.019f),Gold,8,4);break;
            case 3:
                Lathe(a,new[]{.055f,.10f,.145f,.26f,.44f,.51f,.55f},new[]{.36f,.35f,.28f,.21f,.18f,.12f,.057f},
                    new[]{Bronze,Gold,Brass,Brass,Gold,Brass});
                Hoop(a,.12f,.32f,.021f,Gold);
                a.Ring(P(0,.611f,0),Vector3.back,.072f,.027f,Iron,12);
                a.Ellipsoid(P(.03f,.046f,-.06f),P(.062f,.045f,.057f),Iron);break;
            case 5:
                for(int i=0;i<4;i++)
                {
                    float x=i%2==0?-.22f:.21f,z=i<2?-.09f:.13f;int count=3+(i%3);
                    for(int h=0;h<count;h++){
                        var b=P(x,.02f+h*.071f,z);
                        a.Taper(b,b+Vector3.up*.061f,.211f,.212f,h%2==0?Gold:Brass,14);
                    }
                }
                a.Box(P(0,.026f,.04f),P(.93f,.042f,.51f),Timber);break;
            case 6:
                a.Rod(P(0,.103f,0),P(0,.56f,0),.044f,Iron);
                a.Ring(P(0,.626f,0),Vector3.back,.071f,.027f,Iron,14);
                a.Rod(P(-.19f,.451f,0),P(.19f,.451f,0),.037f,C("537576"));
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 r=P(s*.21f,.15f,0),end=P(s*.366f,.258f,0);
                    a.Rod(P(0,.099f,0),r,.049f,Iron);
                    a.Rod(r,end,.040f,Iron);
                    a.Face(P(s*.26f,.25f,-.030f),P(s*.393f,.365f,-.030f),P(s*.38f,.186f,-.030f),Iron);
                }
                a.Rod(P(-.047f,.28f,-.04f),P(.044f,.33f,-.04f),.019f,Cord);break;
            case 7:
                a.Box(P(0,.218f,0),P(.82f,.42f,.45f),Timber);
                a.Box(P(0,.46f,0),P(.83f,.12f,.47f),Oak);
                a.Box(P(0,.542f,0),P(.75f,.05f,.39f),Oak);
                foreach(float x in new[]{-.27f,.27f}){
                    a.Box(P(x,.275f,-.239f),P(.082f,.53f,.025f),Bronze);
                    a.Box(P(x,.568f,0),P(.082f,.033f,.392f),Brass);
                    a.Box(P(x,.105f,-.26f),P(.033f,.033f,.012f),Gold);
                }
                a.Box(P(0,.312f,-.25f),P(.13f,.16f,.031f),Brass);
                a.Box(P(0,.31f,-.27f),P(.021f,.052f,.008f),Dark);break;
            case 8:
                Lathe(a,new[]{.018f,.076f,.22f,.39f,.51f,.56f,.65f,.69f},new[]{.17f,.21f,.30f,.285f,.15f,.115f,.125f,.16f},new[]{Blue,Milk,C("79AFB6"),Milk,Milk,Blue,Milk});
                Hoop(a,.265f,.297f,.023f,Blue);Hoop(a,.427f,.25f,.017f,Blue);
                for(int i=0;i<8;i++){float w=i*Mathf.PI/4;a.Ellipsoid(P(.292f*Mathf.Cos(w),.345f,.28f*Mathf.Sin(w)),P(.037f,.043f,.032f),Blue,6,4);}
                break;
            case 9:
                a.Box(P(0,.044f,0),P(.83f,.085f,.51f),Timber);
                for(int h=0;h<2;h++){
                    float y=.1f+h*.37f;
                    foreach(float z in new[]{-.24f,.24f})a.Rod(P(-.43f,y,z),P(.43f,y,z),.025f,Iron);
                    foreach(float x in new[]{-.42f,.42f})a.Rod(P(x,y,-.24f),P(x,y,.24f),.025f,Iron);
                }
                for(int i=0;i<=6;i++){
                    float x=-.42f+i*.14f;
                    foreach(float z in new[]{-.24f,.24f})a.Rod(P(x,.07f,z),P(x,.48f,z),.011f,Ocean,5);
                    a.Rod(P(x,.48f,-.24f),P(x,.48f,.24f),.011f,Ocean,5);
                }
                a.Ellipsoid(P(0,.17f,-.02f),P(.20f,.075f,.17f),Red);
                foreach(int s in new[]{-1,1}){
                    a.Rod(P(s*.12f,.17f,-.08f),P(s*.27f,.15f,-.16f),.031f,Red);
                    a.Ellipsoid(P(s*.26f,.16f,-.17f),P(.058f,.047f,.052f),Red);
                }break;
        }
        return a;
    }
}
