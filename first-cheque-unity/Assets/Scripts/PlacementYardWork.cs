using System;
using System.Linq;
using UnityEngine;
using Bay=FirstCheque.PlacementRun.Bay;
using Job=FirstCheque.PlacementRun.Job;

namespace FirstCheque
{
    public partial class FloorGame
    {
        static bool YardBox(string key)=>key=="yardBox0" || key=="yardBox1";
        static bool YardCanLift(string key)=>YardBox(key) || key=="yardBag0" || key=="yardBag1" || key=="yardGun" || key=="yardSpare" || key=="yardOriginal" || key=="yardTransfer";
        static int BoxNo(string key)=>key=="yardBox0"?0:1;
        void YardTap(string target){
            if(yardRun==null || yardRun.Person<0 || yardRun.Finished)return;
            if(yardHand.Length>0 && YardDrop(yardHand,target))return;
            if(YardCanLift(target)){
                yardHand=target;
                if(YardBox(target)){
                    int i=BoxNo(target);string line=yardRun.OpenParcel(i);
                    SaveYard(yardRun);DrawDock(PlacementRun.Names[yardRun.Person]+"亲验"+(i==0?"甲箱":"乙箱")+"。"+yardRun.Top(i)+"。"+line);
                }else{
                    string line=target=="yardGun"?(yardRun.Ready(yardRun.Person)?"枪拿起来了，点学员本人交单，或点自己的签收本代扫。":"对准测试箱上的条码，带学员扫一次。"):
                        target.StartsWith("yardBag")?"拿起箱里一袋六副。点另一只箱子，把这袋移过去，占一个时段。":
                        target=="yardSpare"?"备料袋里有六副手套。点要补入的那一箱，占一个时段。":
                        target=="yardOriginal"?"拿起原联。点已开封的箱子，按里面的原联重印面签。":"拿起中转底纸。点箱子，按底纸上的 A71 重印面签。";
                    DrawDock(line);
                }
                return;
            }
            Say(YardTitle,target=="yardLearner"?PlacementRun.Names[yardRun.Person]+"：“两箱都摆好了，把枪给我，我来交。”":
                target=="yardTest"?"先拿起扫码枪，再对准这里的测试码。":target=="yardSelf"?"拿着扫码枪点这本簿子，工单上就会写投资人的名字。":"先开箱核验，再把箱子放到这里。");
        }
        internal bool YardDrop(string source,string target){
            if(Mode!="yard" || yardRun==null || yardRun.Person<0 || yardRun.Finished || source==target)return false;
            bool ok;int signingPerson=-1;Job signingJob=yardRun.Station;
            if(YardBox(source) && (target=="yardDispatch" || target=="yardHold")){
                int i=BoxNo(source);
                ok=yardRun.Put(i,target=="yardDispatch"?Bay.Dispatch:Bay.Hold);
            }else if((source=="yardSpare" || source=="yardBag0" || source=="yardBag1") && YardBox(target)){
                int from=source=="yardSpare"?-1:source=="yardBag0"?0:1;
                if(from==BoxNo(target)){yardHand="";DrawDock("这袋已经在本箱。拿起后点另一箱才能调货。");return true;}
                ok=yardRun.MoveBag(from,BoxNo(target));
            }else if((source=="yardOriginal" || source=="yardTransfer") && YardBox(target)){
                if(source=="yardOriginal" && !yardRun.Examined(BoxNo(target))){
                    yardHand="";DrawDock("原联压在箱内。先掀盖看过，再拿原联来重贴。");return true;
                }
                ok=yardRun.Relabel(BoxNo(target),source=="yardOriginal");
            }else if(source=="yardGun" && target=="yardTest"){
                ok=yardRun.Calibrate(true);
            }else if(source=="yardGun" && (target=="yardLearner" || target=="yardSelf")){
                if(!yardRun.Ready(yardRun.Person)){Say(YardTitle,"这位学员先要做入门扫码。把枪对准测试箱，再来交单。");return true;}
                if(yardRun.At(0)==Bay.Bench || yardRun.At(1)==Bay.Bench){
                    Say(YardTitle,"师傅把空单推回来：“先把两箱放进货道，再来交单。”");return true;
                }
                signingPerson=yardRun.Person;ok=yardRun.Sign(target=="yardLearner");
            }else return false;
            if(!ok){Say(YardTitle,"这一步还做不了，先看看手边的工单。");return true;}
            yardHand="";if(yardRun.Person<0)yardCandidate=-1;
            SaveYard(yardRun);DrawDock(yardRun.Reply);
            if(signingPerson>=0)ShowHandover(signingPerson,signingJob,target=="yardLearner");
            return true;
        }
        internal void YardCarry(string key,Vector2 at){
            if(!YardCanLift(key) || !yardScene)return;
            if(!yardGhost){
                var source=Targets().FirstOrDefault(t=>t.key==key);
                if(!source)return;
                // The replica follows the pointer; the original collider stays in place for release.
                yardGhost=CastShape.Anchor(yardScene,"手上拿的货物",source.transform.localPosition);
                if(YardBox(key))YardBoxArt(yardGhost,BoxNo(key));
                else if(key.StartsWith("yardBag"))GloveBag(yardGhost,0,.12f,0);
                else ToolArt(yardGhost,key);
                yardGhost.localScale=Vector3.one*.79f;
            }
            var ray=eye.ScreenPointToRay(at);
            var plane=new Plane(eye.transform.forward,yardScene.position+Vector3.up*1.60f);
            if(plane.Raycast(ray,out float t))yardGhost.position=ray.GetPoint(t)-eye.transform.forward*.11f;
        }
        internal void YardRelease(){if(yardGhost){yardGhost.gameObject.SetActive(false);Destroy(yardGhost.gameObject);yardGhost=null;}}
        Transform YardSign(string key,string label,Vector3 at,float w,Action press){
            if(at.y>2){
                foreach(float dx in new[]{-.32f,.32f})CastShape.Seam(yardScene,"吊链",at+new Vector3(dx,.07f,.05f),at+new Vector3(dx,.91f,.82f),.011f,0x4F5A54);
            }else{
                Chunk(yardScene,"月台指路牌立杆",at.x,at.y*.50f,at.z+.03f,.065f,at.y,.065f,0x617C6Fu);
                Chunk(yardScene,"铸铁路牌座",at.x,.05f,at.z,.48f,.10f,.31f,0x48584D);
            }
            var sign=LessonSign(yardScene,label,at,w,.29f,0x344B49u);
            var b=sign.gameObject.AddComponent<BoxCollider>();b.size=new Vector3(w,.32f,.09f);
            Physical.Hit(sign.gameObject,key,label,press);return sign;
        }
        void DockActor(int badge,string name,Vector3 at,string key,Action press,string role){
            var actor=RoomCast.Student(yardScene,badge,name,at,0);
            var b=actor.gameObject.AddComponent<BoxCollider>();b.center=new Vector3(0,1.11f,.04f);b.size=new Vector3(.78f,1.73f,.62f);
            Physical.Hit(actor.gameObject,key,name+" · "+role,press);
            RoomCast.EmptySeat(yardScene,at);
            LessonSign(actor.transform,name+(role=="已签试岗"?"　已签":""),new Vector3(0,1.06f,-.40f),.84f,.25f,
                key=="yardLearner" || yardCandidate==badge?0x326858u:0x4D4D43u);
        }
        Transform YardToolRoot(string key,string label,Vector3 at,Vector3 size,Action press){
            var tool=CastShape.Anchor(yardScene,label,at);
            var b=tool.gameObject.AddComponent<BoxCollider>();b.center=new Vector3(0,.13f,0);b.size=size;
            Physical.Hit(tool.gameObject,key,label,press);return tool;
        }
        static void Chunk(Transform p,string name,float x,float y,float z,float w,float h,float d,uint col){
            CastShape.Box(p,name,new Vector3(x,y,z),new Vector3(w,h,d),col);
        }
        static void YardTag(Transform p,string label,float x,float y,float z,float w,float h,uint col=0x3F5550u){
            LessonSign(p,label,new Vector3(x,y,z),w,h,col);
        }
        void DockTool(string key,string name,Vector3 at){
            var p=YardToolRoot(key,name,at,new Vector3(.90f,.42f,.72f),()=>YardTap(key));
            if(key.StartsWith("yardBag")){
                // The tongs lie flat. A full tool-height volume would cover the carton behind them.
                var hit=p.GetComponent<BoxCollider>();hit.center=new Vector3(0,.045f,-.13f);
                hit.size=new Vector3(.87f,.15f,.55f);
            }
            ToolArt(p,key);YardTag(p,name,0,.03f,-.31f,.87f,.19f,yardHand==key?0x885221u:0x3E4B46u);
        }
        void ToolArt(Transform p,string key){
            if(key=="yardGun"){
                Chunk(p,"橡胶枪座",0,.04f,0,.48f,.07f,.34f,0x4D5550);
                var grip=CastShape.Box(p,"手柄",new Vector3(0,.15f,0),new Vector3(.11f,.25f,.12f),0x303D40);grip.localRotation=Quaternion.Euler(-26,0,0);
                Chunk(p,"扫描头",0,.29f,.02f,.22f,.13f,.23f,0xD38C44);Chunk(p,"红光扫描窗",0,.29f,-.10f,.16f,.044f,.01f,0xC34236);
            }else if(key=="yardSpare")GloveBag(p,0,.12f,0);
            else if(key.StartsWith("yardBag")){
                // A pair of tongs belongs to the open box. Only the copies inside it count as stock.
                for(int side=-1;side<=1;side+=2){
                    Vector3 a=new Vector3(-.16f,.035f,.08f),b=new Vector3(.10f,.065f,side*.095f);
                    CastShape.Seam(p,"取货夹",a,b,.019f,0x73867C);
                    CastShape.Seam(p,"夹爪",b,b+new Vector3(.064f,-.016f,0),.024f,0x40564D);
                }
            }
            else if(key=="yardTest"){
                Chunk(p,"测试箱",0,.17f,0,.58f,.32f,.46f,0xC09A67);Barcode(p,0,.19f,-.236f);
            }else if(key=="yardSelf"){
                Chunk(p,"装订板",0,.05f,0,.49f,.05f,.42f,0x674C39);Chunk(p,"双联工单",0,.085f,0,.42f,.02f,.34f,0xE1D7AA);
                Chunk(p,"弹簧夹",0,.12f,.14f,.20f,.035f,.07f,0x627778);
                CastShape.Seam(p,"签字铅笔",new Vector3(.06f,.12f,-.1f),new Vector3(.21f,.13f,.12f),.018f,0xA9672C);
            }else{
                Chunk(p,"纸盒带",0,.06f,0,.48f,.08f,.37f,key=="yardOriginal"?0x789A87u:0xAD825Fu);
                var tag=CastShape.Anchor(p,"签纸",new Vector3(0,.11f,0));tag.localRotation=Quaternion.Euler(52,0,0);
                Chunk(tag,"联单纸",0,0,0,.42f,.18f,.02f,0xEFE1BF);
                Physical.Label(tag,key=="yardOriginal"?"原联":"A71",new Vector3(0,0,-.012f),.108f,Ink,false);
            }
        }
        static void Barcode(Transform p,float x,float y,float z){
            Chunk(p,"条码标",x,y,z,.31f,.13f,.013f,0xEDE0BF);
            for(int i=0;i<11;i++)Chunk(p,"条码",x-.12f+i*.024f,y,z-.009f,i%3==0?.016f:.007f,.087f,.008f,0x303F3A);
        }
        static void GloveBag(Transform p,float x,float y,float z){
            var bundle=CastShape.Anchor(p,"包扎好的工作手套",new Vector3(x,y,z));
            for(int k=0;k<3;k++){
                float h=k*.033f;
                Chunk(bundle,"针织袖口",-.10f,h,.005f,.099f,.031f,.153f,0x7B9290);
                CastShape.Ball(bundle,"棉线掌面",new Vector3(-.018f,h+.006f,0),new Vector3(.19f,.045f,.172f),0xC6B997);
                for(int j=0;j<4;j++){
                    float len=.082f+.032f*Mathf.Sin(j);
                    var finger=CastShape.Ball(bundle,"分指",new Vector3(.068f+len*.23f,h+.007f,-.057f+j*.035f),
                        new Vector3(len,.033f,.037f),0xD7CBA6);
                    finger.localRotation=Quaternion.Euler(0,(1.5f-j)*5,0);
                }
                var thumb=CastShape.Ball(bundle,"拇指",new Vector3(-.002f,h+.009f,-.089f),new Vector3(.093f,.036f,.043f),0xD0C49F);
                thumb.localRotation=Quaternion.Euler(0,29,0);
            }
            Chunk(bundle,"捆扎带",-.045f,.095f,0,.038f,.012f,.18f,0x7C6C51);
        }
        void WorkSurface(bool day){
            for(int i=0;i<4;i++){
                float x=i%2==0?-2.74f:2.74f,z=i<2?.30f:-1.54f;
                Chunk(yardScene,"工字钢台脚",x,.48f,z,.10f,.95f,.10f,0x465754);
            }
            Chunk(yardScene,"收货钢台",0,.94f,-.59f,5.72f,.13f,2.50f,0x576D67);
            Chunk(yardScene,"桦木操作面",0,1.018f,-.59f,5.66f,.06f,2.46f,day?0xA78359u:0x947C62u);
            for(int i=0;i<5;i++)Chunk(yardScene,"拼木接缝",0,1.050f,-1.55f+.43f*i,5.60f,.003f,.008f,0x886F51);
            foreach(float sx in new[]{-2.68f,2.68f})foreach(float sz in new[]{-1.66f,.49f})
                CastShape.Ball(yardScene,"台角铆钉",new Vector3(sx,1.057f,sz),new Vector3(.045f,.013f,.045f),0x7C8272);
        }
        void DockBay(Bay bay,float x){
            bool ship=bay==Bay.Dispatch;string key=ship?"yardDispatch":"yardHold",name=ship?"放行道":"扣检位";
            var p=YardToolRoot(key,name,new Vector3(x,1.052f,-.16f),new Vector3(1.16f,.40f,1.22f),()=>YardTap(key));
            uint trim=ship?0x446E59u:0xA86D36u;
            Chunk(p,"槽底",0,.04f,0,1.11f,.07f,1.11f,trim);
            if(ship){
                for(int i=0;i<8;i++)CastShape.Seam(p,"输送辊",new Vector3(-.50f,.10f,-.45f+i*.13f),new Vector3(.50f,.10f,-.45f+i*.13f),.044f,0x81928A);
            }else{
                for(int i=0;i<3;i++)Chunk(p,"封检挡杆",(i-1)*.44f,.23f,.48f,.06f,.40f,.06f,trim);
                Chunk(p,"检位横栏",0,.42f,.48f,1.06f,.065f,.06f,trim);
            }
            YardTag(p,name,0,.12f,-.54f,1.01f,.23f,trim);
        }
        void DockParcel(int i){
            var bay=yardRun.At(i);float x=bay==Bay.Bench?(i==0?-.70f:.70f):bay==Bay.Dispatch?-2.35f:2.35f;
            float z=bay==Bay.Bench?-.25f:.02f;
            if(bay!=Bay.Bench)x+=i==0?-.29f:.29f;
            var p=YardToolRoot("yardBox"+i,i==0?"甲箱":"乙箱",new Vector3(x,bay==Bay.Bench?1.06f:1.19f,z),
                new Vector3(.84f,.48f,.64f),()=>YardTap("yardBox"+i));
            var hit=p.GetComponent<BoxCollider>();hit.center=new Vector3(0,.19f,-.053f);
            hit.size=new Vector3(.87f,.40f,.78f);
            if(bay!=Bay.Bench)p.localScale*=.68f;
            YardBoxArt(p,i,true);
        }
        void YardBoxArt(Transform p,int i,bool grabbable=false){
            bool day=yardRun.Station==Job.Day,open=yardRun.Examined(i);
            uint tone=day?0x5C817Bu:0xB48B61u;
            Chunk(p,"箱底",0,.045f,0,.82f,.08f,.60f,tone);
            Chunk(p,"左壁",-.39f,.17f,0,.055f,.30f,.59f,tone);
            Chunk(p,"右壁",.39f,.17f,0,.055f,.30f,.59f,tone);
            Chunk(p,"前箱沿",0,.13f,-.28f,.80f,.22f,.055f,tone);
            Chunk(p,"背板",0,.17f,.27f,.80f,.30f,.055f,tone);
            var lid=CastShape.Anchor(p,"翻盖",new Vector3(0,.31f,.28f));
            if(open){
                lid.localRotation=Quaternion.Euler(105,0,0);
                if(grabbable){
                    var lidHit=lid.gameObject.AddComponent<BoxCollider>();
                    lidHit.center=new Vector3(0,.022f,-.29f);lidHit.size=new Vector3(.85f,.052f,.60f);
                }
            }
            Chunk(lid,"箱盖",0,.022f,-.29f,.85f,.044f,.60f,tone);
            if(!open)Chunk(lid,"封条",0,.047f,-.29f,.085f,.012f,.59f,0xD4B47D);
            if(open && day){
                int bags=Math.Min(4,yardRun.Pieces(i)/6);
                for(int n=0;n<bags;n++)GloveBag(p,n%2==0?-.17f:.17f,.22f+(n/2)*.11f,-.02f);
            }
            if(open && !day)YardTag(p,"原 B17",0,.27f,-.02f,.55f,.17f,0x49695Bu);
            YardTag(p,(i==0?"甲":"乙")+(day?" 12副":yardRun.Top(i).EndsWith("A71")?" A71":" B17"),0,.12f,-.323f,.68f,.19f,
                yardHand=="yardBox"+i?0x87552Fu:0x414E48u);
        }
    }
}
