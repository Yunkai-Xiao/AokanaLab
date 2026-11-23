using System;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class OpeningTable
    {
        // Coordinates on the little town run left to right, and north to south.
        static readonly Vector2[] Pins={
            new Vector2(244,175),new Vector2(454,164),new Vector2(92,231),new Vector2(603,232),
            new Vector2(150,397),new Vector2(456,382),new Vector2(294,350),new Vector2(610,424)
        };
        static readonly Color Cream=Tone("#F7EDCC"), Ink=Tone("#222D29"), Dark=Tone("#233B39"),
            Sea=Tone("#517F81"), Land=Tone("#B3AF83"), Road=Tone("#E2D2A7"), Red=Tone("#B84F35"),
            Green=Tone("#3F7055"), Yellow=Tone("#EDBB50"), Blue=Tone("#396885"), White=Tone("#FFFCED");
        static Color Tone(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
        static Vector3 P(float x,float y,float z)=>new Vector3(x-500,340-y,z);
        Transform Node(Transform parent,string title,Vector3 pos){
            var t=new GameObject(title).transform;t.SetParent(parent,false);t.localPosition=pos;return t;
        }
        GameObject Box(Transform parent,string name,Vector3 at,Vector3 size,Color color)=>
            Physical.Shape(parent,name,PrimitiveType.Cube,at,size,color);
        void Slab(Transform parent,string name,float x,float y,float z,float w,float h,Color color,float thick=2){
            Box(parent,name,P(x,y,z),new Vector3(w,h,thick),color);
        }
        void Stroke(Transform holder,Vector2 a,Vector2 b,float depth,float width,Color tint){
            var v=b-a;
            var rail=Box(holder,"线",P((a.x+b.x)*.5f,(a.y+b.y)*.5f,depth),new Vector3(v.magnitude,width,2),tint);
            rail.transform.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
        }
        void Words(Transform holder,string label,float x,float y,float size,Color color,bool center=false,float z=-37){
            var t=Physical.Label(holder,label,P(x,y,z),size,color,false);
            t.anchor=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;t.alignment=center?TextAlignment.Center:TextAlignment.Left;
        }
        static readonly Color Brick=Tone("#A76348"), Stone=Tone("#ADA08A"), Timber=Tone("#6D5142"),
            Tile=Tone("#435456"), Canvas=Tone("#C1AC80"), Glass=Tone("#47626A"), Copper=Tone("#8E6949"),
            Willow=Tone("#657851"), Slate=Tone("#626D6D"), Plaster=Tone("#BEA98A");
        readonly System.Collections.Generic.List<Renderer> townPieces=new System.Collections.Generic.List<Renderer>();
        readonly System.Collections.Generic.List<Color> dayColors=new System.Collections.Generic.List<Color>();
        readonly System.Collections.Generic.List<Renderer> streetLamps=new System.Collections.Generic.List<Renderer>();
        readonly System.Collections.Generic.List<Renderer>[] shopWindows=new System.Collections.Generic.List<Renderer>[8];
        int lastLightSlot=-1,lastPayMask=-1;

        Transform Part(Transform p,string name,PrimitiveType primitive,Vector3 at,Vector3 dimensions,Color tint){
            var obj=Physical.Shape(p,name,primitive,at,dimensions,tint);
            townPieces.Add(obj.GetComponent<Renderer>());dayColors.Add(tint);return obj.transform;
        }
        Transform Beam(Transform p,string name,float x,float y,float z,float w,float h,float d,Color c)=>
            Part(p,name,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),c);
        Transform Round(Transform p,string name,float x,float y,float z,float w,float h,float d,Color c)=>
            Part(p,name,PrimitiveType.Sphere,new Vector3(x,y,z),new Vector3(w,h,d),c);
        Transform Ground(string name,float x,float y,float z,float w,float h,float thick,Color c)=>
            Part(root,name,PrimitiveType.Cube,P(x,y,z),new Vector3(w,h,thick),c);
        void Edge(string name,Vector2 a,Vector2 b,float depth,float width,Color color){
            var v=b-a;
            var strip=Ground(name,(a.x+b.x)/2,(a.y+b.y)/2,depth,v.magnitude,width,1.1f,color);
            strip.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
        }
        void RoadLine(params Vector2[] path){
            for(int i=1;i<path.Length;i++){
                var a=path[i-1];var b=path[i];
                Edge("路缘石",a,b,4,20,Tone("#AA9E87"));Edge("柏油路",a,b,2,15,Tone("#757674"));
                int strokes=Mathf.FloorToInt((a-b).magnitude/22);
                for(int n=0;n<strokes;n++)
                    Edge("间隔路标",Vector2.Lerp(a,b,(n+.26f)/strokes),Vector2.Lerp(a,b,(n+.52f)/strokes),.7f,1.5f,Tone("#B7AB8B"));
            }
        }
        void Lamp(float x,float y){
            var p=Node(root,"路边灯",P(x,y,-6));
            Beam(p,"铁灯杆",0,3,0,2,16,2,Tile);Beam(p,"灯臂",2,11,0,6,2,2,Tile);
            var bulb=Round(p,"灯罩",5,9,-1,5,6,4,Canvas);
            streetLamps.Add(bulb.GetComponent<Renderer>());
        }
        void Tree(float x,float y,float scale){
            var g=Node(root,"街角树池",P(x,y,-6));g.localScale=Vector3.one*scale;
            Beam(g,"矮石边",1,-1,2,15,7,3,Stone);
            Beam(g,"树干",0,9,0,4,18,4,Timber);
            Round(g,"树冠",0,23,-1,19,22,13,Willow);
            Round(g,"背光叶团",-7,17,-2,12,13,9,Tone("#536B53"));
            Round(g,"朝阳叶团",5,23,-3,11,13,9,Tone("#84935D"));
        }
        void Background(){
            Slab(root,"胡桃木框",500,340,26,1000,680,Dark,12);
            Ground("河西街坊",350,299,13,674,438,2,Tone("#A39D7D"));
            Ground("滨河石岸",357,299,9,79,438,2,Tone("#898978"));
            Ground("河面",356,299,7,63,438,1,Tone("#587C7D"));
            for(int i=0;i<19;i++){
                float y=93+i*22,x=344+(i%4)*6;
                Edge("微波",new Vector2(x-6,y+2),new Vector2(x+6+(i%3)*3,y),5,1.6f,Tone("#91ABA1"));
            }
            Ground("西岸步道",315,299,7,6,435,1,Stone);Ground("东岸步道",398,300,7,6,433,1,Stone);
            RoadLine(new Vector2(16,280),new Vector2(172,286),new Vector2(245,273),new Vector2(458,273),new Vector2(677,295));
            RoadLine(new Vector2(43,111),new Vector2(100,255),new Vector2(142,350),new Vector2(172,507));
            RoadLine(new Vector2(251,95),new Vector2(232,232),new Vector2(274,331),new Vector2(301,500));
            RoadLine(new Vector2(446,91),new Vector2(462,240),new Vector2(444,357),new Vector2(482,510));
            RoadLine(new Vector2(582,87),new Vector2(612,232),new Vector2(583,329),new Vector2(636,492));
            Ground("桥面",356,273,-1,85,21,3,Tone("#848781"));
            for(int edge=-1;edge<=1;edge+=2){
                float y=273+edge*12;
                Edge("桥栏",new Vector2(315,y),new Vector2(398,y),-5,3,Tile);
                for(int j=0;j<6;j++)Ground("栏杆立柱",316+j*16,y,-7,3,7,4,Stone);
            }
            for(int j=0;j<5;j++)Ground("斑马线",190+j*4,282,.4f,2,13,1,Canvas);
            for(int j=0;j<5;j++)Ground("学校慢行线",535+j*4,283,.4f,2,12,1,Canvas);
            foreach(var p in new[]{new Vector2(59,151),new Vector2(150,134),new Vector2(187,310),
                new Vector2(55,446),new Vector2(217,481),new Vector2(310,133),new Vector2(400,466),
                new Vector2(510,318),new Vector2(524,128),new Vector2(659,359)})
                Tree(p.x,p.y,.77f+(p.x%3)*.08f);
            Lamp(126,273);Lamp(310,267);Lamp(402,266);Lamp(562,298);Lamp(279,432);Lamp(594,368);
            // The wharf and its boat extend out from the west bank, on the same shore as the shop.
            Ground("栈桥",330,343,1,35,11,3,Timber);
            for(int j=0;j<5;j++)Ground("栈板缝",315+j*6,343,-1,1,11,1,Copper);
            Ground("系船桩",345,338,-2,4,7,4,Timber);
            Part(root,"小渡船",PrimitiveType.Sphere,P(356,353,1),new Vector3(16,30,5),Tone("#6D4437"));
            Ground("船舱",356,352,-2,10,15,3,Tone("#B4A078"));
            Ground("船篷",356,351,-4,11,9,2,Tile);
            Words(root,"河 西",37,99,16,Dark);Words(root,"河 东",397,99,16,Dark);
            for(int i=0;i<Pins.Length;i++)ShopModel(i);
            Slab(root,"交接簿",847,300,8,290,438,Cream);
            Slab(root,"调度台下沿",500,592,8,974,133,Tone("#304B46"));
            RefreshStreet(run.Slot);
        }
        void Window(Transform p,int i,float x,float y,float front,float w,float h){
            Beam(p,"木窗套",x,y,front,w+4,h+4,3,Timber);
            var pane=Beam(p,"玻璃橱窗",x,y,front-2,w,h,2,Glass).GetComponent<Renderer>();
            shopWindows[i].Add(pane);if(litWindows[i]==null)litWindows[i]=pane;
            Beam(p,"窗格",x,y,front-4,2,h,2,Tile);
            Beam(p,"窗台",x,y-h/2-2,front-4,w+6,3,4,Stone);
        }
        void Door(Transform p,float x,float y,float front,float h,Color color){
            Beam(p,"门框",x,y,front,16,h,3,Timber);
            Beam(p,"门扇",x,y,front-2,12,h-3,2,color);
            Beam(p,"铜把手",x+3,y-2,front-4,2,3,2,Canvas);
        }
        void Gable(Transform p,float x,float baseY,float z,float width,float depth,float pitch,Color tile){
            float rise=width*.5f*Mathf.Tan(pitch*Mathf.Deg2Rad);
            for(int side=-1;side<=1;side+=2){
                var r=Beam(p,"斜屋面",x+side*width*.25f,baseY+rise/2,z,
                    width*.5f/Mathf.Cos(pitch*Mathf.Deg2Rad)+2,4,depth,tile);
                r.localRotation=Quaternion.Euler(0,0,-side*pitch);
            }
            Beam(p,"屋脊",x,baseY+rise+1,z,3,4,depth+1,tile);
        }
        void Tray(Transform p,float x,float y,float z,Color contents){
            Beam(p,"木货箱",x,y,z,17,7,12,Timber);
            for(int k=0;k<3;k++)Round(p,"货物",x-5+k*5,y+4,z,5,6,5,contents);
        }
        void ShopModel(int i){
            var point=Pins[i];
            shopWindows[i]=new System.Collections.Generic.List<Renderer>();
            var p=Node(root,"街面 "+run.Shops[i].Name,P(point.x,point.y,-11));
            p.localRotation=Quaternion.Euler(-23,i==1 || i==5?-13:-20,0);
            Beam(p,"街旁台阶",0,-20,0,88,5,40,Stone);
            switch(i){
                case 0: // Brick oven bakery at the bridge.
                    Beam(p,"砖窑门面",-2,0,0,72,39,33,Brick);
                    Gable(p,-2,19,0,81,42,20,Tile);
                    Beam(p,"砖烟道",24,29,6,10,35,12,Brick);Beam(p,"烟道压顶",24,47,6,13,4,14,Stone);
                    Window(p,i,-16,0,-18,27,19);Door(p,16,-4,-18,28,Tile);
                    for(int k=0;k<3;k++)Beam(p,"砖檐",-26+k*18,15,-18,12,3,3,Stone);
                    Tray(p,-27,-17,-25,Canvas);break;
                case 1: // A narrow two-story shophouse with a timber balcony.
                    Beam(p,"巷口小楼",0,6,0,56,50,32,Plaster);
                    Beam(p,"檐口",0,32,0,64,5,39,Tile);
                    for(int side=-1;side<=1;side+=2){
                        Beam(p,"二楼百叶",side*14,19,-17,16,13,3,Tone("#538075"));
                        Beam(p,"阳台栏杆",side*17,13,-22,2,9,2,Timber);
                    }
                    Beam(p,"小阳台",0,9,-20,61,3,9,Timber);
                    Beam(p,"木扶手",0,16,-25,47,2,2,Timber);
                    Window(p,i,-13,-4,-17,16,15);Door(p,12,-6,-17,24,Tile);
                    Round(p,"巷口灯笼",32,6,-16,11,14,9,Brick);break;
                case 2: // Station kiosk, timetable and long cantilever platform canopy.
                    Beam(p,"站台",0,-17,1,98,5,34,Stone);
                    Beam(p,"报刊亭兼售卖窗",-7,-2,1,45,27,22,Tone("#657F86"));
                    Window(p,i,-8,-2,-11,31,15);
                    for(int side=-1;side<=1;side+=2)Beam(p,"站棚钢柱",side*36,3,4,4,40,4,Tile);
                    var shelter=Beam(p,"站台雨棚",0,24,1,100,5,39,Tone("#597780"));shelter.localRotation=Quaternion.Euler(-9,0,0);
                    Beam(p,"棚沿",0,24,-18,100,5,3,Canvas);
                    Beam(p,"站牌杆",36,7,-12,3,43,3,Tile);
                    Round(p,"车站蓝牌",36,32,-13,15,15,3,Blue);
                    Beam(p,"车站圆牌横线",36,32,-16,9,3,2,Canvas);
                    Beam(p,"车次表",36,8,-15,13,18,3,Plaster);
                    for(int j=0;j<3;j++)Beam(p,"班次线",36,12-j*4,-18,9,1,1,Tile);break;
                case 3: // A campus gate lodge with its green pitched roof and steps.
                    Beam(p,"校门值班房",-11,0,0,53,38,32,Tone("#B1A789"));
                    Gable(p,-11,18,0,65,40,31,Tone("#496657"));
                    Window(p,i,-20,-1,-18,19,21);Door(p,1,-4,-18,25,Timber);
                    Beam(p,"校门柱",33,1,1,11,42,13,Stone);
                    Beam(p,"石柱顶",33,23,1,15,4,16,Plaster);
                    for(int j=0;j<4;j++)Beam(p,"校门",12+j*5,-1,2,2,24,2,Tile);
                    Beam(p,"校门横档",21,7,2,24,2,2,Tile);break;
                case 4: // Open market shed: repeating rafters, stripes, scales, produce.
                    for(int side=-1;side<=1;side+=2){
                        Beam(p,"市场木柱",side*36,3,-9,4,43,4,Timber);
                        Beam(p,"后排木柱",side*36,3,13,4,43,4,Timber);
                    }
                    for(int a=0;a<8;a++){
                        var cover=Beam(p,"外伸布棚",-35+a*10,24,-1,10,4,45,a%2==0?Tone("#718860"):Canvas);
                        cover.localRotation=Quaternion.Euler(-12,0,0);
                        Beam(p,"布棚垂边",-35+a*10,18,-23,10,7,2,a%2==0?Tone("#657D56"):Canvas);
                    }
                    Beam(p,"市场长案",0,-6,-5,70,4,23,Timber);
                    Window(p,i,-21,-5,-10,16,10);
                    Tray(p,2,-10,-18,Brick);Tray(p,22,-10,-18,Willow);
                    Beam(p,"挂秤链",23,12,-17,1,14,1,Tile);Round(p,"秤盘",23,5,-17,11,3,8,Stone);break;
                case 5: // Clock tower visible above a low corner shop.
                    Beam(p,"钟楼街底商",0,-4,0,72,27,30,Brick);
                    Beam(p,"裙楼檐口",0,11,0,78,4,35,Stone);
                    Beam(p,"方钟塔",12,27,5,25,43,24,Tone("#A57555"));
                    Beam(p,"钟楼檐口",12,48,5,31,4,30,Tile);
                    Gable(p,12,49,5,33,28,30,Tile);
                    Round(p,"钟盘",12,34,-9,21,21,3,Canvas);
                    Beam(p,"分针",12,37,-12,1.8f,8,2,Ink);
                    var hour=Beam(p,"时针",9,33,-12,7,2,2,Ink);hour.localRotation=Quaternion.Euler(0,0,25);
                    Window(p,i,-19,-4,-16,24,13);Door(p,9,-5,-16,22,Tile);break;
                case 6: // Low dockside warehouse with roller shutter and stacked parcel crates.
                    Beam(p,"滨河货栈",-1,-1,0,63,34,32,Tone("#8C9788"));
                    var roof=Beam(p,"仓房斜顶",-1,19,0,74,5,42,Tone("#526D73"));roof.localRotation=Quaternion.Euler(0,0,8);
                    Beam(p,"卷闸门",10,-4,-18,25,26,3,Slate);
                    for(int j=0;j<5;j++)Beam(p,"卷闸槽",10,-13+j*5,-20,22,1,1,Tile);
                    Window(p,i,-19,0,-18,16,16);
                    Tray(p,28,-15,-16,Canvas);Tray(p,36,-9,-8,Timber);break;
                default: // Southern gate, masonry piers and a two-tier tiled gatehouse.
                    Beam(p,"南门石基",0,-3,1,79,29,28,Stone);
                    Beam(p,"城门洞",0,-7,-15,19,23,3,Tile);
                    Round(p,"券顶",0,5,-15,19,17,3,Tile);
                    Beam(p,"上层门楼",0,19,2,51,18,23,Brick);
                    Beam(p,"下檐",0,13,0,86,4,33,Tile);
                    Gable(p,0,28,1,68,35,18,Tone("#526762"));
                    Window(p,i,-23,-3,-16,14,14);
                    for(int side=-1;side<=1;side+=2)Beam(p,"门楼挑檐",side*40,15,0,9,4,35,Tile);
                    break;
            }
        }
        void RefreshStreet(int slot){
            int paidMask=0;for(int i=0;i<run.Shops.Count;i++)if(run.Shops[i].Paid)paidMask|=1<<i;
            if(slot==lastLightSlot && paidMask==lastPayMask)return;
            lastLightSlot=slot;lastPayMask=paidMask;
            float dusk=Mathf.SmoothStep(0,1,Mathf.Clamp01(slot/(float)OpeningRun.Slots));
            for(int i=0;i<townPieces.Count;i++){
                var c=dayColors[i];
                var sun=new Color(c.r*.78f,c.g*.75f,c.b*.68f);
                var twilight=new Color(c.r*.37f+.035f,c.g*.44f+.04f,c.b*.54f+.067f);
                townPieces[i].sharedMaterial=Physical.Paint(Color.Lerp(sun,twilight,dusk));
            }
            for(int i=0;i<shopWindows.Length;i++){
                var lit=run.Shops[i].Paid;
                var c=lit?Color.Lerp(Tone("#BC874C"),Tone("#D99445"),dusk):Color.Lerp(Tone("#3C5558"),Tone("#263F49"),dusk);
                foreach(var pane in shopWindows[i])pane.sharedMaterial=Physical.Paint(c);
            }
            foreach(var lamp in streetLamps)
                lamp.sharedMaterial=Physical.Paint(slot>=3?Tone("#C99855"):Tone("#A5A18A"));
        }
        Transform Person(int id){
            var person=Node(root,OpeningRun.Trainers[id].Name,Vector3.zero);Color coat=id==0?Blue:Red;
            Physical.Shape(person,"外套",PrimitiveType.Capsule,new Vector3(0,0,0),new Vector3(17,13,12),coat);
            Physical.Shape(person,"脸",PrimitiveType.Sphere,new Vector3(0,13,-2),new Vector3(13,14,12),Tone("#DFA878"));
            Box(person,"帽檐",new Vector3(1,19,-3),new Vector3(17,5,15),id==0?Dark:Yellow);
            Box(person,"工具包",new Vector3(9,-4,-1),new Vector3(8,10,7),Tone("#9C713D"));
            Box(person,"鞋",new Vector3(0,-11,-1),new Vector3(18,5,10),Ink);
            return person;
        }
    }
}
