using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        OpeningTable table;
        bool DragDesk=>Mode=="opening" || Mode=="morning" || Mode=="schoolDesk";
        bool FullDesk=>DragDesk || Mode=="terms" || Mode=="finalRecords" || Mode=="offerRecords";
        TouchPoint mapPressed;
        Vector2 mapPressAt;
        void CancelMapDrag(){
            if(Mode=="yard" || Mode=="firstMonday")YardRelease();
            if(Mode=="liquidity")LiquidityRelease();
            if(Mode=="liquidityLoad")FreightRelease();
            if(!mapPressed)return;
            mapPressed=null;if(Mode=="opening" && table)table.ReleaseStaff();
            if(Mode=="morning" && counter)counter.ReleaseSlip();
            if(Mode=="schoolDesk" && schoolDesk)schoolDesk.ReleaseBadge();
        }
        void OnApplicationFocus(bool focused){if(!focused)CancelMapDrag();}
        void OnGUI(){
            bool yard=Mode=="yard";
            bool monday=Mode=="firstMonday" && replies.Count==0;
            bool morning=Mode=="morning" && counter;
            bool school=Mode=="schoolDesk" && schoolDesk;
            bool capital=Mode=="liquidity" && replies.Count==0;
            bool freight=Mode=="liquidityLoad" && replies.Count==0;
            if((!capital && !freight && !yard && !monday && !school && !morning && (Mode!="opening" || !table)) || check || paused || sealing)return;
            var e=Event.current;
            if(e.button!=0 || (e.type!=EventType.MouseDown && e.type!=EventType.MouseDrag && e.type!=EventType.MouseUp))return;
            // Queued events retain the press coordinates even if release lands in the same rendered frame.
            var at=new Vector2(e.mousePosition.x,Screen.height-e.mousePosition.y);
            Physics.SyncTransforms();
            if(e.type==EventType.MouseDown){
                mapPressed=Pick(at);mapPressAt=at;keyboardTarget=null;
            }else if(e.type==EventType.MouseDrag){
                if(mapPressed && (at-mapPressAt).sqrMagnitude>16){
                    if(capital)LiquidityCarry(mapPressed.key,at);
                    else if(freight)FreightCarry(mapPressed.key,at);
                    else if(monday)MondayCarry(mapPressed.key,at);
                    else if(yard)YardCarry(mapPressed.key,at);
                    else if(school)schoolDesk.CarryBadge(mapPressed.key,at,mapPressAt);
                    else if(morning)counter.CarrySlip(mapPressed.key,at,mapPressAt);else table.CarryStaff(mapPressed.key,at);
                }
            }else if(mapPressed){
                var source=mapPressed;
                var dest=Pick(at);
                CancelMapDrag();
                if(dest && source!=dest && (capital?LiquidityDrop(source.key,dest.key):freight?FreightDrop(source.key,dest.key):monday?MondayDrop(source.key,dest.key):yard?YardDrop(source.key,dest.key):school?schoolDesk.DropBadge(source.key,dest.key):morning?counter.DropSlip(source.key,dest.key):table.DropStaff(source.key,dest.key)))Tick();
                else if(dest==source)Use(source);
            }
            e.Use();
        }
        void OpeningBoard(){
            Prepare("night","bench",null);
            table=new GameObject("门店调度沙盘").AddComponent<OpeningTable>();
            table.transform.SetParent(playerObjects,false);
            table.Open(eye,OpeningDraft(),SaveOpening,AdoptOpening,()=>Goto("site"),
                ()=>Time.unscaledTime<noteUntil?notice:"",()=>Paused,()=>keyboardTarget?keyboardTarget.key:"");
        }
    }

    [DefaultExecutionOrder(80)]
    public sealed partial class OpeningTable : MonoBehaviour
    {
        Camera eye;
        Transform root,ink,keys;
        OpeningRun run;
        Action<OpeningRun> save,adopt;
        Action back;
        Func<string> notice,focus;
        Func<bool> paused;
        readonly Renderer[] litWindows=new Renderer[8];
        readonly Transform[] people=new Transform[2];
        readonly OpeningRun.Work[] jobs={OpeningRun.Work.Connect,OpeningRun.Work.Teach};
        int selected=-1, inspected=2;
        string hint="",lastFocus="";
        bool moving;
        Transform selection;
        public int Slot=>run.Slot;
        public int Paid=>run.PaidCount;
        public int Independent=>run.IndependentCount;
        public bool Busy=>moving;
        static string NameOf(OpeningRun.Work work)=>work==OpeningRun.Work.Connect?"接机":"带教";

        internal void Open(Camera cam,OpeningRun draft,Action<OpeningRun> keep,Action<OpeningRun> submit,
            Action leave,Func<string> message,Func<bool> isPaused,Func<string> keyboardFocus){
            eye=cam;run=draft;save=keep;adopt=submit;back=leave;notice=message;paused=isPaused;focus=keyboardFocus;
            root=transform;Background();people[0]=Person(0);people[1]=Person(1);
            for(int i=0;i<people.Length;i++){
                int trainer=i;
                var box=people[i].gameObject.AddComponent<BoxCollider>();
                box.center=new Vector3(0,4,-20);box.size=new Vector3(30,42,8);
                Physical.Hit(people[i].gameObject,"pawn"+i,OpeningRun.Trainers[i].Name,()=>{
                    if(!run.Finished && !moving && !paused())Choose(trainer);
                });
            }
            if(!run.Finished)inspected=Array.FindIndex(run.Shops.ToArray(),s=>s.Available(run.Slot) && !s.Paid);
            if(inspected<0)inspected=0;
            Fit();Redraw();
        }
        void Fit(){
            transform.SetPositionAndRotation(eye.transform.position+eye.transform.forward*1.65f,eye.transform.rotation);
            float s=Mathf.Min(eye.orthographicSize*2*.98f/680,eye.orthographicSize*2*eye.aspect*.98f/1000);
            transform.localScale=Vector3.one*s;
        }
        void LateUpdate(){
            Fit();string current=focus();if(current==lastFocus)return;
            lastFocus=current;
            if(selection){Destroy(selection.gameObject);selection=null;}
            var item=root.GetComponentsInChildren<TouchPoint>().FirstOrDefault(t=>t.key==current);
            if(!item)return;
            var bounds=item.GetComponent<BoxCollider>();var p=item.transform.localPosition;
            selection=Node(root,"键盘所选",new Vector3(p.x,p.y-bounds.size.y*.46f,-67));
            Box(selection,"选中",Vector3.zero,new Vector3(bounds.size.x*.82f,4,2),Yellow);
        }
        void Remove(Transform t){if(t){t.gameObject.SetActive(false);Destroy(t.gameObject);}}
        void Hit(string id,string label,float x,float y,float w,float h,Action pressed){
            var t=Node(keys,label,P(x,y,-65));var box=t.gameObject.AddComponent<BoxCollider>();
            box.size=new Vector3(w,h,5);Physical.Hit(t.gameObject,id,label,()=>{if(!moving&&!paused())pressed();});
        }
        void Button(string id,string label,float x,float y,float w,float h,Color tint,Action press,float size=19){
            Slab(ink,id,x,y,-23,w,h,tint,6);Words(ink,label,x,y,size,White,true,-31);
            Hit(id,label,x,y,w,h,press);
        }
        Vector2 LastPosition(int trainer){
            for(int i=run.Slot-1;i>=0;i--){
                var v=run.Planned(trainer,i);if(v.HasValue)return Stop(trainer,v.Value.Store);
            }
            return new Vector2(trainer==0?337:372,272);
        }
        Vector2 Stop(int trainer,int shop)=>Pins[shop]+new Vector2(trainer==0?-39:37,13);
        static Vector2[] Route(Vector2 start,Vector2 destination){
            if(start.x>=318 && start.x<=396 && Mathf.Abs(start.y-273)<6)
                return new[]{start,new Vector2(destination.x>356?396:316,273),destination};
            if((start.x<356)==(destination.x<356))return new[]{start,destination};
            bool east=destination.x>356;
            return new[]{start,new Vector2(east?316:396,273),new Vector2(east?396:316,273),destination};
        }
        static Vector2 Along(Vector2[] path,float proportion){
            float length=0;
            for(int i=1;i<path.Length;i++)length+=Vector2.Distance(path[i-1],path[i]);
            float remaining=length*proportion;
            for(int i=1;i<path.Length;i++){
                float segment=Vector2.Distance(path[i-1],path[i]);
                if(remaining<=segment && segment>.001f)return Vector2.Lerp(path[i-1],path[i],remaining/segment);
                remaining-=segment;
            }
            return path[path.Length-1];
        }
        static int TrainerKey(string key)=>key=="staff0" || key=="pawn0"?0:key=="staff1" || key=="pawn1"?1:-1;
        internal void CarryStaff(string key,Vector2 pointer){
            int trainer=TrainerKey(key);
            if(run.Finished || moving || paused() || trainer<0)return;
            // The carried miniature must not hide the shop under the pointer on release.
            people[trainer].GetComponent<BoxCollider>().enabled=false;
            float depth=eye.WorldToScreenPoint(transform.position).z;
            var at=transform.InverseTransformPoint(eye.ScreenToWorldPoint(new Vector3(pointer.x,pointer.y,depth)));
            people[trainer].localPosition=new Vector3(at.x,at.y+14,-74);
        }
        internal void ReleaseStaff(){
            if(!moving)for(int i=0;i<2;i++){
                var p=LastPosition(i);people[i].localPosition=P(p.x,p.y,-48);
                people[i].GetComponent<BoxCollider>().enabled=!run.Finished;
            }
        }
        void Redraw(){
            Remove(ink);Remove(keys);Remove(selection);selection=null;lastFocus="";
            ink=Node(root,"当班记录",Vector3.zero);keys=Node(root,"可操作的物件",Vector3.zero);
            Words(ink,"夜航  /  门店开通现场",27,34,26,Cream);
            Words(ink,OpeningRun.TimeAt(run.Slot)+(run.Finished?"　收班":"　轮到交班"),351,34,24,Yellow);
            Words(ink,"付费 "+run.PaidCount+" 家　 独立交班 "+run.IndependentCount+" 家",724,34,20,Cream);
            RefreshStreet(run.Slot);
            for(int i=0;i<run.Shops.Count;i++){
                int shop=i;var s=run.Shops[i];var p=Pins[i];
                bool current=s.Available(run.Slot);
                string state=s.Independent?"已能交班":s.Paid?(run.Slot>=s.End?"已付费 · 需带教":"已付费"):current?"可派人 · "+OpeningRun.TimeAt(s.End)+"前":run.Slot>=s.End?"错过开通":OpeningRun.TimeAt(s.Start)+"接班";
                Slab(ink,"搪瓷门牌",p.x,p.y+47,-28,128,45,shop==inspected?Dark:Tone("#E9DBAF"));
                Words(ink,s.Name,p.x,p.y+36,20,shop==inspected?White:Ink,true);
                Words(ink,state,p.x,p.y+56,15,shop==inspected?Cream:Ink,true);
                if(current)Slab(ink,"当班标记",p.x-56,p.y+35,-33,5,16,Yellow);
                Hit("store"+i,s.Name,p.x,p.y+12,125,116,()=>SelectStore(shop));
            }
            for(int i=0;i<2;i++){
                var a=LastPosition(i);
                people[i].localPosition=P(a.x,a.y,-48);
                people[i].GetComponent<TouchPoint>().enabled=!run.Finished;
                people[i].GetComponent<BoxCollider>().enabled=!run.Finished;
                var plan=run.Finished?null:run.Planned(i,run.Slot);
                if(plan.HasValue){
                    var dest=Stop(i,plan.Value.Store);var col=i==0?Blue:Red;
                    var path=Route(a,dest);
                    for(int j=1;j<path.Length;j++){
                        int n=Mathf.Max(2,Mathf.CeilToInt(Vector2.Distance(path[j-1],path[j])/10));
                        for(int k=0;k<n;k+=2)Stroke(ink,Vector2.Lerp(path[j-1],path[j],k/(float)n),Vector2.Lerp(path[j-1],path[j],(k+1)/(float)n),-29,4,col);
                    }
                    Slab(ink,"目的地",dest.x,dest.y,-30,11,11,col);
                }
            }
            if(run.Finished)EndOfShift();else Dispatch();
            string note=notice();if(!string.IsNullOrEmpty(note))hint=note;
            Words(ink,hint.Length==0?(run.Finished?"可以照原班表再试一次，比较两种安排。":"先选人，再点门店。接通设备才有月费，店员学会交班才好续约。"):hint,
                26,638,18,Cream);
        }
        void SelectStore(int index){
            inspected=index;
            if(selected>=0 && !run.Finished){
                var s=run.Shops[index];
                if(!s.Available(run.Slot))hint=s.Name+"的交班时间是 "+s.Window+"。";
                else if(run.Assign(selected,run.Slot,index,jobs[selected])){
                    hint=OpeningRun.Trainers[selected].Name+"去"+s.Name+NameOf(jobs[selected])+"，"+
                        (run.CrossesRiver(selected,run.Slot,index)?"过桥后能做":"这趟能做")+run.WorkUnits(selected,run.Slot,index,jobs[selected])+"项。出发前还能改派。";save(run);selected=-1;
                }else hint="这家店的这项工作已经有人接了。";
            }
            Redraw();
        }
        void Choose(int trainer){selected=trainer;hint="点一家正在交班的门店，把"+OpeningRun.Trainers[trainer].Name+"派过去。";Redraw();}
        internal bool DropStaff(string source,string dest){
            int trainer=TrainerKey(source);
            if(run.Finished || moving || paused() || trainer<0 ||
                !dest.StartsWith("store") || !int.TryParse(dest.Substring(5),out int shop))return false;
            selected=trainer;SelectStore(shop);return true;
        }
        void Dispatch(){
            var shop=run.Shops[inspected];
            var projected=OpeningRun.Restore(run.Snapshot());
            projected.Step();
            var next=projected.Shops[inspected];
            Words(ink,"门 店 交 接 簿",724,104,17,Green);
            Words(ink,shop.Name,724,143,31,Ink);
            Words(ink,"交接　"+shop.Window,724,181,19,Ink);
            Words(ink,"营业　"+shop.TradingHours,724,207,16,Ink);
            Words(ink,Wrap(shop.Brief,13),724,261,19,Ink);
            Words(ink,"接机　"+Progress(shop.Setup,next.Setup,shop.SetupNeeded),724,317,20,Ink);
            Words(ink,"练习　"+Progress(shop.Practice,next.Practice,shop.PracticeNeeded),724,347,20,Ink);
            string forecast;
            if(shop.End<=run.Slot)forecast=shop.Independent?"这家店已能独立交班。":shop.Paid?"已付费，交班还得有人帮。":"已错过这次开通。";
            else if(shop.Start>run.Slot)forecast=OpeningRun.TimeAt(shop.Start)+" 才有人交班。";
            else if(next.Independent)forecast="这一趟结束，店员能独立交班。";
            else if(next.Paid)forecast="这班能开通，交班还得有人帮。";
            else if(shop.End==run.Slot+1)forecast="照这样派，关店前来不及开通。";
            else forecast="这班开不了，后面还有时间。";
            Words(ink,"本班预计",724,378,15,Green);
            Words(ink,forecast,724,406,17,Ink);
            if(selected>=0){
                int t=selected;
                Button("connect","接设备",769,452,103,44,jobs[t]==OpeningRun.Work.Connect?Blue:Dark,()=>SetJob(t,OpeningRun.Work.Connect));
                Button("teach","教交班",905,452,103,44,jobs[t]==OpeningRun.Work.Teach?Red:Dark,()=>SetJob(t,OpeningRun.Work.Teach));
                if(run.Planned(t,run.Slot).HasValue)Button("free","撤回这趟安排",847,495,200,34,Dark,()=>{
                    run.Unassign(t,run.Slot);save(run);hint="这半小时重新留空。";selected=-1;Redraw();},16);
                else Words(ink,"工作可改，点门店下达安排。",724,493,16,Ink);
            }else{
                Words(ink,"林晗接旧机快，陈楠会教店员。",724,456,16,Ink);
                Words(ink,"过河会耽搁一项工作。",724,483,16,Ink);
            }
            for(int i=0;i<2;i++){
                int t=i;float x=144+i*232;
                var v=run.Planned(i,run.Slot);string where=v.HasValue?run.Shops[v.Value.Store].Name+" · "+NameOf(v.Value.Task):"待派 · "+NameOf(jobs[i]);
                var col=selected==i?Green:i==0?Blue:Red;
                Slab(ink,"带教工牌",x,572,-23,222,65,col,7);
                Slab(ink,"工牌铜扣",x-98,571,-30,6,24,Yellow);
                Words(ink,OpeningRun.Trainers[i].Name+(i==0?"  /  工程师":"  /  店长"),x,557,20,White,true);
                Words(ink,where,x,584,17,Cream,true);
                Hit("staff"+i,OpeningRun.Trainers[i].Name,x,572,222,65,()=>Choose(t));
            }
            Button("step","出发　半小时",816,571,252,63,Red,()=>StartCoroutine(Travel()),23);
            Button("mapBack","暂离现场",564,571,153,51,Dark,back,17);
        }
        static string Progress(int now,int next,int total)=>next==now?now+" / "+total:now+" → "+next+" / "+total;
        void SetJob(int trainer,OpeningRun.Work job){jobs[trainer]=job;hint="已选"+NameOf(job)+"。点门店派出"+OpeningRun.Trainers[trainer].Name+"。";Redraw();}
        static string Wrap(string s,int count){
            var b=new System.Text.StringBuilder();for(int i=0;i<s.Length;i++){if(i>0&&i%count==0)b.Append('\n');b.Append(s[i]);}return b.ToString();
        }
        IEnumerator Travel(){
            moving=true;
            var from=new[]{LastPosition(0),LastPosition(1)};var to=(Vector2[])from.Clone();
            for(int i=0;i<2;i++){var v=run.Planned(i,run.Slot);if(v.HasValue)to[i]=Stop(i,v.Value.Store);}
            var routes=new[]{Route(from[0],to[0]),Route(from[1],to[1])};
            for(float u=0;u<1;){
                if(!paused()){
                    u=Mathf.Min(1,u+Time.unscaledDeltaTime/.8f);
                    for(int i=0;i<2;i++){var p=Along(routes[i],Mathf.SmoothStep(0,1,u));people[i].localPosition=P(p.x,p.y-Mathf.Abs(Mathf.Sin(4*Mathf.PI*u))*3,-55);}
                }
                yield return null;
            }
            var r=run.Step();save(run);selected=-1;moving=false;
            var events=r.Changes.Where(c=>c.Learned||c.Opened||c.ClosedUnpaid).Select(c=>run.Shops[c.Store].Name+(c.Learned?"能独立交班了":c.Opened?"开始付费":"错过开通"));
            hint=string.Join("，",events)+"。";
            if(hint=="。")hint="这半小时结束。可点门店查看接机和练习的进度。";
            Redraw();
        }
        void EndOfShift(){
            var s=run.Shops[inspected];
            Words(ink,"夜 航 交 班 回 执",724,109,18,Green);Words(ink,"首月月费",724,160,24,Ink);
            Words(ink,run.MonthlyFees+" 元",724,207,35,Ink);Words(ink,"还要跟班　"+(run.PaidCount-run.IndependentCount)+" 家",724,254,20,Ink);
            Words(ink,s.Name,724,324,24,Ink);
            Words(ink,s.Independent?"店员明天能自己交班。":s.Paid?"已经付费，交班还得有人帮。":"这次没能按时开通。",724,367,18,Ink);
            Words(ink,"短期看月费，续约看能否自立。",724,445,16,Green);
            Button("mapAdopt","采用本班　1天 / 1万元",205,570,343,63,Red,()=>{adopt(run);if(this && gameObject.activeInHierarchy)Redraw();},21);
            Button("mapRetry","照这班重排",500,570,187,57,Blue,()=>{
                run=run.Restart(true);save(run);inspected=2;selected=-1;hint="原班表已留好。点一个人和另一家店，就能试不同排法。";Redraw();});
            Button("mapBack","暂离现场",819,570,173,53,Dark,back);
        }
    }
}
