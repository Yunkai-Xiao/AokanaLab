using System.Collections;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        bool animateFirstDrawer,firstDrawerMoving;
        bool FreshShopTitle=>book==null || book.stage=="firstCounter";
        const int MorningSandwiches=10,ChilledSandwiches=6;
        const float DrawerTravel=1.64f;
        const uint Fridge=0x52746F,Stainless=0xA0AE9E,Creme=0xDBCBA6;

        void FirstShopCounter(bool open,bool animate){
            Prepare("night","firstShop",null);
            var scene=playerObjects;
            var worker=RoomCast.Student(scene,0,"晚班店员 阿莲",new Vector3(-1.83f,0,1.20f),0,true);
            worker.transform.localRotation=Quaternion.Euler(0,12,0);
            var founderAtShop=RoomCast.Person(scene,"night",new Vector3(1.72f,0,1.07f),-17,true);

            var fridge=CastShape.Anchor(scene,"打烊前的冷藏抽屉",new Vector3(-.27f,1.255f,.04f));
            var drawer=FirstColdDrawer(fridge,out var front);
            var stock=FirstKitchenTicket(scene);
            var stockLine=Physical.Label(stock,"厨房做 10 份",new Vector3(0,-.096f,-.042f),.164f,Ink,false);
            var pantry=Physical.Label(stock,"冷柜　待盘",new Vector3(0,.103f,-.043f),.148f,Ink,false);
            if(!open){
                var hit=fridge.gameObject.AddComponent<BoxCollider>();hit.size=new Vector3(2.03f,.75f,1.27f);hit.center=new Vector3(0,.40f,-.085f);
                Physical.Hit(fridge.gameObject,"start","拉开冷柜",StartSeason);
                Say("阿莲","");return;
            }
            void Recount(){
                int count=drawer.Cast<Transform>().Count(child=>child.name=="鸡蛋三明治");
                pantry.text="冷柜有 "+count+" 份";stockLine.text="厨房做 "+(MorningSandwiches-count)+" 份";
            }
            void CountAndInvite(){
                Recount();firstDrawerMoving=false;guideChanged=true;
                FirstShopInvitation(scene,founderAtShop);
            }
            firstDrawerMoving=animate;
            if(animate){
                Say("阿莲 · 晚班店员","帮我拉到底，最里头还有一排。");
                StartCoroutine(OpenColdDrawer(drawer,front,stockLine,pantry,worker,CountAndInvite));
            }else{SetDrawerOpen(drawer,front,1);CountAndInvite();}
        }
        void FirstShopInvitation(Transform scene,RoomCast founderAtShop){
            void Meet(){Goto("talk","night");}
            var who=founderAtShop.gameObject.AddComponent<BoxCollider>();
            who.center=new Vector3(0,1.19f,0);who.size=new Vector3(.8f,1.68f,.63f);
            Physical.Hit(founderAtShop.gameObject,"firstMeeting","和沈禾谈谈投资",Meet);
            var nameplate=LessonSign(scene,"和沈禾谈投资",new Vector3(1.87f,1.52f,.92f),1.22f,.248f,0x695340);
            var plateHit=nameplate.gameObject.AddComponent<BoxCollider>();plateHit.size=new Vector3(1.23f,.27f,.08f);
            nameplate.SetParent(founderAtShop.transform,true);
            if(!D.evidence.Any(e=>e.id==VisitClue.id)){
                FirstApron(scene,()=>{book.firstShiftVisit=true;BeginVisit();});
            }else{
                LessonSign(scene,"晚班已记入手记",new Vector3(-1.91f,1.32f,-.27f),1.31f,.24f,0x456651);
            }
            Say("沈禾 · 夜航创始人","还剩六份，明早只做四份。店长每月付我们680块，用夜航给厨房报数。可软件没提醒阿莲看冷柜。我想改好它，再卖给别家。你愿意出钱的话，咱们谈谈你占多少股份，一起把这张单改好。");
        }
        static void SetDrawerOpen(Transform drawer,Transform front,float travel){
            drawer.localPosition=Vector3.back*(DrawerTravel*travel);
            // The hinged bin front folds down once it clears the refrigerator casing.
            float fold=Mathf.Clamp01((travel-.48f)/.52f);
            front.localRotation=Quaternion.Euler(-76f*fold,0,0);
        }
        IEnumerator OpenColdDrawer(Transform drawer,Transform front,TextMesh ticket,TextMesh pantry,RoomCast worker,System.Action recount){
            float start=Time.unscaledTime;
            while(drawer && Time.unscaledTime-start<.66f){
                float travel=Mathf.SmoothStep(0,1,(Time.unscaledTime-start)/.66f);
                SetDrawerOpen(drawer,front,travel);
                yield return null;
            }
            if(!drawer || !ticket || !pantry)yield break;
            SetDrawerOpen(drawer,front,1);recount();worker.React(true);
        }
        static Transform FirstKitchenTicket(Transform scene){
            var p=CastShape.Anchor(scene,"厨房的明早备货单",new Vector3(1.32f,1.60f,-.56f));
            p.localRotation=Quaternion.Euler(44,-7,0);
            Chunk(p,"木夹",0,0,0,1.14f,.89f,.05f,0x70583C);
            Chunk(p,"备货联",0,0,-.025f,1.055f,.80f,.019f,Creme);
            Chunk(p,"票夹",0,.39f,-.055f,.41f,.069f,.055f,Stainless);
            Physical.Label(p,"明早要 10 份",new Vector3(0,.268f,-.043f),.137f,Ink,false);
            Chunk(p,"合计分隔线",0,.012f,-.039f,.89f,.009f,.005f,0x8F8671);
            return p;
        }
        static Transform FirstColdDrawer(Transform root,out Transform front){
            Chunk(root,"机壳底板",0,.074f,.02f,2.03f,.14f,1.13f,Fridge);
            Chunk(root,"后壳",0,.42f,.55f,2.05f,.81f,.12f,Fridge);
            Chunk(root,"保温面板",0,.775f,.025f,2.07f,.112f,1.18f,0x8B9E8E);
            foreach(float side in new[]{-1f,1f})Chunk(root,"双层保温侧板",side*.98f,.409f,.03f,.092f,.71f,1.13f,Fridge);
            Chunk(root,"机脚",-0.75f,.028f,-.405f,.23f,.056f,.19f,0x4C5144);Chunk(root,"机脚",.75f,.028f,-.405f,.23f,.056f,.19f,0x4C5144);
            var label=CastShape.Anchor(root,"冷藏标",new Vector3(.46f,.837f,-.02f));label.localRotation=Quaternion.Euler(90,0,0);
            Chunk(label,"温度牌",0,0,0,.52f,.18f,.015f,Fridge);
            Physical.Label(label,"4°C",new Vector3(0,0,-.021f),.134f,Cream,false);
            var draw=CastShape.Anchor(root,"不锈钢抽屉",Vector3.zero);
            Chunk(draw,"食物托盘",0,.19f,-.02f,1.86f,.10f,1.05f,Stainless);
            foreach(float side in new[]{-.90f,.90f})Chunk(draw,"抽屉折边",side,.264f,-.02f,.045f,.123f,1.00f,0x899D92);
            Chunk(draw,"后排阶梯托盘",0,.314f,.213f,1.79f,.145f,.47f,0x849F94);
            for(int i=0;i<ChilledSandwiches;i++){
                bool back=i>=3;
                FirstSandwich(draw,new Vector3((i%3-1)*.59f+(back?-.050f:.055f),back?.394f:.244f,back?.243f:-.322f),back);
            }
            front=CastShape.Anchor(draw,"抽屉折叠挡板",new Vector3(0,.144f,-.566f));
            Chunk(front,"冷柜门板",0,.279f,0,1.915f,.558f,.09f,0x587A73);
            Chunk(front,"抽屉把手左座",-.39f,.356f,-.098f,.087f,.09f,.18f,Stainless);
            Chunk(front,"抽屉把手右座",.39f,.356f,-.098f,.087f,.09f,.18f,Stainless);
            Chunk(front,"银色把手",0,.36f,-.194f,.89f,.088f,.084f,0xCED0B2);
            for(int i=0;i<4;i++)Chunk(front,"压纹",-.78f+i*.054f,.156f,-.049f,.017f,.09f,.011f,Fridge);
            return draw;
        }
        static void FirstSandwich(Transform p,Vector3 at,bool back){
            var food=CastShape.Anchor(p,"鸡蛋三明治",at);
            food.localRotation=Quaternion.Euler(0,-12,0);
            SandwichLayer(food,.00f,.057f,0xB9844F);
            SandwichLayer(food,.055f,.057f,0xE0C98F);
            SandwichLayer(food,.111f,.035f,0x839663);
            SandwichLayer(food,.145f,.044f,0xD8B165);
            SandwichLayer(food,.187f,.064f,0xE4D19E);
            SandwichLayer(food,.25f,.022f,0xCA9E66);
            uint paper=back?0x6C978Au:0xC48B67u;
            Chunk(food,"油纸封条",-.078f,.275f,-.044f,.064f,.01f,.211f,paper);
            Chunk(food,"油纸折边",-.078f,.147f,-.164f,.064f,.25f,.010f,paper);
        }
        static void SandwichLayer(Transform p,float low,float thick,uint tint){
            var a=new Vector3(-.205f,low,-.16f);var b=new Vector3(.205f,low,-.16f);var c=new Vector3(-.169f,low,.173f);
            var up=Vector3.up*thick;
            CastShape.Patch(p,"切面",tint,a+up,c+up,b+up);
            CastShape.Patch(p,"前缘",tint,a,a+up,b+up,b);
            CastShape.Patch(p,"斜边",tint,b,b+up,c+up,c);
            CastShape.Patch(p,"侧缘",tint,c,c+up,a+up,a);
        }
        void FirstApron(Transform scene,System.Action act){
            var apron=CastShape.Anchor(scene,"阿莲的备用围裙",new Vector3(-1.90f,1.27f,-.38f));
            var cloth=CastShape.Anchor(apron,"折好的工作围裙",new Vector3(0,.09f,0));cloth.localRotation=Quaternion.Euler(0,-12,0);
            Chunk(cloth,"靛蓝棉布",0,0,0,.75f,.086f,.49f,0x526A68);
            Chunk(cloth,"兜口",0,.051f,-.10f,.30f,.026f,.15f,0x68847E);
            CastShape.Seam(cloth,"系带",new Vector3(-.33f,.04f,.16f),new Vector3(-.46f,.05f,.26f),.021f,Creme);
            YardTag(apron,"帮阿莲盘货",0,.015f,-.35f,1.39f,.24f,0x48645B);
            var b=apron.gameObject.AddComponent<BoxCollider>();b.size=new Vector3(1.21f,.30f,.91f);b.center=new Vector3(0,.07f,-.04f);
            Physical.Hit(apron.gameObject,"firstShift","帮阿莲盘货 · 记进手记要用两天",act);
        }
    }
}
