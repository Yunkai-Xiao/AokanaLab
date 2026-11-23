using System;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class BenchPlay
    {
        Action<int,string> bookShift;
        Action<string> visitorLeaves;
        ShiftRun shift;
        FloorGame shiftHost;
        Transform shiftSet, shiftControls, apron;
        readonly Transform[] stations=new Transform[2], packets=new Transform[2], signals=new Transform[2];
        readonly Transform[,] backlog=new Transform[2,3];
        readonly TextMesh[] laneText=new TextMesh[2], laneCount=new TextMesh[2];
        TextMesh crewSign;
        float tickRemainder;
        float resultOpened;
        Vector2 lastWorkPointer;
        bool clearWorkPointer;
        string shiftNote;
        int noteUntil;
        int shiftSeed;
        bool returnToSite;
        int[] previousShift;
        readonly int[] heardResolved=new int[2];
        readonly int[] heardLoss=new int[2];
        readonly ShiftRun.Ticket[] heardReturn=new ShiftRun.Ticket[2];
        public string ShiftPhase {get; private set;}="";
        public bool InShift => ShiftPhase.Length!=0;

        string JobName => product.id=="night"?"盘点单":product.id=="clear"?"换芯单":"报名单";
        string Parcel=>product.id=="night"?"面包筐":product.id=="clear"?"净水器":"报名簿";
        string Quick => product.id=="night"?"交单":product.id=="clear"?"试水":"报名";
        string Check => product.id=="night"?"复点":product.id=="clear"?"验接口":"对班次";
        string Doubt(int i) => product.id=="night"?(i==0?"架数待核":"冷柜待核"):
            product.id=="clear"?(i==0?"锁扣待核":"接口待核"):(i==0?"时段待核":"名额待核");
        string Good => product.id=="night"?"交清":product.id=="clear"?"交机":"排妥";
        string Desk(int i)=>ShiftPerson(i)+" · "+ShiftDesk(i);
        void ShiftEntrance()=>Physical.Button(tools,"shift","到现场跟一班",new Vector3(1.68f,.09f,.90f),
            new Vector3(1.02f,.12f,.28f),Blue,()=>StartShift());

        public void StartShift(Action<string> endVisit=null,bool leaveBench=false)
        {
            if(busy || signed || InShift)return;
            visitorLeaves=endVisit;returnToSite=leaveBench;previousShift=null;
            if(shiftSeed==0)shiftSeed=UnityEngine.Random.Range(1,int.MaxValue);
            shiftHost=UnityEngine.Object.FindAnyObjectByType<FloorGame>();
            NewTools();model.gameObject.SetActive(false);
            for(int i=0;i<2;i++)indicators[i].gameObject.SetActive(false);
            shiftSet=Group(tools,"跟班现场",Vector3.zero);
            for(int i=0;i<2;i++)MakeStation(i);
            if(OwnedShift)MakeMentor();
            apron=Group(shiftSet,"共用工具箱",new Vector3(0,.16f,.54f));
            Cube(apron,"木箱",0,0,0,.30f,.19f,.21f,Amber);
            Cube(apron,"工具搭扣",0,.03f,-.112f,.066f,.062f,.018f,Brass);
            Cube(apron,"提手",0,.13f,0,.17f,.035f,.043f,Walnut);
            var crewPlate=Group(shiftSet,"值班铭牌",new Vector3(0,.108f,-1.04f));
            Cube(crewPlate,"铭牌底",0,0,0,1.93f,.052f,.235f,Ink);
            crewSign=Physical.Label(crewPlate,"",new Vector3(0,.032f,0),.132f,Paper);
            ResetShift();
        }

        void ResetShift()
        {
            var tested=Test(product,draft).after;
            shift=new ShiftRun(new[]{tested[0].minutes,tested[1].minutes},
                new[]{product.people[0].deadline,product.people[1].deadline},
                new[]{tested[0].error,tested[1].error},product.id=="night"?0:product.id=="clear"?1:2,shiftSeed,OwnedShift);
            Array.Clear(heardResolved,0,2);Array.Clear(heardLoss,0,2);Array.Clear(heardReturn,0,2);
            tickRemainder=0;shiftNote="";noteUntil=0;ShiftPhase="ready";
            DrawShiftControls();PaintShift();
            Guide("先认认两边的人","shiftGo","盯住黑板：「加急」直接"+Quick+"，「待核」帮忙"+Check+"。"+Check+"会占住你4秒，那时另一边只能自己做。");
            Caption=Desk(0)+"和"+Desk(1)+"各有四张"+JobName+"。把"+Parcel+"拖到同侧手柄，也可以直接点手柄。";
            if(shift.trainingAvailable){
                int i=shift.learner;
                Guide("先读今天的班表",null,"想自己做，先开班再点「"+Check+"」，要4秒。想教"+ShiftPerson(i)+"，现在点人，陪着做7秒。");
                Caption=Roster();
            }
        }

        void MakeStation(int i)
        {
            var shade=i==0?Blue:Olive;
            var bay=Group(shiftSet,Desk(i),new Vector3(i==0?-1.06f:1.06f,.116f,.16f));stations[i]=bay;
            Cube(bay,"工作底板",0,0,0,1.96f,.10f,1.03f,Walnut);
            Cube(bay,"柜面",0,.061f,0,1.88f,.042f,1f,shade);
            Cube(bay,"铜轨",0,.105f,-.04f,1.62f,.035f,.056f,Brass);
            Cube(bay,"前沿姓名牌",0,.102f,-.348f,1.84f,.035f,.24f,Paper);
            Engrave(bay,Desk(i),new Vector3(0,.127f,-.346f),.158f,Ink);
            // The person tends the current item. Waiting items accumulate behind the track.
            var user=visitors[i];user.localScale=Vector3.one*1.16f;
            user.localPosition=bay.localPosition+new Vector3(-.86f,.09f,-.105f);
            for(int j=0;j<3;j++){
                var waiting=Group(bay,"待办"+JobName,new Vector3(-.26f+j*.19f,.108f,.29f));
                Cube(waiting,"候办单",0,.012f,0,.15f,.025f,.145f,Paper);
                Cube(waiting,"折角",.04f,.032f,0,.027f,.01f,.12f,shade);
                backlog[i,j]=waiting;
            }
            var item=Group(bay,JobName,Vector3.zero);packets[i]=item;
            if(product.id=="night"){
                Cube(item,"面包筐",0,.045f,0,.32f,.09f,.24f,Wood);
                for(int j=-1;j<=1;j++)Ball(item,"吐司",j*.085f,.115f,0,.096f,.14f,.165f,Amber);
            }else if(product.id=="clear"){
                Drum(item,"待验机身",0,.11f,0,.22f,.22f,.21f,Paper);
                Drum(item,"滤芯旋扣",0,.236f,0,.24f,.045f,.23f,Blue);
                Cube(item,"出水口",.13f,.18f,0,.12f,.038f,.05f,Steel);
            }else{
                Cube(item,"课程登记簿",0,.043f,0,.33f,.086f,.22f,Blue);
                Cube(item,"翻开的名册",0,.094f,0,.29f,.014f,.18f,Paper);
                Cube(item,"红铅笔",.05f,.112f,0,.02f,.021f,.19f,Rust);
            }
            signals[i]=Cube(bay,"退件旗",- .79f,.17f,-.06f,.075f,.27f,.075f,Amber);
            // Large fixed signs sit at the rear, clear of the moving object and handles.
            var board=Group(bay,"工位黑板",new Vector3(.22f,.27f,.39f));
            board.localRotation=Quaternion.Euler(-30,0,0);
            Cube(board,"状态牌",0,0,0,1.42f,.045f,.54f,Ink);
            laneText[i]=Physical.Label(board,"",new Vector3(0,.031f,.095f),.165f,Paper);
            laneCount[i]=Physical.Label(board,"",new Vector3(0,.031f,-.133f),.118f,Mint);
        }

        void ShiftButton(string key,string label,float x,float z,float w,Color color,Action press)
        {
            Physical.Button(shiftControls,key,label,new Vector3(x,.14f,z),new Vector3(w,.13f,.31f),color,press);
        }
        void DrawShiftControls()
        {
            Clear(shiftControls);shiftControls=Group(shiftSet,"现场手柄",Vector3.zero);
            if(ShiftPhase=="ready"){
                ShiftButton("shiftGo","开班",-.61f,-.73f,1.10f,Olive,()=>{
                    ShiftPhase="running";DrawShiftControls();RefreshGuide();PaintShift();
                });
                ShiftButton("shiftBack",BackLabel,.67f,-.73f,1.13f,Paper,LeaveShift);
            }else if(ShiftPhase=="result"){
                var shelf=Group(shiftControls,"交班架",new Vector3(.45f,.82f,.80f));
                for(int side=-1;side<=1;side+=2)
                    Cube(shelf,"木架脚",side*1.35f,-.39f,.06f,.07f,.78f,.08f,Walnut);
                Cube(shelf,"交班架横梁",0,-.055f,.055f,3.28f,.11f,.18f,Walnut);
                Physical.Button(shelf,"shiftAgain","重试这班",new Vector3(-1.12f,.025f,0),new Vector3(1.05f,.12f,.30f),Amber,()=>{
                    previousShift=new[]{shift.lines[0].good,shift.lines[1].good};ResetShift();
                });
                Physical.Button(shelf,"shiftBack",BackLabel,new Vector3(1.12f,.025f,0),new Vector3(1.05f,.12f,.30f),Paper,LeaveShift);
                if(CanBook)Physical.Button(shelf,"shiftBook",visitorLeaves!=null?"带记录回去谈":"记入本季账本",new Vector3(0,.025f,0),new Vector3(1.12f,.12f,.30f),Olive,BookShift);
            }else{
                for(int i=0;i<2;i++){
                    int index=i;float x=i==0?-1.11f:1.11f;
                    ShiftButton("rush"+i,"直接"+Quick,x-.44f,-.72f,.85f,Amber,()=>Intervene(index,false));
                    ShiftButton("check"+i,Check,x+.44f,-.72f,.80f,Olive,()=>Intervene(index,true));
                }
                var clockRail=Group(shiftControls,"挂钟旁的值班拉手",new Vector3(.71f,.94f,.94f));
                for(int p=-1;p<=1;p+=2)
                    Cube(clockRail,"后架立柱",p*.72f,-.41f,.10f,.055f,.86f,.055f,Walnut);
                Cube(clockRail,"时钟横架",0,-.044f,.08f,1.68f,.12f,.19f,Walnut);
                Physical.Button(clockRail,"shiftPause",ShiftPhase=="paused"?"继续":"暂停",
                    new Vector3(-.42f,.02f,-.018f),new Vector3(.78f,.12f,.28f),Paper,PauseShift);
                Physical.Button(clockRail,"shiftEnd","收班",new Vector3(.42f,.02f,-.018f),
                    new Vector3(.78f,.12f,.28f),Rust,EndShift);
            }
            MakeInvitation();
        }

        void RefreshGuide()
        {
            if(ShiftPhase=="paused"){
                Guide("已暂停，看看哪边着急","shiftPause","时钟已经停住。读完黑板再点「继续」，也可以现在收班。");return;
            }
            Guide("两边同时开工",null,"加急就直接"+Quick+"，待核就"+Check+"。看谁的倒数快到头，随时可暂停或收班。");
        }

        void PauseShift()
        {
            ShiftPhase=ShiftPhase=="running"?"paused":"running";DrawShiftControls();RefreshGuide();PaintShift();
        }
        void Intervene(int i,bool check)
        {
            if(ShiftPhase=="paused"){Caption="已暂停。点「继续」再动手。";return;}
            if(ShiftPhase!="running")return;
            string note;
            var line=shift.lines[i];
            if(shift.clock<shift.freeAt)note="手上还有活，先看看另一边的单。";
            else if(line.waiting.Count==0)note=ShiftPerson(i)+"这边暂时没有单。";
            else if(shift.Help(i,check))note=ShiftPerson(i)+"这张单你来"+(check?Check:Quick)+"。另一边先由本人照看。";
            else note=line.waiting.Peek().returned?"退回来的单要先"+Check+"。":"这张单已经核对过了。";
            shiftNote=note;noteUntil=shift.clock+25;PaintShift();
        }
        void Update()
        {
            if(ShiftPhase!="running" || (shiftHost && shiftHost.Paused))return;
            tickRemainder+=Time.unscaledDeltaTime;
            if(tickRemainder<.1f)return;
            while(tickRemainder>=.1f && !shift.finished){tickRemainder-=.1f;shift.Tick();}
            PaintShift();
            if(shift.finished)EndShift();
        }
        void PaintShift()
        {
            int t=shift.clock;
            for(int i=0;i<2;i++){
                var line=shift.lines[i];
                var job=line.waiting.Count==0?null:line.waiting.Peek();
                bool live=ShiftPhase!="result";
                packets[i].gameObject.SetActive(job!=null && live);
                bool urgent=job!=null && (job.returned || job.fault && !job.reviewed);
                signals[i].gameObject.SetActive(urgent && live);
                for(int j=0;j<3;j++)backlog[i,j].gameObject.SetActive(live && line.waiting.Count>j+1);
                if(job!=null && live){
                    float progress=1f-(float)job.work/job.total;
                    var pos=new Vector3(-.53f+1.22f*progress,.105f,-.055f);
                    packets[i].localPosition=pos;
                    var person=visitors[i];
                    person.localPosition=stations[i].localPosition+new Vector3(-.86f+.028f*Mathf.Sin(t*.17f),.09f+.015f*Mathf.Abs(Mathf.Sin(t*.25f)),-.105f);
                    person.localRotation=Quaternion.Euler(0,-20f-15f*progress,0);
                    if(urgent)signals[i].localScale=new Vector3(.075f,.22f+.06f*Mathf.Abs(Mathf.Sin(t*.35f)),.075f);
                }
                if(shiftHost && ShiftPhase=="running"){
                    if(line.Resolved>heardResolved[i]){
                        shiftHost.ShiftSound(i,line.wrong+line.late>heardLoss[i]);
                        if(line.outcome[line.Resolved-1]==2){
                            shiftNote=ShiftPerson(i)+"独立核完了第"+line.Resolved+"单。这一单没占你的时间。";
                            noteUntil=t+34;
                        }
                    }
                    else if(job!=null && job.returned && heardReturn[i]!=job){heardReturn[i]=job;shiftHost.ShiftSound(i,true);}
                    heardResolved[i]=line.Resolved;
                    heardLoss[i]=line.wrong+line.late;
                }
                string status=job==null?(line.issued==4?"已清台":"等下一单"):
                    job.taught?"一起核单":job.solo?"第"+(job.number+1)+"单自查":job.returned&&!job.reviewed?"退回！快补核":
                    job.reviewed?"已核对":urgent?Doubt(i):job.express?"加急！":"单据齐全";
                int seconds=job==null?0:(Math.Max(0,job.due-t)+9)/10;
                if(job!=null && job.taught)seconds=(Math.Max(0,shift.learnsAt-t)+9)/10;
                if(job!=null)status+="  "+seconds+"秒";
                laneText[i].text=live?status:Good+" "+line.good+" / 4";
                laneCount[i].text=live?"成 "+line.good+"　错 "+line.wrong+"　超时 "+line.late+"　等 "+Math.Max(0,line.waiting.Count-1):
                    previousShift!=null?"上回 "+previousShift[i]+" 单　这回 "+line.good+" 单":
                    "错 "+line.wrong+"　超时 "+line.late+"　未办 "+(4-line.Resolved);
            }
            bool occupied=t<shift.freeAt;
            float target=occupied?(shift.assisted==0?-1.0f:1.0f):0;
            apron.localPosition=new Vector3(target,.19f,.58f);
            crewSign.text=ShiftPhase=="ready"?"等你开班":ShiftPhase=="result"?"交班记录":ShiftPhase=="paused"?"已暂停":
                occupied?(shift.learnsAt>t?"正在教":"正在帮")+ShiftPerson(shift.assisted)+"　还要"+((shift.freeAt-t+9)/10)+"秒":"现在可以搭把手";
            ShowMentoring();
            if(ShiftPhase=="running" || ShiftPhase=="paused")
                Caption=shift.trainingAvailable && shift.CanTeach(shift.learner)?Roster():
                    ShiftPhase=="paused"?"两边都停住了。黑板上的秒数是这张单离截止还剩多久。":
                    t<noteUntil?shiftNote:"待核的单子直接交会被退回来。退件旗升起后，趁对方还在，补核可以追回这单。";
        }

        bool CanBook=>(visitorLeaves!=null || bookShift!=null) && (shift.lines[0].Resolved+shift.lines[1].Resolved)>0;
        string Summary()
        {
            string Row(int i){
                var line=shift.lines[i];
                return ShiftDesk(i)+"的"+ShiftPerson(i)+Good+line.good+"单，错"+line.wrong+"单，超时"+line.late+"单，未办"+(4-line.Resolved)+"单";
            }
            return Row(0)+"；"+Row(1)+"。"+(shift.trainingAvailable?CoachingRecord():"");
        }
        void EndShift()
        {
            if(ShiftPhase!="running" && ShiftPhase!="paused")return;
            lastWorkPointer=Input.mousePosition;
            clearWorkPointer=shiftHost && shiftHost.Pick(lastWorkPointer)!=null;
            resultOpened=Time.unscaledTime;
            ShiftPhase="result";DrawShiftControls();PaintShift();
            Caption=shift.trainingAvailable?CoachingRecord():Summary();
            string options="可以重试，也可以先离开。";
            if(CanBook){
                if(visitorLeaves!=null){
                    var visit=Array.Find(Fund.Company(product.id).investigations,e=>e.insight=="product");
                    options="可以重试。记下尽调占"+visit.cost+"天。";
                }else{
                    options="可以重试。记入本季账本占1天。";
                    Caption+=" "+Fund.ShiftOutcome(product.id,shift.Score)+"。";
                }
            }
            Guide("收班了",null,options);
        }
        internal bool CanPressResult(Vector2 pointer)
        {
            if(ShiftPhase!="result")return true;
            if((pointer-lastWorkPointer).sqrMagnitude>24f*24f)clearWorkPointer=false;
            return !clearWorkPointer && Time.unscaledTime-resultOpened>=.4f;
        }
        void BookShift()
        {
            if(ShiftPhase!="result" || !CanBook)return;
            if(visitorLeaves!=null)visitorLeaves(Summary());
            else bookShift?.Invoke(shift.Score,Summary());
        }
        void LeaveShift()
        {
            if(visitorLeaves!=null || returnToSite){onBack?.Invoke();return;}
            ShiftPhase="";shift=null;Clear(shiftSet);model.gameObject.SetActive(true);
            for(int i=0;i<2;i++){
                visitors[i].localScale=Vector3.one;visitors[i].localRotation=Quaternion.identity;
                indicators[i].gameObject.SetActive(true);
            }
            if(draft.tested)ShowResults();else ShowTools();
        }
        string BackLabel=>visitorLeaves!=null?"回去谈投资":returnToSite?"回经营现场":"回工作台";
        public static void CheckShiftRules()=>ShiftRun.SelfTest();
    }
}
