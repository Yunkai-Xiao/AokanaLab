using System;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        MorningCounter counter;
        void MorningBoard(){
            var visit=OpeningFollowup.FromAdopted(book);
            if(visit==null){OpenReport("decision");return;}
            Prepare("night","bench",null);
            counter=new GameObject("晨班出货口").AddComponent<MorningCounter>();
            counter.transform.SetParent(playerObjects,false);
            counter.Open(eye,visit,()=>{book.morning=visit.Snapshot();Save();},()=>{
                var result=Fund.ApplyOpeningFollowup(book,visit);
                if(result.ok){OpenReport("openingFollowup");Chime();}else counter.ShowError(result.message);
            },()=>OpenReport("decision"),()=>keyboardTarget?keyboardTarget.key:"");
        }
    }

    [DefaultExecutionOrder(82)]
    public sealed partial class MorningCounter : MonoBehaviour
    {
        Camera cam;
        OpeningFollowup run;
        Action save,adopt,leave;
        Func<string> focus;
        Transform stage,art,layer,focusLine;
        readonly Transform[] tickets=new Transform[2];
        readonly Vector3[] home=new Vector3[2];
        int inspect,selected=-1;
        string hint="",lastFocus="";
        bool departureNeedsKey;
        bool artOnSite;
        static readonly Color Paper=Paint("#EBDAB5"), Mint=Paint("#ACC6A9"), Chalk=Paint("#FFF4D9"),
            Ink=Paint("#24342F"), Green=Paint("#315A49"), Rust=Paint("#8D4334"), Teal=Paint("#375D69"), Wood=Paint("#815F43");
        internal static Color Paint(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
        Transform Node(Transform p,string name,float x,float y,float z){
            var t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=new Vector3(x,-y,z);return t;
        }
        Transform Box(Transform p,string name,float x,float y,float z,float w,float h,float d,Color col)=>
            Physical.Shape(p,name,PrimitiveType.Cube,new Vector3(x,-y,z),new Vector3(w,h,d),col).transform;
        Transform Orb(Transform p,string name,float x,float y,float z,float w,float h,float d,Color col)=>
            Physical.Shape(p,name,PrimitiveType.Sphere,new Vector3(x,-y,z),new Vector3(w,h,d),col).transform;
        TextMesh Text(Transform p,string value,float x,float y,float size,Color col,bool center=false,float z=-28){
            var tm=Physical.Label(p,value,new Vector3(x,-y,z),size,col,false);
            tm.anchor=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;tm.alignment=center?TextAlignment.Center:TextAlignment.Left;
            return tm;
        }
        string Lines(string s,int width){
            var b=new System.Text.StringBuilder();int n=0;
            foreach(char c in s){if(n>=width && "，。？！、：”".IndexOf(c)<0){b.Append('\n');n=0;}b.Append(c);n=c=='\n'?0:n+1;}
            return b.ToString();
        }
        void Hit(Transform p,string key,string label,float x,float y,float z,float w,float h,Action act){
            var t=Node(p,label,x,y,z);
            var box=t.gameObject.AddComponent<BoxCollider>();box.size=new Vector3(w,h,2);
            Physical.Hit(t.gameObject,key,label,act);
        }
        void Press(string id,string label,float x,float y,float w,float h,Color col,Action act,float size=20){
            Box(layer,id,x,y,-12,w,h,9,col);Text(layer,label,x,y,size,Chalk,true,-21);
            Hit(layer,id,label,x,y,-38,w,h,act);
        }
        void Clear(Transform t){if(t){t.gameObject.SetActive(false);Destroy(t.gameObject);}}
        internal void Open(Camera camera,OpeningFollowup v,Action write,Action accept,Action back,Func<string> keyboard){
            cam=camera;run=v;save=write;adopt=accept;leave=back;focus=keyboard;
            stage=Node(transform,"出货口", -500,-330,0);
            inspect=v.Visit>=0?v.Visit:Enumerable.Range(0,v.Shops.Count).FirstOrDefault(i=>!v.Shops[i].WasIndependent);
            Fit();Draw();
        }
        void Fit(){
            transform.SetPositionAndRotation(cam.transform.position+cam.transform.forward*1.62f,cam.transform.rotation);
            float scale=Mathf.Min(cam.orthographicSize*2*.985f/660,cam.orthographicSize*2*cam.aspect*.985f/1000);
            transform.localScale=Vector3.one*scale;
        }
        void LateUpdate(){
            Fit();string key=focus();if(lastFocus==key)return;lastFocus=key;Clear(focusLine);
            var point=layer.GetComponentsInChildren<TouchPoint>().FirstOrDefault(p=>p.key==key);
            if(!point)return;
            var c=point.GetComponent<BoxCollider>();var pos=stage.InverseTransformPoint(point.transform.position);
            focusLine=Box(stage,"选中",pos.x,-pos.y+c.size.y*.45f,-65,c.size.x*.80f,4,3,Paint("#FFCF54"));
        }
        public void ShowError(string msg){hint=msg;Draw();}
        void Draw(){
            if(!art || artOnSite!=run.OnSite){
                Clear(art);art=Node(stage,"街景",0,0,0);artOnSite=run.OnSite;BuildShopArt(art,artOnSite);
            }
            Clear(layer);Clear(focusLine);lastFocus="";layer=Node(stage,"本次回访",0,0,0);
            for(int i=0;i<tickets.Length;i++)tickets[i]=null;
            var shop=run.Visit>=0?run.Shops[run.Visit]:null;
            Box(layer,"晨班黑板",500,32,-7,990,62,6,Green);
            Text(layer,run.OnSite?shop.Name+"  /  晨班出货口":"夜航  /  晨班回访",21,30,26,Chalk);
            Text(layer,run.OnSite?"08:"+ (run.Used*5).ToString("00")+"　　头车 08:"+(shop.Cutoff*5).ToString("00")+" 截单":"08:00　　陈楠今早只能跑一家",662,31,20,Chalk);
            SetVanOut(run.OnSite && (run.Used>=shop.Cutoff || shop.Delivered==shop.Trays && !run.AwaitingInspection));
            if(!run.OnSite){Plan();return;}
            if(run.Finished){Report();return;}
            Field();
        }
        void Plan(){
            Box(layer,"待访钥匙板",276,384,0,536,337,8,Wood);
            Text(layer,"晨班钥匙  /  等人上门的店",24,239,22,Chalk);
            var candidates=Enumerable.Range(0,run.Shops.Count).Where(run.CanVisit).ToArray();
            for(int j=0;j<candidates.Length;j++){
                int id=candidates[j];var s=run.Shops[id];float x=148+(j%2)*255,y=291+(j/2)*69;
                var tint=inspect==id?Mint:Paper;
                Box(layer,s.Name,x+9,y,-9,210,51,6,tint);
                Orb(layer,"钥匙环",x-101,y-10,-13,22,23,5,Paint("#9F854B"));
                Orb(layer,"环心",x-101,y-10,-17,12,13,3,Wood);
                Box(layer,"钥匙杆",x-101,y+9,-15,6,25,4,Paint("#BC9954"));
                Box(layer,"钥匙齿",x-96,y+18,-16,12,4,5,Paint("#BC9954"));
                string role=id==run.Visit?"上门":id==run.Call?"电话":s.WasPaid?"已开通":"未开通";
                Text(layer,s.Name,x-76,y-10,22,Ink);Text(layer,s.WasIndependent?role+"　采购等验货":role+"　还差"+(s.PracticeNeeded-s.LastPractice)+"次核单",x-76,y+14,16,Ink);
                Hit(layer,"morningShop"+id,s.Name,x,y,-34,236,58,()=>{inspect=id;hint="";Draw();});
            }
            var read=run.Shops[inspect];
            Box(layer,"晨配单",770,384,-1,440,337,6,Paper);
            Box(layer,"黄铜夹",772,220,-12,87,8,4,Paint("#997A4B"));
            Text(layer,read.Name+"　晨配单",569,243,26,Ink);
            string opportunity=read.RenewalAtNoon && read.WasPaid?"店长中午报续费名单，想看店员自己交一次单。":
                read.TrialStores>0 && read.WasPaid?(read.WasIndependent?"店员能自己交足八筐。采购还要和陈楠当面验货，才肯签三家分店的试点。":"采购带着三家分店来验收。头车八筐全收，才签三个月试点。"):
                read.WasPaid?"厨房按第一辆车的签收数备货。":"昨天没开通。今天能帮店员补上，昨晚的月费已经结清。";
            Text(layer,Lines(opportunity,18),568,301,19,Ink);
            Text(layer,"接通设备 "+read.LastSetup+"/"+read.SetupNeeded+"　独立核单 "+read.LastPractice+"/"+read.PracticeNeeded,568,367,20,Ink);
            Text(layer,"头车 "+read.Trays+" 筐　08:"+(read.Cutoff*5).ToString("00")+" 截单",568,404,19,Ink);
            Press("bookVisit",inspect==run.Visit?"已约上门":"拿这家钥匙",663,466,182,53,Green,()=>{run.PlanVisit(inspect);departureNeedsKey=false;hint="陈楠上门去"+read.Name+"。出发前还可以改约。";save();Draw();});
            if(run.CanCall(inspect))Press("bookCall",inspect==run.Call?"取消电话":"先给店长打电话",873,466,201,53,Teal,()=>{
                run.PlanCall(inspect==run.Call?-1:inspect);hint=run.Call<0?"电话约定已撤。":read.Name+"可照纸单先收"+read.PaperTrays+"筐。";save();Draw();},18);
            string assignment=departureNeedsKey && run.Visit<0?"还没拿钥匙。先选要去的店，点「拿这家钥匙」。":
                "上门 "+(run.Visit<0?"待定":run.Shops[run.Visit].Name)+"　电话 "+(run.Call<0?"未约":run.Shops[run.Call].Name);
            Text(layer,assignment,567,524,departureNeedsKey?16:18,Ink);
            Box(layer,"调度台",500,606,-2,990,96,7,Green);
            Press("morningBack","收起钥匙",98,605,150,53,Teal,leave,18);
            string route=run.Call>=0?run.CallForecast(run.Call):
                hint==""?"选一家上门。也可以先通知另一家，让没等到陈楠的店员照纸单收货。":hint;
            Text(layer,Lines(route,32),187,603,17,Chalk);
            Press("morningGo","出发  /  占 1 天",854,605,244,56,Rust,()=>{
                if(!run.Dispatch()){departureNeedsKey=run.Visit<0;ShowError("先选门店，再拿钥匙。");return;}
                hint=run.PendingDevice.HasValue?run.Reply:
                    (run.Call>=0?run.Shops[run.Call].Name+"先用纸单收"+run.Shops[run.Call].Delivered+"筐。":"")+
                    "看货签，把两筐货分别拖到对应工位，再决定让谁签收。";save();Draw();
            });
        }
        void Field(){
            var s=run.Shops[run.Visit];
            CounterTop(layer);
            Box(layer,"交接黑板",500,244,-4,963,70,6,Green);
            string text=hint!=""?hint:run.Reply;
            Text(layer,Lines(text,46),38,242,19,Chalk);
            if(run.PendingDevice.HasValue)Devices();else SortTickets();
            Box(layer,"晨班进度",500,624,-3,965,52,6,Green);
            Text(layer,"本次余 "+(run.Remaining*5)+" 分钟　 /　店员核单 "+s.Practice+"/"+s.PracticeNeeded+"　 /　头车签收 "+s.Delivered+" / "+s.Trays+" 筐",39,622,19,Chalk);
        }
        void Devices(){
            var missing=run.PendingDevice.Value;
            Text(layer,"收银台自检   /   未连通："+OpeningFollowup.DeviceName(missing),43,310,24,Chalk);
            Text(layer,"找到这件设备，把线接到收银台。每次试接用五分钟。",43,353,20,Chalk);
            for(int i=0;i<4;i++){
                var device=(OpeningFollowup.Device)i;float x=138+i*242;
                DeviceProp(layer,device,x,431);
                Press("cable"+i,"接"+OpeningFollowup.DeviceName(device),x,520,193,59,Teal,()=>{
                    if(run.Connect(device)){hint=run.Reply;save();AnimateWork(false);Draw();}
                },21);
                Hit(layer,"device"+i,OpeningFollowup.DeviceName(device),x,431,-45,172,94,()=>{
                    if(run.Connect(device)){hint=run.Reply;save();AnimateWork(false);Draw();}
                });
            }
        }
        void DeviceProp(Transform parent,OpeningFollowup.Device d,float x,float y){
            Box(parent,"设备底座",x,y+28,-8,105,15,33,Ink);
            if(d==OpeningFollowup.Device.Scanner){
                var h=Box(parent,"握柄",x-4,y,-11,18,49,19,Teal);h.localRotation=Quaternion.Euler(0,0,-22);
                Box(parent,"扫码头",x+9,y-22,-16,61,22,29,Ink);Box(parent,"红光",x+31,y-22,-33,8,15,3,Rust);
            }else if(d==OpeningFollowup.Device.Till){
                Box(parent,"机座",x,y+4,-12,93,39,22,Teal);Box(parent,"显示屏",x,y-24,-17,65,24,11,Ink);
                for(int j=0;j<5;j++)Box(parent,"按键",x-31+j*15,y+2,-27,9,9,4,Paper);
            }else if(d==OpeningFollowup.Device.Scale){
                Box(parent,"秤身",x,y+6,-14,87,23,34,Teal);Box(parent,"秤盘",x,y-13,-15,117,10,38,Paper);
                Box(parent,"秤读数",x,y+7,-34,43,11,3,Ink);
            }else{
                Box(parent,"票机",x,y+5,-12,82,41,28,Teal);Box(parent,"纸卷",x,y-23,-12,59,23,10,Paper);
                Box(parent,"出口",x,y-7,-28,51,5,3,Ink);
            }
        }
        static readonly string[] Bins={"待分","可售货架","客人预留","退回厨房"};
        void SortTickets(){
            for(int i=0;i<3;i++){
                int bn=i+1;float x=171+i*327;
                CrateBay(layer,bn,x,461);
                Box(layer,"工位铭牌",x,502,-25,151,28,4,Paper);
                Text(layer,Bins[bn],x,502,19,Ink,true,-31);
                Hit(layer,"bin"+bn,Bins[bn],x,461,-37,307,112,()=>PlaceSelected(bn));
            }
            for(int i=0;i<2;i++){
                int k=i;var slip=run.Slips[i];float x=252+496*i;
                string name=(i==0?"甲":"乙")+"签";
                bool laid=slip.Placed!=OpeningFollowup.Bin.Unsorted;
                float tx=laid?171+((int)slip.Placed-1)*327+(i==0?-67:67):x;
                float ty=laid?454:341;
                var card=Node(layer,name,tx,ty,laid?-54:-36);tickets[i]=card;home[i]=card.localPosition;
                var cargo=Node(card,"实物货筐",laid?0:-151,0,-3);
                cargo.localScale=Vector3.one*(laid?.92f:1.23f);
                Parcel(cargo,(int)slip.correct-1,slip.Pieces);
                var label=laid?Node(layer,"留底联",x+35,341,-13):Node(card,"随货联",53,0,-9);
                Box(label,"货签",0,0,0,310,85,4,laid?Mint:Paper);
                Box(label,"夹子",-122,-37,-4,29,10,5,Wood);
                Text(label,name+"　"+slip.Pieces+"件"+(laid?"　已放入"+Bins[(int)slip.Placed]:""),-133,-22,16,Ink);
                Text(label,Lines(slip.Text,15),-137,13,19,Ink);
                if(laid){
                    Box(card,"筐牌",0,15,-21,70,24,3,selected==i?Mint:Paper);
                    Text(card,name,0,15,16,Ink,true,-25);
                    Hit(layer,"counterCopy"+k,name,x,341,-35,466,102,()=>SelectSlip(k));
                }else{
                    if(selected==i)Box(card,"黄铜夹",0,-48,0,67,5,3,Rust);
                }
                var collider=card.gameObject.AddComponent<BoxCollider>();collider.size=laid?new Vector3(124,42,4):new Vector3(466,102,3);
                Physical.Hit(card.gameObject,"ticket"+i,name,()=>SelectSlip(k));
            }
            if(run.AwaitingInspection){
                Press("morningInspect","和采购一起验货、会签  /  5分钟",500,557,520,61,Teal,()=>{
                    bool used=run.InspectWithBuyer();hint=run.Reply;if(used){save();AnimateWork(false);}Draw();
                },21);
                return;
            }
            WorkTool("clerk",true,"让店员自己核单",252,()=>Handover(true));
            var shop=run.Shops[run.Visit];
            if(run.Used<shop.Cutoff && shop.Delivered<shop.Trays)
                WorkTool("courier",false,"陈楠签收，赶头车",740,()=>Handover(false));
            else Text(layer,shop.Delivered==shop.Trays?"头车已收货":"头车已经截单",731,557,21,Chalk,true);
        }
        void WorkTool(string key,bool clerk,string label,float x,Action act){
            HandoverTool(layer,clerk,x-132,556);
            Box(layer,"台签",x+29,558,-15,232,53,5,Paper);
            var s=run.Shops[run.Visit];
            string outcome=clerk?(s.PracticeNeeded-s.Practice>1?"店员练一次":"店员可学会交班"):"赶这车"+s.Trays+"筐货";
            Text(layer,label,x+29,547,20,Ink,true);Text(layer,"5分钟　"+outcome,x+29,570,15,Ink,true);
            Hit(layer,key,label,x,558,-60,372,66,act);
        }
        void SelectSlip(int i){selected=i;hint="拿起"+(i==0?"甲":"乙")+"筐。对照货签，点要放进去的工位。";Draw();}
        void PlaceSelected(int bin){
            if(selected<0){ShowError("先拿一筐货，再点工位。也可以直接把货筐拖过去。");return;}
            if(run.Place(selected,(OpeningFollowup.Bin)bin)){hint="这筐放到了"+Bins[bin]+"。签收前可以重新摆。";selected=-1;save();Draw();}
        }
        static int SlipNumber(string key)=>key=="ticket0" || key=="counterCopy0"?0:key=="ticket1" || key=="counterCopy1"?1:-1;
        internal void CarrySlip(string key,Vector2 pointer,Vector2? press=null){
            int i=SlipNumber(key);if(i<0 || !tickets[i])return;
            var t=tickets[i];t.GetComponent<Collider>().enabled=false;
            float depth=cam.WorldToScreenPoint(stage.position).z;
            var p=stage.InverseTransformPoint(cam.ScreenToWorldPoint(new Vector3(pointer.x,pointer.y,depth)));
            if(press.HasValue && !key.StartsWith("counterCopy")){
                Vector2 start=press.Value;
                p+=home[i]-stage.InverseTransformPoint(cam.ScreenToWorldPoint(new Vector3(start.x,start.y,depth)));
            }
            t.localPosition=new Vector3(p.x,p.y,-73);
        }
        internal void ReleaseSlip(){
            for(int i=0;i<2;i++)if(tickets[i]){
                tickets[i].localPosition=home[i];tickets[i].GetComponent<Collider>().enabled=true;
            }
        }
        internal bool DropSlip(string source,string dest){
            int i=SlipNumber(source);if(i<0)return false;
            int bin=0;
            if(dest.StartsWith("bin"))int.TryParse(dest.Substring(3),out bin);
            else {int other=SlipNumber(dest);if(other>=0)bin=(int)run.Slips[other].Placed;}
            if(bin<1 || bin>3)return false;selected=i;PlaceSelected(bin);return true;
        }
        void Handover(bool clerk){
            bool used=run.HandOver(clerk?OpeningFollowup.FinishWith.Clerk:OpeningFollowup.FinishWith.Courier);
            hint=run.Reply;selected=-1;if(used){save();AnimateWork(clerk);}Draw();
        }
        void Report(){
            var s=run.Shops[run.Visit];
            Box(layer,"交接存根",500,430,-3,970,425,7,Paper);
            Text(layer,s.Name+"　晨班交接单",46,259,29,Ink);
            Text(layer,"头车送出 "+s.Delivered+" / "+s.Trays+" 筐　　店员核单 "+s.LastPractice+" → "+s.Practice+" / "+s.PracticeNeeded,47,326,24,Green);
            string result=s.Ready?"店员下次可以自己交单。":"下次交班还得有人帮。";
            if(run.SavedRenewals>0)result+="店长签了下月续费。";
            if(run.NewTrialStores>0)result+="采购订了"+run.NewTrialStores+"家分店试点，共"+run.TrialFeesYuan+"元。";
            Text(layer,Lines(result,36),47,388,22,Ink);
            var others=run.OtherStoreResults();
            if(others.Length>0)Text(layer,Lines(others[0],45),47,454,18,Ink);
            if(others.Length>1)Text(layer,"归档后可翻看另外门店的回执。",47,518,17,Ink);
            else if(!string.IsNullOrEmpty(hint))Text(layer,Lines(hint,45),47,518,16,Ink);
            Press("recordMorning","签收并入账  /  1天",748,591,402,62,Green,adopt,22);
        }
    }
}
