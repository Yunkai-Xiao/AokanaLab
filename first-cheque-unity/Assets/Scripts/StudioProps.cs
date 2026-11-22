using UnityEngine;

namespace FirstCheque
{
    internal sealed partial class RoomModel
    {
        void PointLight(string name,Vector3 p,string color,float strength,float range)
        {
            var lamp=new GameObject(name);lamp.transform.SetParent(root,false);
            lamp.transform.localPosition=tr.MultiplyPoint3x4(p);
            var light=lamp.AddComponent<Light>();light.type=LightType.Point;light.color=Paint(color);
            light.range=range;light.intensity=strength;light.shadows=LightShadows.None;
        }
        void Rug(float width,float depth,string edge,string field,string stripe)
        {
            Slab(0,.031f,-.22f,width,.028f,depth,edge,.07f);
            Slab(0,.048f,-.22f,width-.10f,.014f,depth-.10f,field,.045f);
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<2;j++)Box(0,.06f,-.22f+side*(depth*.5f-.13f-j*.07f),width-.24f,.006f,.024f,stripe);
                for(int i=0;i<25;i++)Box(-width*.46f+i*width*.92f/24,.035f,-.22f+side*(depth*.5f+.035f),.025f,.018f,.085f,stripe);
            }
        }
        void WorkTable(string top,string rail,string legs,bool drawer,bool basket)
        {
            Slab(0,1.174f,0,4.82f,.152f,2.03f,top,.08f);
            if(top=="#c69760"){
                // Narrow end-grain joints show how the butcher block was laminated.
                for(int i=0;i<11;i++){
                    float z=-.84f+i*.162f;
                    Box(0,1.2493f,z,4.53f,.002f,.006f,"#b98c5c");
                    Box(-1.62f+(i*7%9)*.38f,1.2495f,z+.078f,.008f,.002f,.15f,"#b98c5c");
                }
            }else{
                foreach(float x in new[]{-2.29f,2.29f})foreach(float z in new[]{-.91f,.91f})
                    Spool(x,1.249f,z,.019f,.002f,top==Honey?Brass:Iron,8);
                if(top==Honey)foreach(float z in new[]{-.92f,.92f})Box(0,1.2495f,z,4.47f,.002f,.009f,"#a47d52");
            }
            Box(0,1.065f,-.935f,4.53f,.12f,.075f,rail);
            Box(0,1.065f,.935f,4.53f,.12f,.075f,rail);
            foreach(float x in new[]{-2.13f,2.13f}){
                Box(x,1.045f,0,.12f,.16f,1.87f,rail);
                foreach(float z in new[]{-.79f,.79f}){
                    Box(x,.544f,z,.12f,1.02f,.12f,legs);
                    Slab(x,.10f,z,.147f,.09f,.147f,Brass,.015f);
                }
                Beam(V(x,.31f,-.79f),V(x,.31f,.79f),.095f,.095f,rail);
            }
            if(drawer){
                Slab(-1.20f,.91f,-.05f,1.54f,.31f,1.57f,rail);
                Box(-1.20f,.91f,-.859f,1.47f,.24f,.05f,top);
                Tube(V(-1.38f,.92f,-.91f),V(-1.02f,.92f,-.91f),.022f,Brass);
            }
            if(basket){
                for(int j=0;j<5;j++)Box(0,.32f,-.64f+.32f*j,4.21f,.06f,.22f,rail);
                Crate(1.25f,.35f,-.12f,.91f,.36f,.63f);
            }
        }
        void Crate(float x,float floor,float z,float w,float h,float d)
        {
            foreach(float side in new[]{-1f,1f})for(int k=0;k<3;k++){
                Box(x,floor+h*(k+.55f)/3,z+side*d*.5f,w,h*.24f,.045f,Honey);
                Box(x+side*w*.5f,floor+h*(k+.55f)/3,z,.045f,h*.24f,d,Honey);}
            foreach(float a in new[]{-1f,1f})foreach(float b in new[]{-1f,1f})
                Box(x+a*(w/2-.05f),floor+h*.5f,z+b*(d/2-.04f),.055f,h,.055f,DarkWood);
        }
        void Shelf(float x,float z,float width,float height,float depth,string frame,int levels)
        {
            Box(x,height/2,z+depth*.46f,width,height,.07f,DarkWood);
            foreach(float side in new[]{-1f,1f})Box(x+side*(width*.5f-.045f),height*.5f,z,.09f,height,depth,frame);
            for(int i=0;i<=levels;i++)Box(x,.10f+(height-.13f)*i/levels,z,width,.07f,depth+.04f,frame);
            Slab(x,height+.035f,z,width+.08f,.10f,depth+.09f,frame);
        }
        void Book(float x,float y,float z,float w,float h,float d,string spine)
        {
            Box(x,y+h/2,z,w,h,d,spine);
            Box(x,y+h-.013f,z,w*.76f,.012f,d*.85f,Cream);
            Box(x,y+h*.74f,z-d*.5f-.009f,w*.75f,.027f,.012f,Brass);
            Box(x,y+.055f,z-d*.5f-.009f,w*.68f,.022f,.012f,Honey);
        }
        static readonly string[] BookPaint={Pine,Rust,Blue,"#805750",Honey,"#536a58",Cream};
        void Stacks(float x,float y,float z,int count,float width,float baseHeight,int seed)
        {
            for(int i=0;i<count;i++){
                float w=width*(.76f+.08f*((i+seed)%4));
                float h=baseHeight*(.82f+.07f*((i*3+seed)%5));
                Book(x+w*.5f,y,z+(i%2)*.015f,w,h,.30f,BookPaint[(i*3+seed)%BookPaint.Length]);x+=w+.017f;
            }
        }
        void Leaf(Vector3 start,Vector3 tip,float width,string color)
        {
            var diff=tip-start;var side=Vector3.Cross(Vector3.up,diff).normalized*width;
            if(side.sqrMagnitude<.00001f)side=Vector3.right*width;
            var mid=Vector3.Lerp(start,tip,.47f);var rib=mid+Vector3.up*width*.42f;
            Tri(color,start,mid+side,rib);Tri(color,mid+side,tip,rib);
            Tri(color,start,rib,mid-side);Tri(color,rib,tip,mid-side);
            Tri(color,start,rib,mid+side);Tri(color,mid+side,rib,tip);
            Tri(color,start,mid-side,rib);Tri(color,rib,mid-side,tip);
        }
        void Plant(float x,float y,float z,float s,string pot=Pale)
        {
            At(x,y,z,0,()=>{
                Lathe(V(0,0,0),Quaternion.identity,new[]{0f,.05f*s,.43f*s,.48f*s},new[]{.20f*s,.23f*s,.30f*s,.30f*s},1,pot);
                Spool(0,.47f*s,0,.268f*s,.024f*s,DarkWood);
                for(int i=0;i<13;i++){
                    float a=i*2.39996f,reach=(.33f+(i%3)*.078f)*s,height=(.80f+(i%5)*.145f)*s;
                    var joint=V(Mathf.Cos(a)*reach*.45f,height*.79f,Mathf.Sin(a)*reach*.45f);
                    Tube(V(0,.49f*s,0),joint,.013f*s,Pine,6);
                    Leaf(joint,V(Mathf.Cos(a)*reach,height,Mathf.Sin(a)*reach),.083f*s*(1+i%2*.3f),i%3==0?"#81985d":i%3==1?"#527a56":"#668b5b");
                }
            });
        }
        void Sconce(float x,float y,float z,string shade,bool on=true)
        {
            Tube(V(x,y+.25f,z+.18f),V(x,y+.25f,z-.13f),.035f,Brass);
            Tube(V(x,y+.25f,z-.12f),V(x,y+.10f,z-.12f),.028f,Brass);
            Lathe(V(x,y,z-.12f),Quaternion.identity,new[]{-.02f,.06f,.16f},new[]{.225f,.20f,.075f},1,shade);
            Spool(x,y-.027f,z-.12f,.17f,.015f,"#ffe7ae");
            if(on)PointLight("Reading lamp",V(x,y-.15f,z-.16f),"#ffd89a",.68f,2.8f);
        }
        void WallDial(float x,float y,float z,float radius,string rim,bool clock)
        {
            Tube(V(x,y,z),V(x,y,z-.08f),radius,rim,24);
            Tube(V(x,y,z-.082f),V(x,y,z-.09f),radius*.83f,Pale,24);
            for(int i=0;i<(clock?12:7);i++){
                float a=clock?i*Mathf.PI/6:(-2.2f+i*.72f);
                var dir=V(Mathf.Sin(a),Mathf.Cos(a),0);
                Beam(V(x,y,z-.099f)+dir*radius*.63f,V(x,y,z-.099f)+dir*radius*.76f,.014f,.012f,Ink);
            }
            var c=V(x,y,z-.114f);
            Beam(c,c+V(-.41f*radius,.32f*radius,0),.025f,.021f,Ink);
            if(clock)Beam(c,c+V(.16f*radius,.61f*radius,0),.018f,.022f,Ink);
            Tube(c,c-Vector3.forward*.015f,.035f,Brass);
        }
        void Chair(float x,float z,float yaw,string frame,string fabric)
        {
            At(x,0,z,yaw,()=>{
                foreach(float a in new[]{-1f,1f})foreach(float b in new[]{-1f,1f})
                    Beam(V(a*.27f,.04f,b*.245f),V(a*.22f,.57f,b*.195f),.062f,.062f,frame);
                Slab(0,.58f,0,.61f,.10f,.54f,fabric,.055f);
                foreach(float a in new[]{-1f,1f})Beam(V(.235f*a,.57f,.20f),V(.235f*a,1.12f,.27f),.046f,.05f,frame);
                Slab(0,1.01f,.257f,.64f,.23f,.07f,fabric,.027f);
            });
        }
        void Frame(float x,float y,float z,float w,float h,string frame,string ground)
        {
            Box(x,y,z,w,h,.055f,frame);Box(x,y,z-.041f,w-.09f,h-.09f,.026f,ground);
        }
        internal void Office()
        {
            Rug(5.15f,2.76f,"#a99366","#718772","#c9b789");
            WorkTable(Honey,DarkWood,DarkWood,true,false);
            At(-3.71f,0,.54f,-90,()=>{
                Shelf(0,0,3.54f,2.56f,.49f,Wood,3);
                for(int k=0;k<3;k++){
                    float y=.144f+k*.81f;Stacks(-1.56f,y,-.04f,k==1?9:13,.127f,.56f,k+3);
                    if(k!=2){for(int i=0;i<3;i++){
                        Box(.77f+i*.24f,y+.195f,-.015f,.208f,.39f,.29f,i%2==0?Sage:Stone);
                        Box(.77f+i*.24f,y+.25f,-.169f,.117f,.071f,.009f,Cream);}}
                    else{Plant(.99f,y,-.04f,.65f,Rust);}
                }
                Frame(.53f,3.01f,.16f,1.12f,.63f,DarkWood,Cream);
                for(int i=0;i<4;i++)Beam(V(.12f+i*.22f,2.93f+i%2*.14f,.106f),V(.34f+i*.22f,3.07f-i%2*.14f,.106f),.025f,.013f,Pine);
            });
            At(2.92f,0,2.55f,-5,()=>{
                Slab(0,.56f,0,1.66f,1.08f,.58f,Pine);
                Slab(0,1.14f,0,1.77f,.094f,.65f,Honey);
                for(int i=0;i<3;i++){Box(0,.25f+i*.31f,-.305f,1.46f,.267f,.038f,"#70836a");Tube(V(-.12f,.29f+i*.31f,-.36f),V(.12f,.29f+i*.31f,-.36f),.025f,Brass);}
                Plant(.41f,1.20f,0,.68f,Cream);
                for(int j=0;j<3;j++)Box(-.47f,1.22f+j*.065f,-.05f,.45f,.058f,.29f,BookPaint[j+2],j*3);
            });
            WallDial(-2.59f,2.60f,3.006f,.43f,DarkWood,true);
            Plant(-3.35f,.02f,-2.02f,1.38f,Rust);
            Chair(-2.9f,1.73f,27,DarkWood,"#9b7454");
            // Angled reading lamp, with weighted base and two brass pivot joints.
            At(3.06f,0,1.35f,0,()=>{
                Spool(0,.03f,0,.27f,.09f,Ink,16);Tube(V(0,.12f,0),V(0,1.49f,0),.034f,Brass);
                Beam(V(0,1.49f,0),V(-.44f,2.05f,0),.055f,.055f,Pine);
                Beam(V(-.44f,2.05f,0),V(-.79f,1.92f,-.04f),.055f,.055f,Pine);
                Oval(V(0,1.49f,0),V(.12f,.12f,.12f),Brass);
                Lathe(V(-.79f,1.83f,-.04f),Quaternion.Euler(0,0,-15),new[]{-.05f,.05f,.18f},new[]{.27f,.24f,.065f},1,Pine);
            });
            Sconce(-2.72f,3.12f,2.88f,Ink);
        }
        void Loaf(float x,float y,float z,float scale,bool longLoaf)
        {
            float w=(longLoaf?.68f:.44f)*scale,h=(longLoaf?.19f:.24f)*scale,d=.25f*scale;
            Oval(V(x,y+h*.4f,z),V(w,h,d),"#c88c48",0,10);
            for(int j=0;j<3;j++){
                float xx=x+(j-1)*w*.22f;
                Beam(V(xx-.04f*scale,y+h*.82f,z-.055f*scale),V(xx+.035f*scale,y+h*.84f,z+.049f*scale),.016f*scale,.023f*scale,"#eec688");
            }
        }
        internal void Bakery()
        {
            WorkTable("#c69760",Wood,"#87917a",false,true);
            At(-3.49f,0,-.44f,-90,()=>{
                Slab(0,.52f,0,2.15f,1.0f,.95f,"#a57654");
                Slab(0,1.04f,0,2.31f,.15f,1.06f,Stone);
                Lathe(V(0,1.08f,0),Quaternion.identity,new[]{0f,.32f,.57f,.82f,.96f},new[]{1.04f,1.0f,.86f,.55f,.20f},.58f,"#bd7653",16);
                Tube(V(0,1.46f,-.43f),V(0,1.46f,-.60f),.52f,"#ca985d",20);
                Tube(V(0,1.45f,-.61f),V(0,1.45f,-.638f),.42f,"#4c3a32",20);
                Box(0,1.18f,-.64f,.86f,.35f,.052f,"#4c3a32");
                for(int i=0;i<5;i++){float xx=-.26f+i*.13f;Oval(V(xx,1.18f,-.681f),V(.105f,.18f+i%2*.05f,.055f),"#f0a14f");}
                Tube(V(.40f,1.89f,.14f),V(.40f,3.33f,.14f),.145f,Copper);
                for(int j=0;j<3;j++)Spool(.40f,2.18f+j*.48f,.14f,.166f,.06f,DarkWood);
                Slab(0,1.03f,-.60f,1.43f,.11f,.44f,Stone);
            });
            At(3.15f,0,2.5f,0,()=>{
                Shelf(0,0,1.62f,1.95f,.62f,Honey,3);
                for(int j=0;j<3;j++)for(int i=0;i<3;i++)Loaf(-.53f+i*.52f,.145f+j*.608f,-.10f,.77f,j!=1);
                Crate(0,2.05f,0,1.05f,.28f,.46f);
            });
            // A short striped shop blind above the window; individual cloth scallops make a legible silhouette.
            for(int j=0;j<12;j++){
                float x=-1.18f+j*.301f;
                string cloth=j%2==0?"#a95f46":"#e4c68e";
                Shape(V(x,3.17f,2.85f),V(.305f,.072f,.55f),Quaternion.Euler(-14,0,0),cloth,.008f);
                Box(x,3.03f,2.59f,.305f,.18f,.04f,cloth);
                Oval(V(x,2.95f,2.59f),V(.302f,.09f,.035f),cloth,0,8);
            }
            At(-2.61f,.03f,2.18f,8,()=>{
                Slab(0,.45f,0,1.08f,.86f,.67f,"#839584");
                Slab(0,.91f,0,1.14f,.082f,.76f,Stone);
                Lathe(V(-.14f,.95f,-.08f),Quaternion.identity,new[]{0f,.05f,.22f,.38f},new[]{.12f,.19f,.26f,.29f},1,"#abb0a2",14);
                Box(.27f,1.30f,.07f,.23f,.68f,.31f,Rust);
                Slab(.055f,1.59f,.05f,.63f,.185f,.34f,Rust,.07f);
                Tube(V(-.13f,1.52f,.02f),V(-.13f,1.22f,.02f),.042f,Iron);
            });
            for(int j=0;j<2;j++)At(-3.37f+j*.48f,0,-2.18f+j*.10f,j*8,()=>{
                Lathe(V(0,.025f,0),Quaternion.identity,new[]{0f,.1f,.49f,.74f,.78f},new[]{.20f,.27f,.25f,.13f,.15f},.78f,"#c4b28a",10);
                Spool(0,.75f,0,.132f,.038f,Wood);
            });
            // A baker's peel and its smaller turning paddle live beside the oven.
            At(-3.97f,0,1.86f,-90,()=>{
                Box(0,2.41f,-.035f,1.08f,.09f,.10f,DarkWood);
                for(int k=0;k<2;k++){float x=-.28f+k*.52f;
                    Tube(V(x,1.76f,-.12f),V(x,2.54f,-.12f),.033f,Honey);
                    Oval(V(x,1.58f,-.12f),V(k==0?.40f:.30f,.49f,.06f),k==0?Honey:Wood,0,12);}
            });
            Sconce(2.98f,2.64f,2.90f,Copper);
            WallDial(-2.58f,2.58f,2.99f,.34f,Copper,true);
        }
        void Valve(Vector3 center,float radius)
        {
            Tube(center+V(0,0,.08f),center-V(0,0,.025f),.042f,Brass);
            const int spokes=8;
            for(int i=0;i<spokes;i++){
                float a=i*2*Mathf.PI/spokes,b=(i+1)*2*Mathf.PI/spokes;
                var p=center+V(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0);
                var q=center+V(Mathf.Cos(b)*radius,Mathf.Sin(b)*radius,0);
                Tube(p,q,.022f,Rust,6);if(i%2==0)Tube(center,p,.014f,Rust,6);
            }
        }
        void Tank(float x,float z,float h,string col)
        {
            float r=.30f;
            Lathe(V(x,.03f,z),Quaternion.identity,new[]{0f,.06f,.19f,h-.19f,h-.05f,h},
                new[]{.19f,.27f,r,r,.23f,.13f},1,col,16);
            foreach(float y in new[]{.29f,h*.55f,h-.22f})Spool(x,y,z,r+.013f,.065f,Iron,16);
            Tube(V(x,h+.01f,z),V(x,h+.18f,z),.072f,Brass);
            Box(x,h*.60f,z-r-.009f,.225f,.16f,.023f,Pale);
            for(int k=0;k<3;k++)Box(x-.014f,h*.62f-.038f*k,z-r-.024f,.14f-k*.018f,.012f,.01f,Ink);
        }
        internal void Lab()
        {
            WorkTable("#b6b9ab",Iron,"#607f7a",true,true);
            // A working pressure rig. Manifold, isolation valves and gauges share one pipe run.
            At(-3.42f,0,-.34f,-90,()=>{
                Slab(0,.09f,0,2.55f,.15f,.86f,Iron);
                Tank(-.64f,0,1.64f,"#73a5a2");Tank(.12f,.03f,1.88f,"#a2bab0");
                Tube(V(-.64f,1.80f,0),V(-.64f,2.18f,0),.052f,Copper);
                Tube(V(.12f,2.02f,.03f),V(.12f,2.18f,.03f),.052f,Copper);
                Tube(V(-.65f,2.18f,.02f),V(.9f,2.18f,.02f),.055f,Copper);
                foreach(float x in new[]{-.62f,.12f,.83f}){
                    Tube(V(x-.05f,2.18f,.02f),V(x+.05f,2.18f,.02f),.079f,Brass);
                    Tube(V(x,2.18f,0),V(x,2.18f,-.14f),.047f,Brass);
                    Valve(V(x,2.18f,-.19f),.115f);
                }
                Tube(V(.82f,2.18f,.02f),V(.82f,.51f,.02f),.058f,Copper);
                Tube(V(-.32f,2.18f,.02f),V(-.32f,2.53f,.02f),.033f,Brass);
                WallDial(-.32f,2.61f,.055f,.185f,Iron,false);
                Tube(V(.49f,2.18f,.02f),V(.49f,2.53f,.02f),.033f,Brass);
                WallDial(.49f,2.61f,.055f,.185f,Iron,false);
            });
            At(2.96f,0,2.42f,0,()=>{
                Slab(0,.59f,0,1.75f,1.12f,.67f,Iron);
                Slab(0,1.17f,0,1.85f,.082f,.78f,"#c1c3ad");
                for(int k=0;k<3;k++)for(int i=0;i<2;i++){
                    float x=-.418f+i*.84f,y=.29f+k*.31f;
                    Box(x,y,-.35f,.78f,.27f,.048f,"#8ca39b");
                    Box(x,y+.05f,-.385f,.26f,.037f,.039f,Iron);
                }
                // Cutaway cartridge holders on the assembly bench.
                foreach(float x in new[]{-.55f,-.07f,.41f}){
                    Slab(x,1.24f,-.04f,.34f,.06f,.32f,Iron);
                    Spool(x,1.27f,-.04f,.105f,.41f,Pale,14);
                    for(int j=0;j<4;j++)Spool(x,1.32f+j*.08f,-.04f,.11f,.014f,Aqua,14);
                    Spool(x,1.68f,-.04f,.118f,.06f,Ink);
                }
            });
            At(-2.55f,0,2.93f,0,()=>{
                Frame(0,2.09f,0,2.06f,1.18f,DarkWood,"#a99570");
                for(int row=0;row<6;row++)for(int col=0;col<13;col++)
                    Box(-.88f+.145f*col,1.67f+row*.158f,-.06f,.019f,.019f,.012f,DarkWood);
                for(int i=0;i<4;i++){
                    float x=-.68f+i*.43f;
                    Beam(V(x,1.81f,-.086f),V(x+.06f,2.34f,-.086f),.04f,.03f,Iron);
                    Beam(V(x+.06f,2.32f,-.086f),V(x-.03f,2.42f,-.086f),.045f,.03f,Stone);
                    Beam(V(x+.06f,2.32f,-.086f),V(x+.15f,2.42f,-.086f),.045f,.03f,Stone);
                    Box(x,1.88f,-.086f,.07f,.18f,.04f,i%2==0?Rust:Pine);
                }
            });
            At(-3.27f,0,-2.45f,20,()=>{
                Slab(0,.40f,0,.96f,.68f,.62f,Blue);
                Slab(0,.76f,0,1.01f,.075f,.65f,Iron);
                for(int i=0;i<2;i++){Tube(V(-.22f+i*.44f,.79f,0),V(-.22f+i*.44f,.93f,0),.027f,Iron);}
                Tube(V(-.22f,.93f,0),V(.22f,.93f,0),.034f,Iron);
                Box(0,.55f,-.328f,.16f,.09f,.04f,Brass);
            });
            Sconce(3.15f,2.74f,2.87f,Iron);
        }
        void SmallDesk(float x,float z,float yaw)
        {
            At(x,0,z,yaw,()=>{
                Slab(0,.85f,0,1.26f,.11f,.68f,Honey);
                Box(0,.725f,.05f,1.06f,.17f,.43f,Pine);
                foreach(float a in new[]{-1f,1f})foreach(float b in new[]{-1f,1f})
                    Beam(V(a*.52f,.03f,b*.26f),V(a*.47f,.81f,b*.21f),.055f,.055f,Iron);
                Box(-.22f,.918f,.04f,.40f,.028f,.25f,Pale,-7);
                Box(.25f,.93f,.12f,.26f,.063f,.19f,Rust,8);
            });
        }
        internal void School()
        {
            WorkTable("#a48162",Pine,"#475d57",true,false);
            // Hand-drawn circuit schematic on a real framed blackboard, with a chalk ledge.
            At(-3.98f,0,-.55f,-90,()=>{
                Frame(0,2.18f,0,3.62f,1.52f,Honey,"#39574f");
                Box(0,1.411f,-.073f,3.76f,.065f,.21f,Honey);
                for(int i=0;i<3;i++)Tube(V(-.67f+.24f*i,1.46f,-.13f),V(-.51f+.24f*i,1.46f,-.13f),.017f,i==1?"#e0b77d":Cream,6);
                Box(.74f,1.465f,-.11f,.21f,.055f,.075f,DarkWood);
                void Wire(float x1,float y1,float x2,float y2,string chalk){Beam(V(x1,y1,-.071f),V(x2,y2,-.071f),.022f,.012f,chalk);}
                string chalk="#c5cfad";
                Wire(-1.45f,1.86f,-1.45f,2.49f,chalk);Wire(-1.45f,1.86f,-.95f,1.86f,chalk);
                Wire(-.90f,1.74f,-.90f,1.98f,chalk);Wire(-.82f,1.79f,-.82f,1.93f,chalk);
                Wire(-.78f,1.86f,-.37f,1.86f,chalk);Wire(-.37f,1.86f,-.37f,2.49f,chalk);
                Wire(-1.45f,2.49f,-1.19f,2.49f,chalk);Wire(-.68f,2.49f,-.37f,2.49f,chalk);
                for(int j=0;j<6;j++){float a=-1.19f+j*.085f;Wire(a,2.49f+(j%2)*.09f,a+.085f,2.49f+((j+1)%2)*.09f,"#deb67d");}
                Wire(.01f,1.77f,.01f,2.58f,chalk);Wire(.01f,1.77f,1.49f,1.77f,chalk);
                for(int j=0;j<3;j++){float a=.10f+j*.40f;Wire(a,1.90f,a+.07f,2.39f,"#deb67d");Wire(a+.07f,2.39f,a+.27f,2.39f,"#deb67d");Wire(a+.27f,2.39f,a+.32f,1.90f,"#deb67d");}
            });
            At(3.20f,0,2.6f,0,()=>{
                Shelf(0,0,1.52f,2.32f,.51f,Wood,3);
                Stacks(-.60f,.14f,-.045f,6,.15f,.54f,2);Stacks(-.62f,.87f,-.06f,7,.15f,.47f,3);
                for(int i=0;i<2;i++){Box(-.38f+i*.7f,1.85f,0,.54f,.37f,.34f,i==0?Blue:Rust);Box(-.38f+i*.7f,1.88f,-.182f,.17f,.07f,.017f,Cream);}
            });
            SmallDesk(-2.70f,1.92f,6);Chair(-2.77f,1.20f,-173,Pine,Honey);
            SmallDesk(2.84f,1.53f,-11);Chair(3.0f,.85f,161,Pine,Honey);
            // The enamelled shaded task lamp is suspended from a wall bracket rather than a cutaway ceiling.
            Tube(V(-2.59f,3.33f,2.99f),V(-2.59f,3.33f,2.27f),.036f,Iron);
            Tube(V(-2.59f,3.33f,2.27f),V(-2.59f,2.87f,2.27f),.016f,Ink);
            Lathe(V(-2.59f,2.79f,2.27f),Quaternion.identity,new[]{-.10f,.01f,.14f},new[]{.35f,.30f,.09f},1,Pine);
            Spool(-2.59f,2.678f,2.27f,.28f,.014f,"#f4dba3");
            PointLight("Night class pendant",V(-2.59f,2.52f,2.27f),"#ffcf8b",1.25f,3.05f);
            WallDial(3.13f,2.84f,3.00f,.31f,Ink,true);
            Plant(-3.32f,.03f,-2.51f,1.05f,Pale);
        }
    }
}
