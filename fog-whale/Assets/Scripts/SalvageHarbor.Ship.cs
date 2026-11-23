using UnityEngine;

public sealed partial class SalvageHarbor
{
    void BuildShip()
    {
        var a=new HarborCraft();
        float[] x={-6.14f,-5.87f,-5.24f,-3.9f,-1.4f,1.45f,3.86f,4.80f,5.58f,6.12f,6.30f};
        float[] width={.49f,.97f,1.13f,1.16f,1.17f,1.14f,1.04f,.92f,.66f,.32f,.048f};
        float[] loft={.12f,.09f,.04f,.01f,0,0,.02f,.06f,.13f,.23f,.32f};
        float[] level={-.37f,-.02f,.32f,.46f,.82f,.875f,1.047f,1.135f,1.16f};
        float[] scale={.45f,.68f,.84f,.92f,.978f,.986f,1,1.006f,.99f};
        Color32[] colors={C("864F41"),C("B95D46"),C("BC654B"),C("315753"),Cream,C("315B56"),C("923F31"),Oak};
        Vector3 Knot(int i,int h,int side)=>P(x[i],level[h]+loft[i],side*width[i]*scale[h]);
        for(int i=0;i<x.Length-1;i++){
            for(int h=0;h<level.Length-1;h++){
                a.Quad(Knot(i,h,-1),Knot(i,h+1,-1),Knot(i+1,h+1,-1),Knot(i+1,h,-1),colors[h]);
                a.Quad(Knot(i,h,1),Knot(i+1,h,1),Knot(i+1,h+1,1),Knot(i,h+1,1),colors[h]);
            }
            int top=level.Length-1;
            a.Quad(Knot(i,top,1),Knot(i+1,top,1),Knot(i+1,top,-1),Knot(i,top,-1),C("C89B64"));
            a.Quad(Knot(i,0,-1),Knot(i+1,0,-1),Knot(i+1,0,1),Knot(i,0,1),Dark);
        }
        for(int h=0;h<level.Length-1;h++){
            a.Quad(Knot(0,h,1),Knot(0,h+1,1),Knot(0,h+1,-1),Knot(0,h,-1),colors[h]);
            int j=x.Length-1;
            a.Quad(Knot(j,h,-1),Knot(j,h+1,-1),Knot(j,h+1,1),Knot(j,h,1),colors[h]);
        }
        for(int j=0;j<5;j++){
            float lane=Lanes[j];
            a.Box(P(lane,1.189f,CargoZ),P(1.66f,.053f,1.03f),C("997343"));
            for(int n=0;n<5;n++)
                a.Box(P(lane-.64f+n*.32f,1.222f,CargoZ),P(.292f,.025f,.97f),n%2==0?C("C39961"):C("BE905A"));
            a.Box(P(lane,1.239f,-.68f),P(1.62f,.04f,.061f),Cream);
            for(int mark=0;mark<=j;mark++){
                a.Box(P(lane+(mark-j*.5f)*.091f,.974f,-1.159f+.025f*Mathf.Abs(j-1)),P(.043f,.075f,.012f),Cream);
            }
        }
        // Wheelhouse: plank sides, mullioned glass, red stack and an eye-level lamp.
        a.Box(P(-5.10f,1.72f,.07f),P(1.48f,1.04f,1.47f),C("E3C492"));
        a.Box(P(-5.10f,2.30f,.07f),P(1.43f,.43f,1.39f),Milk);
        for(int i=0;i<3;i++){
            float xx=-5.54f+i*.44f;
            a.Box(P(xx,2.31f,-.644f),P(.328f,.309f,.035f),C("31595F"));
            a.Box(P(xx-.07f,2.34f,-.67f),P(.08f,.24f,.016f),C("719699"));
        }
        a.Box(P(-4.38f,2.30f,.08f),P(.035f,.3f,1.05f),C("486D70"));
        a.Box(P(-4.36f,2.30f,.08f),P(.055f,.33f,.08f),Cream);
        a.Box(P(-5.13f,2.552f,.04f),P(1.71f,.115f,1.63f),C("334E4E"));
        a.Box(P(-5.13f,2.611f,.04f),P(1.60f,.045f,1.54f),Red);
        a.Box(P(-5.48f,1.72f,-.687f),P(.43f,.81f,.057f),C("935E3D"));
        a.Box(P(-5.48f,1.86f,-.724f),P(.24f,.255f,.025f),C("456B6A"));
        a.Box(P(-5.31f,1.68f,-.726f),P(.044f,.045f,.033f),Gold);
        a.Ring(P(-4.76f,1.71f,-.716f),Vector3.back,.206f,.057f,Milk,16);
        for(int i=0;i<4;i++){
            float az=i*Mathf.PI*.5f;
            var center=P(-4.76f,1.71f,-.727f);
            Vector3 dir=P(Mathf.Cos(az),Mathf.Sin(az),0);
            a.Rod(center+dir*.168f,center+dir*.244f,.055f,Red,7);
        }
        a.Taper(P(-5.41f,2.62f,.24f),P(-5.49f,3.29f,.24f),.195f,.178f,Red,14);
        a.Taper(P(-5.49f,3.24f,.24f),P(-5.51f,3.43f,.24f),.188f,.189f,Dark,14);
        a.Taper(P(-5.47f,3.07f,.24f),P(-5.48f,3.13f,.24f),.19f,.19f,Cream,14);
        a.Rod(P(-4.72f,2.60f,.32f),P(-4.72f,3.47f,.32f),.025f,Oak);
        a.Rod(P(-4.92f,3.19f,.32f),P(-4.44f,3.19f,.32f),.026f,Oak);
        a.Rod(P(-4.94f,2.63f,.30f),P(-4.72f,3.33f,.32f),.009f,Cord,4);
        a.Ellipsoid(P(-4.48f,2.72f,-.41f),P(.077f,.09f,.076f),Gold,8,5);
        // Portal crane at the far rail leaves the entire working deck visible.
        Color32 crane=C("D1A34E"),shade=C("98703D");
        foreach(float xx in new[]{-4.23f,4.64f}){
            a.Box(P(xx,1.26f,.64f),P(.42f,.12f,.42f),Iron);
            a.Rod(P(xx,1.27f,.64f),P(xx,3.91f,.64f),.088f,crane,8);
            a.Rod(P(xx+(xx>0?.43f:-.43f),1.27f,.51f),P(xx,3.42f,.66f),.066f,shade,8);
            a.Box(P(xx,3.75f,.64f),P(.27f,.26f,.24f),shade);
            a.Box(P(xx,2.17f,.63f),P(.21f,.066f,.205f),Cream);
        }
        a.Box(P(.18f,3.89f,.65f),P(9.28f,.105f,.19f),shade);
        a.Box(P(.18f,4.22f,.65f),P(9.36f,.11f,.245f),crane);
        for(int i=0;i<13;i++){
            float xx=-4.39f+i*.705f;
            a.Rod(P(xx,3.92f,.65f),P(xx+.35f,4.19f,.65f),.034f,crane,6);
            a.Rod(P(xx+.35f,4.19f,.65f),P(xx+.70f,3.92f,.65f),.034f,crane,6);
        }
        // Outboard rubbing strake, rivets and tires tied to the gunwale.
        for(int i=0;i<35;i++){
            float xx=-5.13f+i*.29f;
            float depth=1.129f-.032f*Mathf.Max(0,xx-1)-.09f*Mathf.Max(0,xx-3.8f);
            a.Ellipsoid(P(xx,.68f,-depth),P(.019f,.020f,.016f),C("92A49A"),5,3);
        }
        for(int i=0;i<5;i++){
            float xx=-4.55f+i*1.95f;
            float depth=1.15f-.05f*Mathf.Max(0,xx-1);
            a.Rod(P(xx-.089f,1.17f,-depth+.02f),P(xx,.84f,-depth-.048f),.019f,Cord,5);
            a.Ring(P(xx,.674f,-depth-.059f),Vector3.back,.166f,.057f,C("283D3C"),14);
        }
        for(int i=0;i<2;i++){
            float xx=5.0f+i*.39f;
            a.Rod(P(xx,1.28f,-.31f),P(xx,1.56f,-.31f),.055f,Iron);
            a.Box(P(xx,1.55f,-.31f),P(.185f,.057f,.108f),Iron);
        }
        // Winch drum, flanges, handwheel and wound layers of cable.
        float wx=5.0f;
        a.Box(P(wx,1.30f,.22f),P(.75f,.17f,.62f),Iron);
        a.Rod(P(wx-.26f,1.58f,.21f),P(wx+.26f,1.58f,.21f),.169f,Timber,14);
        for(int i=0;i<7;i++)a.Ring(P(wx-.22f+i*.073f,1.58f,.21f),Vector3.right,.17f,.020f,Cord,14);
        foreach(float off in new[]{-.30f,.30f})
            a.Rod(P(wx+off-.025f,1.58f,.21f),P(wx+off+.025f,1.58f,.21f),.23f,Iron,14);
        a.Ring(P(wx+.40f,1.57f,.21f),Vector3.right,.15f,.021f,Red,12);
        a.Rod(P(4.9f,1.76f,.22f),P(4.66f,3.76f,.55f),.016f,Dark,5);
        Crew(a,P(-4.52f,1.22f,-.75f),.78f,Red);
        Crew(a,P(4.72f,1.24f,-.49f),.82f,C("DCA844"));
        Finish("Riveted hull and working rig",a,ship);

        var cl=new HarborCraft();
        cl.Box(P(0,.008f,-.06f),P(.55f,.226f,.36f),Iron);
        cl.Box(P(0,-.01f,-.253f),P(.42f,.139f,.034f),Red);
        foreach(float d in new[]{-.19f,.19f})cl.Rod(P(d,.11f,-.07f),P(d,.11f,.13f),.081f,Dark,10);
        slider=Finish("Traveling crab",cl,ship);slider.transform.localPosition=P(-.62f,4.02f,.32f);
        var line=new HarborCraft();
        line.Rod(P(-.034f,-.5f,0),P(-.034f,.5f,0),.014f,Dark,5);
        line.Rod(P(.034f,-.5f,0),P(.034f,.5f,0),.014f,Dark,5);
        hook=Finish("Paired hoist falls",line,ship);
        var sheave=new HarborCraft();
        sheave.Rod(P(0,.027f,-.063f),P(0,.027f,.063f),.083f,Iron,12);
        sheave.Rod(P(0,.027f,-.084f),P(0,.027f,-.069f),.037f,Brass,10);
        sheave.Ring(P(0,-.078f,0),Vector3.back,.047f,.014f,Brass,10);
        hookBlock=Finish("Pulley and hook",sheave,ship);
        var liftRope=new HarborCraft();
        liftRope.Rod(P(-.20f,.455f,0),P(0,.635f,0),.013f,Cord,5);
        liftRope.Rod(P(.20f,.455f,0),P(0,.635f,0),.013f,Cord,5);
        sling=Finish("Cargo sling",liftRope,ship);sling.SetActive(false);
        previewGoods=Place("Slung find",goods[0],ship);
        previewGoods.SetActive(false);
        var stone=new HarborCraft();
        stone.Box(P(0,1.24f,-.905f),P(.83f,.12f,.31f),C("6B6560"));
        stone.Box(P(0,1.32f,-.905f),P(.66f,.077f,.26f),C("7A756D"));
        foreach(float xx in new[]{-.19f,.19f})stone.Box(P(xx,1.313f,-.915f),P(.055f,.12f,.30f),Cord);
        ballast=Finish("Movable ballast pig",stone,ship);
        var fl=new HarborCraft();fl.Face(P(0,0,0),P(.49f,.032f,.035f),P(0,.17f,0),Red);
        flag=Finish("Wind pennant",fl,ship);flag.transform.localPosition=P(-4.72f,3.27f,.32f);
        var vap=new HarborCraft();
        for(int i=0;i<3;i++)vap.Ellipsoid(P(-5.57f-i*.22f,3.54f+i*.12f,.40f),P(.082f+i*.035f,.070f+i*.021f,.058f),C(i==0?"BAC6B7":i==1?"CDD1BC":"D6D9C2"),9,4);
        puff=Finish("Funnel steam",vap,ship,flat);
    }

    static void Crew(HarborCraft a,Vector3 p,float s,Color32 coat)
    {
        Vector3 Q(float x,float y,float z)=>p+P(x,y,z)*s;
        a.Rod(Q(-.073f,.02f,0),Q(-.07f,.285f,0),.055f*s,Iron);
        a.Rod(Q(.07f,.02f,-.018f),Q(.07f,.285f,0),.055f*s,Iron);
        a.Taper(Q(0,.23f,0),Q(0,.51f,0),.149f*s,.122f*s,coat,7);
        a.Rod(Q(-.113f,.43f,0),Q(-.16f,.26f,-.051f),.047f*s,coat);
        a.Rod(Q(.11f,.43f,0),Q(.148f,.31f,-.043f),.047f*s,coat);
        a.Ellipsoid(Q(0,.595f,0),P(.094f,.111f,.096f)*s,C("C9936D"),9,5);
        a.Taper(Q(0,.653f,0),Q(0,.71f,0),.11f*s,.075f*s,Iron,9);
    }
}
