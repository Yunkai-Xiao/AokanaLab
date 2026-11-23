using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public partial class MorningCounter
    {
        Transform deliveryVan,clerkArm,driverArm;
        Coroutine vanMotion,workingGesture;
        bool vanLeft;
        Vector3 parkingSpot;

        void BuildShopArt(Transform layer,bool atShop){
            if(vanMotion!=null)StopCoroutine(vanMotion);
            if(workingGesture!=null)StopCoroutine(workingGesture);
            vanMotion=null;workingGesture=null;vanLeft=false;driverArm=null;clerkArm=null;
            var mortar=Paint("#B3AB91");var tile=Paint("#CFBE9E");var shade=Paint("#475B5C");
            var iron=Paint("#485555");var cream=Paint("#E6D4AF");
            Box(layer,"烘焙间外墙",500,140,88,984,142,5,mortar);
            for(int row=0;row<4;row++){
                for(int col=0;col<12;col++){
                    float x=42+col*85+(row%2)*33;
                    if(x<979)Box(layer,"旧砖",x,85+row*31,83,79,27,4,row%2==0?tile:Paint("#C8B699"));
                }
            }
            Box(layer,"出货平台",500,197,60,984,33,8,Paint("#888476"));
            Box(layer,"平台边的防撞胶",500,208,51,984,6,4,Paint("#555956"));
            Box(layer,"出货口",260,137,75,307,119,6,iron);
            Box(layer,"门内背光",260,144,70,286,101,5,shade);
            for(int i=0;i<(atShop?4:7);i++)
                Box(layer,"卷起的铝闸",260,80+5*i,62,291,4,4,i%2==0?Paint("#82908A"):Paint("#727D78"));
            Box(layer,"门框左滑轨",108,138,54,8,129,5,iron);
            Box(layer,"门框右滑轨",412,138,54,8,129,5,iron);
            Box(layer,"檐口",258,79,50,324,9,11,Paint("#966952"));
            Box(layer,"檐口阴面",258,84,46,319,3,5,Paint("#775642"));
            for(int i=0;i<4;i++)Box(layer,"防撞条",412,145+i*12,48,8,6,3,i%2==0?cream:Paint("#C79349"));

            var bakeryWindow=Node(layer,"烘焙间长窗",512,125,73);
            Box(bakeryWindow,"窗框",0,0,0,142,71,4,iron);
            for(int i=0;i<3;i++){
                Box(bakeryWindow,"玻璃",-45+i*45,-1,-4,39,60,3,Paint("#8DA6A0"));
                Box(bakeryWindow,"窗内吊灯",-45+i*45,-14,-7,18,6,2,Paint("#D4B880"));
            }
            Box(bakeryWindow,"排气口",0,40,-1,145,6,4,Paint("#918473"));
            var pipe=Node(layer,"雨水管",43,135,62);
            Box(pipe,"镀锌竖管",0,0,0,9,120,5,Paint("#798C88"));
            for(int j=0;j<3;j++)Box(pipe,"管箍",0,-49+j*47,-4,13,5,3,iron);

            var rack=Node(layer,"不锈钢烤盘架",154,140,42);
            for(int i=0;i<2;i++){
                float x=i==0?-23:23;
                Box(rack,"立柱",x,9,0,4,87,4,Paint("#A3ACA0"));
                Orb(rack,"脚轮",x,54,0,10,10,5,iron);
            }
            for(int i=0;i<3;i++){
                Box(rack,"浅烤盘",0,-9+20*i,-3,52,4,5,Paint("#A8AA93"));
                for(int j=0;j<3;j++)Orb(rack,"有刀痕的面包",-15+j*15,-14+20*i,-6,15,10,6,Paint("#C99250"));
            }
            var person=Node(layer,atShop?"早班店员":"陈楠",264,155,38);
            DrawBaker(person,atShop);
            for(int n=0;n<2;n++){
                var crate=Node(layer,"叠好的周转筐",362+n*9,185-n*15,40-n*6);
                Box(crate,"筐身",0,0,0,46,18,7,Paint("#987046"));
                Box(crate,"筐口",0,-8,-3,50,4,8,Paint("#BC9060"));
                for(int i=0;i<4;i++)Box(crate,"透气孔",-16+i*10,2,-5,6,4,2,Paint("#68533D"));
            }
            Box(layer,"装货月台边线",787,199,48,294,2,2,Paint("#C0B295"));
            deliveryVan=Node(layer,"面包配送冷藏车",776,153,43);parkingSpot=deliveryVan.localPosition;
            Orb(deliveryVan,"车身投影",16,39,13,257,12,8,Paint("#64665F"));
            DrawVan(deliveryVan);
        }

        void DrawBaker(Transform p,bool apron){
            var skin=Paint("#B77E5E");var cap=Paint("#E5D7B8");var jacket=Paint(apron?"#6C8C81":"#A76843");
            var cloth=Paint(apron?"#365954":"#574D48");var hair=Paint("#493F37");
            Box(p,"左裤腿",-10,34,0,13,26,9,cloth);Box(p,"右裤腿",10,34,0,13,26,9,cloth);
            Box(p,"工作鞋",-12,47,-2,17,6,9,hair);Box(p,"工作鞋",12,47,-2,17,6,9,hair);
            Orb(p,"工服肩部",0,1,0,48,33,16,jacket);
            Box(p,"工服",0,12,0,35,26,14,jacket);
            Box(p,"围裙胸襟",0,8,-8,25,31,3,cloth);
            Box(p,"围裙下摆",0,24,-8,38,13,3,cloth);
            Box(p,"帆布围裙兜",0,13,-11,18,8,2,Paint("#9A9278"));
            Box(p,"领口",0,-14,-2,12,9,10,skin);
            Orb(p,"面庞",1,-26,-2,26,29,16,skin);
            Orb(p,"发髻",-12,-28,2,14,16,11,hair);
            Orb(p,"工作帽",0,-39,-1,30,13,18,cap);
            Box(p,"短帽檐",7,-36,-10,23,4,6,cap);
            Box(p,"眼睛",7,-27,-11,3,2,2,hair);
            Orb(p,"鼻尖",12,-24,-8,5,4,5,skin);
            var rest=Node(p,"左臂",-17,0,-2);
            Box(rest,"上臂",-2,8,0,12,22,10,jacket);
            Orb(rest,"扶台的手",-3,20,-3,10,11,8,skin);
            clerkArm=Node(p,"递单的手臂",18,-2,-8);
            var sleeve=Box(clerkArm,"手肘",3,6,0,12,18,8,jacket);
            sleeve.localRotation=Quaternion.Euler(0,0,18);
            Box(clerkArm,"前臂",11,13,-2,16,8,7,jacket);
            Orb(clerkArm,"右手",20,13,-4,10,9,6,skin);
            var paper=Box(clerkArm,"收货签",24,8,-7,12,14,2,Paint("#E6D7AA"));
            paper.localRotation=Quaternion.Euler(0,0,-12);
        }

        void DrawVan(Transform p){
            var body=Paint("#D6D3AE");var bright=Paint("#E8DFC1");var blue=Paint("#376B70");
            var glass=Paint("#4D6C72");var metal=Paint("#68716B");var rubber=Paint("#343D3D");
            Box(p,"保温货厢",-24,-4,0,145,62,21,body);
            Box(p,"冷机",-64,-39,0,49,12,17,bright);
            for(int i=0;i<6;i++)Box(p,"冷机散热片",-82+i*6,-39,-9,3,7,2,metal);
            Box(p,"厢体包边",-24,-34,-2,146,4,22,bright);
            Box(p,"车厢门板",-21,-3,-12,131,48,3,bright);
            Box(p,"货厢腰线",-24,10,-15,141,8,3,blue);
            Box(p,"门缝",-70,-4,-16,2,48,2,metal);
            for(int j=0;j<2;j++)Box(p,"车厢门铰",-86,-16+29*j,-16,9,3,2,metal);
            Box(p,"厢门拉手",-62,0,-17,4,12,2,metal);
            Box(p,"下车踏板",-25,29,-6,150,9,9,metal);
            Box(p,"底盘",0,29,2,195,8,13,rubber);
            Box(p,"驾驶室",74,1,1,53,50,19,body);
            Box(p,"车头",98,11,1,36,30,19,body);
            Box(p,"汽车顶",71,-24,0,50,5,21,bright);
            Box(p,"驾驶窗",74,-11,-11,36,22,3,glass);
            var slope=Box(p,"倾斜的挡风玻璃",99,-6,-7,7,29,10,glass);
            slope.localRotation=Quaternion.Euler(0,0,25);
            Orb(p,"司机侧脸",77,-13,-14,10,12,5,Paint("#B98662"));
            Box(p,"司机帽",78,-18,-15,12,4,4,Paint("#405A57"));
            driverArm=Node(p,"驾驶员伸手",74,-4,-15);
            Box(driverArm,"工装衣袖",4,-1,0,11,4,3,blue);
            Box(p,"车门把手",58,5,-11,7,2,2,metal);
            Box(p,"车前灯",111,9,-11,9,6,3,Paint("#EBCF84"));
            Box(p,"后视镜",100,-8,-13,8,4,3,rubber);
            Box(p,"车前保险杠",108,24,-8,21,6,9,metal);
            Box(p,"尾灯",-97,16,-11,4,9,6,Paint("#AF6651"));
            for(int j=0;j<2;j++){
                float x=j==0?-63:78;
                Orb(p,"胎壁",x,29,-9,34,34,14,rubber);
                Orb(p,"轮毂",x,29,-17,17,17,4,metal);
                Orb(p,"轴心",x,29,-20,7,7,2,body);
            }
        }

        // The sloping walls read as open containers from the fixed counter camera.
        // All instances share one flat-faced mesh, including redraws during dragging.
        static Mesh crateWallMesh;
        static Mesh CrateWallMesh(){
            if(crateWallMesh)return crateWallMesh;
            var ring=new[]{new Vector2(-.5f,.5f),new Vector2(.5f,.5f),
                           new Vector2(.42f,-.5f),new Vector2(-.42f,-.5f)};
            var vertices=new Vector3[24];var tris=new int[36];int face=0;
            Vector3 Corner(int i,float z)=>new Vector3(ring[i].x,ring[i].y,z);
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
                int n=face*4,j=face*6;
                vertices[n]=a;vertices[n+1]=b;vertices[n+2]=c;vertices[n+3]=d;
                tris[j]=n;tris[j+1]=n+1;tris[j+2]=n+2;tris[j+3]=n;tris[j+4]=n+2;tris[j+5]=n+3;face++;
            }
            Face(Corner(0,-.5f),Corner(1,-.5f),Corner(2,-.5f),Corner(3,-.5f));
            Face(Corner(3,.5f),Corner(2,.5f),Corner(1,.5f),Corner(0,.5f));
            for(int i=0;i<4;i++){int j=(i+1)%4;Face(Corner(j,-.5f),Corner(i,-.5f),Corner(i,.5f),Corner(j,.5f));}
            crateWallMesh=new Mesh{name="收货筐斜壁",vertices=vertices,triangles=tris};
            crateWallMesh.RecalculateNormals();crateWallMesh.RecalculateBounds();return crateWallMesh;
        }
        Transform SlopedWall(Transform p,string name,float x,float y,float z,float w,float h,float d,Color color){
            var wall=Node(p,name,x,y,z);wall.localScale=new Vector3(w,h,d);
            wall.gameObject.AddComponent<MeshFilter>().sharedMesh=CrateWallMesh();
            wall.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Physical.Paint(color);return wall;
        }
        void Strip(Transform p,string name,float ax,float ay,float bx,float by,float z,float width,Color color){
            float dx=bx-ax,dy=by-ay;
            var strip=Box(p,name,(ax+bx)/2,(ay+by)/2,z,Mathf.Sqrt(dx*dx+dy*dy),width,2,color);
            strip.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(dy,dx)*Mathf.Rad2Deg);
        }

        void CounterTop(Transform p){
            Color[] boards={Paint("#85634B"),Paint("#906D50"),Paint("#826048"),Paint("#8B694D")};
            Box(p,"榉木工作台",500,426,15,985,432,10,Paint("#5E4739"));
            for(int i=0;i<7;i++){
                float y=242+i*60;
                Box(p,"拼木台板",500,y,8,978,58,5,boards[i%boards.Length]);
                for(int j=0;j<3;j++){
                    float x=75+j*323+(i%3)*29;
                    Strip(p,"顺木纹的刀痕",x,y+13,x+67+(i%2)*34,y+11,4,1.3f,Paint("#71533F"));
                }
                if(i%3==0){
                    float x=i==0?903:i==3?77:707;
                    Orb(p,"木结外圈",x,y-11,4,31,4,1.5f,Paint("#785A44"));
                    Orb(p,"木结",x+2,y-11,2.7f,15,2,1,Paint("#5D493D"));
                }
            }
            Box(p,"桌前端包边",500,638,3,985,10,8,Paint("#614737"));
            Box(p,"磨亮的桌沿",500,632,2,984,3,4,Paint("#AC8860"));
        }

        void Parcel(Transform parent,int kind,int quantity){
            var p=parent;var brass=Paint("#AD8950");
            Orb(p,"筐底投影",2,23,5,90,11,2,Paint("#665442"));
            if(kind==1){
                if(quantity>1)SlopedWall(p,"另一份已封的袋子",-22,-2,0,43,44,8,Paint("#977B54"));
                SlopedWall(p,"折底牛皮袋",0,2,-2,74,43,12,Paint("#AD8353"));
                SlopedWall(p,"上口折边",0,-17,-9,64,10,3,Paint("#98714A"));
                Strip(p,"袋侧的压痕",-29,-10,-21,17,-10,2,Paint("#846342"));
                Strip(p,"绕袋棉绳",1,-18,5,23,-12,3,Paint("#D0C59F"));
                Strip(p,"横向棉绳",-31,-9,33,-6,-12,3,Paint("#D0C59F"));
                var knot=Node(p,"绳结",2,-8,-15);
                Orb(knot,"左耳",-5,-2,0,12,5,3,Paint("#9C804A")).localRotation=Quaternion.Euler(0,0,27);
                Orb(knot,"右耳",5,-3,0,12,5,3,Paint("#9C804A")).localRotation=Quaternion.Euler(0,0,-32);
                Strip(knot,"绳尾",1,0,8,10,-2,2,Paint("#D4C8A7"));
                var tag=Node(p,"客人的取货条",22,3,-15);tag.localRotation=Quaternion.Euler(0,0,-13);
                Box(tag,"纸条",0,0,0,24,24,2,Paint("#E2CBA0"));
                Orb(tag,"穿绳孔",-3,-8,-2,4,4,2,brass);
                Strip(tag,"签名字迹",-7,4,-2,1,-2,1.8f,Paint("#5C6262"));
                Strip(tag,"签名字迹",-2,1,5,4,-2,1.8f,Paint("#5C6262"));return;
            }
            if(kind==2){
                var steel=Paint("#456764");var rim=Paint("#789388");
                SlopedWall(p,"回收筐槽",0,2,-1,91,47,10,steel);
                SlopedWall(p,"筐内衬",0,-6,-8,74,22,3,Paint("#344B49"));
                for(int i=0;i<Mathf.Clamp(quantity,1,4);i++)
                    Orb(p,"待清点的餐包",-23+(i%3)*21,-10+(i/3)*7,-11,23,13,6,Paint("#9C7855"));
                Box(p,"前防撞边",0,12,-14,82,16,5,rim);
                for(int i=0;i<5;i++)Box(p,"筐格通风口",-31+i*15,12,-17,8,4,2,steel);
                Box(p,"回库单",23,-3,-17,19,21,2,Paint("#D1BD9B"));
                Box(p,"退库铁夹",23,-13,-19,23,7,4,Paint("#92513B"));
                Box(p,"铁夹提手",23,-18,-19,10,5,3,Paint("#8B8B76"));return;
            }
            SlopedWall(p,"柳条面包篮",0,5,0,94,41,10,Paint("#927044"));
            SlopedWall(p,"亚麻布",0,-1,-8,80,27,2,Paint("#C0A97C"));
            int count=Mathf.Clamp(quantity,1,4);
            for(int i=0;i<count;i++){
                float x=count==1?0:(i-(count-1)*.5f)*Mathf.Min(29,62f/(count-1));
                var bun=Node(p,"当晨的面包",x,-8+(i%2)*3,-13-i);
                bun.localRotation=Quaternion.Euler(0,0,i%2==0?14:-12);
                Orb(bun,"焦黄表皮",0,0,0,25,30,11,Paint(i%2==0?"#B47D42":"#AA713D"));
                Strip(bun,"烤开的割纹",-8,-5,-1,-9,-7,2.8f,Paint("#D5B27A"));
                Strip(bun,"烤开的割纹",-4,4,5,-1,-7,2.8f,Paint("#D5B27A"));
            }
            SlopedWall(p,"藤编前壁",0,15,-19,87,17,4,Paint("#A37F51"));
            for(int i=0;i<7;i++)Strip(p,"篮身编条",-34+i*11,10,-30+i*11,20,-22,2,Paint("#80613E"));
            Box(p,"柳条包边",0,8,-22,87,4,3,Paint("#B69363"));
        }

        void CrateBay(Transform p,int bin,float x,float y){
            var g=Node(p,"收货工位",x,y,0);
            var dark=Paint("#394B49");var pine=Paint("#9D7951");var metal=Paint("#74837D");
            if(bin==1){
                Box(g,"烘焙架背条",0,-40,0,281,8,5,metal);
                for(int i=0;i<2;i++){
                    float sx=i==0?-136:136;
                    Box(g,"不锈钢架柱",sx,-2,-3,7,89,5,metal);
                    Strip(g,"货架侧托",sx,-27,sx*1.06f,20,-8,5,metal);
                }
                SlopedWall(g,"散热网暗面",0,-5,0,275,55,3,Paint("#645D4D"));
                for(int j=0;j<11;j++)Strip(g,"细钢丝",-124+j*25,-28,-122+j*24,18,-5,2,metal);
                for(int j=0;j<4;j++)Box(g,"横向钢丝",0,-21+j*13,-6,268,2,2,metal);
                Box(g,"架前沿",0,25,-9,294,9,6,Paint("#8B9687"));
                Box(g,"价签槽",0,39,-10,204,21,4,dark);return;
            }
            if(bin==2){
                Box(g,"预留柜背板",0,-3,0,291,86,7,Paint("#6E5541"));
                for(int i=0;i<3;i++){
                    float cx=-93+i*93;
                    Box(g,"独立木格",cx,-8,-5,84,54,3,Paint("#554637"));
                    Orb(g,"黄铜夹钉",cx,-35,-10,6,6,3,Paint("#B59960"));
                    Box(g,"木格下沿",cx,17,-9,85,5,4,pine);
                }
                for(int i=0;i<4;i++)Box(g,"硬木隔板",-140+i*93,-7,-8,6,66,7,pine);
                Box(g,"橱柜顶沿",0,-42,-6,300,8,7,Paint("#99734D"));
                Box(g,"橱柜底枋",0,33,-11,298,28,6,Paint("#795B41"));
                for(int i=0;i<2;i++)Orb(g,"铜铆钉",i==0?-121:121,37,-15,5,5,2,Paint("#BD9A62"));
                return;
            }
            SlopedWall(g,"周转大筐内腔",0,-1,0,299,84,7,Paint("#476663"));
            SlopedWall(g,"洗过的筐底",0,-9,-4,265,49,3,Paint("#34504E"));
            for(int i=0;i<8;i++)Box(g,"筐底加强筋",-112+i*32,-8,-6,3,36,2,Paint("#47605B"));
            Box(g,"后口沿",0,-43,-6,299,7,5,Paint("#67857A"));
            SlopedWall(g,"回收筐前壁",0,25,-9,289,39,6,Paint("#627F75"));
            for(int i=0;i<9;i++)Box(g,"条形提手与通风孔",-112+i*28,18,-13,17,5,2,Paint("#3E5A55"));
            Box(g,"前沿翻边",0,6,-12,299,6,5,Paint("#839388"));
            Box(g,"厨房筐挂扣",-123,1,-13,13,15,4,Paint("#A36A47"));
        }

        void HandoverTool(Transform p,bool clerk,float x,float y){
            var art=Node(p,clerk?"交班双联本":"验货签收章",x,y,-15);
            if(clerk){
                art.localRotation=Quaternion.Euler(0,0,-6);
                Box(art,"硬封底",0,1,0,63,40,4,Paint("#534B42"));
                Box(art,"蓝色复写联",1,1,-3,58,37,2,Paint("#587583"));
                Box(art,"留底黄联",0,-1,-5,57,35,2,Paint("#BBA474"));
                Box(art,"正联",0,-3,-7,54,31,2,Paint("#D6C498"));
                Box(art,"压条",-24,-3,-9,5,31,3,Paint("#727165"));
                for(int i=0;i<3;i++)Box(art,"核数横格",2,-10+i*7,-9,37,1,1,Paint("#9C947A"));
                Strip(art,"记账铅笔",14,14,28,-18,-12,4,Paint("#865B40"));
            }else{
                Box(art,"印台外壳",11,7,0,48,24,5,Paint("#434D4B"));
                Box(art,"朱砂印泥",11,5,-4,39,17,3,Paint("#8B4C42"));
                Box(art,"章底",-8,7,-7,36,14,7,Paint("#5C4435"));
                Box(art,"黄铜章箍",-8,1,-10,29,6,4,Paint("#A18650"));
                Orb(art,"木柄",-8,-8,-7,16,21,9,Paint("#755541"));
                Orb(art,"印章圆头",-8,-17,-8,24,15,10,Paint("#8D6546"));
            }
        }
        void SetVanOut(bool departed){
            if(!deliveryVan || vanLeft==departed)return;
            vanLeft=departed;
            if(vanMotion!=null){StopCoroutine(vanMotion);vanMotion=null;}
            if(!departed){deliveryVan.localPosition=parkingSpot;deliveryVan.gameObject.SetActive(true);return;}
            vanMotion=StartCoroutine(DriveOff(deliveryVan));
        }
        IEnumerator DriveOff(Transform van){
            float elapsed=0;
            while(van && elapsed<.7f){
                elapsed+=Time.unscaledDeltaTime;
                float t=Mathf.Clamp01(elapsed/.7f);
                van.localPosition=parkingSpot+Vector3.right*(450*t*t);
                yield return null;
            }
            if(van)van.gameObject.SetActive(false);
            vanMotion=null;
        }
        void AnimateWork(bool taught){
            if(workingGesture!=null)StopCoroutine(workingGesture);
            if(clerkArm)clerkArm.localRotation=Quaternion.identity;
            if(driverArm)driverArm.localRotation=Quaternion.identity;
            workingGesture=StartCoroutine(PassSlip(taught?clerkArm:driverArm,taught?26:38));
        }
        IEnumerator PassSlip(Transform arm,float turn){
            float elapsed=0;
            while(arm && elapsed<.5f){
                elapsed+=Time.unscaledDeltaTime;
                float t=Mathf.Clamp01(elapsed/.5f);
                arm.localRotation=Quaternion.Euler(0,0,Mathf.Sin(t*Mathf.PI)*turn);
                yield return null;
            }
            if(arm)arm.localRotation=Quaternion.identity;
            workingGesture=null;
        }
    }
}

