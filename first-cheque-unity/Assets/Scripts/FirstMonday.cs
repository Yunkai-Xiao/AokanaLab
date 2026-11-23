using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Job=FirstCheque.PlacementRun.Job;

namespace FirstCheque
{
    public sealed class FirstMonday
    {
        public enum Gate { NoBooking, OnTime, OtherGate, CalledOff }
        public enum Presence { NoBooking, Expected, Arrived, MissedBriefing, Absent, Rebooked, Unverified }
        enum Input { Enter, Meet, Rebook, Inspect, AddBag, RemoveBag, Label, Load, CloseShift, Finish }
        [Serializable] public struct Event { public int kind,site,value; }
        [Serializable] public sealed class Draft
        {
            public int version,season;
            public string source,reply;
            public Event[] events;
        }
        public sealed class Shift
        {
            public readonly int Person, PriorFee, PriorOrder, OldBox, OldContent, PriorCheckers, InitialSpare;
            public readonly Job Job;
            public readonly Gate Arrival;
            public readonly bool Booked;
            public Presence Status {get;internal set;}
            public int Content {get;internal set;}
            public int ShelfBags {get;internal set;}
            public int Time {get;internal set;}
            public bool Started {get;internal set;}
            public bool Opened {get;internal set;}
            public bool StudentChecked {get;internal set;}
            public bool Loaded {get;internal set;}
            public bool RanFirstTruck {get;internal set;}
            public bool Independent {get;internal set;}
            public bool Closed {get;internal set;}
            internal Shift(PlacementRun run,Job job)
            {
                Job=job;
                var slip=run.Slips[(int)job];
                Booked=slip.learnerSigned;Person=slip.person;
                PriorFee=slip.firstFee;PriorOrder=slip.nextFee;
                OldBox=-1;
                if(!Booked){Status=Presence.NoBooking;Arrival=Gate.NoBooking;Closed=true;return;}
                for(int b=0;b<2;b++){
                    var lot=run.BoxAtClose(job,b);
                    if(lot.exists && lot.lastBay==PlacementRun.Bay.Hold){
                        OldBox=b;OldContent=lot.content;PriorCheckers=lot.examiners;
                        Content=lot.content;ShelfBags=InitialSpare=lot.spare;break;
                    }
                }
                if(OldBox<0)Content=job==Job.Day?12:17;
                int traffic=(int)(((uint)run.Season/2u+(uint)Person+(uint)job)%4u);
                Arrival=traffic<2?Gate.OnTime:traffic==2?Gate.OtherGate:Gate.CalledOff;
                Status=Presence.Unverified;
            }
            public int DispatchBonus => RanFirstTruck?900:0;
            public int NextCoachingFees => Independent?1500:0;
            public bool Correct => Content==(Job==Job.Day?12:17);
            public string Student=>Booked?PlacementRun.Names[Person]:"";
            public string Notice {
                get {
                    if(!Booked)return "上周没有学员和这位师傅签试岗，本班不开跟岗单。";
                    if(!Started)return Closed?"这班没有跟进，门岗签到待核实。":"本班还没去门岗核对，本人是否进场待查。";
                    if(Status==Presence.Arrived)return Arrival==Gate.OtherGate?Student+"已经从侧门跟你进场，本人工牌已刷，师傅点过名了。":
                        Student+"已经在门岗刷了本人的证，师傅见到人了。";
                    if(Status==Presence.Rebooked)return Student+"今天没赶上试岗，已经和师傅约好下周再来。";
                    if(Status==Presence.MissedBriefing)return "师傅已经点完名。"+Student+"没能从旧门赶到，可以另约下次试岗。";
                    if(Status==Presence.Unverified)return Student+"此前发来过旧门定位。离开时还没核实本人进场。";
                    if(Arrival==Gate.OtherGate)return Student+"发来定位：“我在旧门口。咱们约的这栋楼从哪边进？”开班前可以去侧门接。";
                    return Student+(Person==0?"来电：“病房临时把我叫回去了，今天请不出假。这回能改约吗？”":
                        Person==2?"来电：“我换班的同事今天没来。赶不上了，能不能改约？”":"来电：“车坏在半路，今天这班赶不上。能不能另约一天？”");
                }
            }
            public string Manifest {
                get{
                    if(!Booked)return Notice;
                    string prior=OldBox<0?"上周两箱已放行。台上是今天新到的一箱。":
                        "上周"+(OldBox==0?"甲箱":"乙箱")+"留在扣检位。实物照旧，亲自核过的人有"+
                        string.Join("、",PlacementRun.Names.Where((_,i)=>(PriorCheckers&(1<<i))!=0))+"。";
                    return prior+"师傅要在第二遍铃前把货送上头车。按时交接另给本班服务费900元；学员亲自交清，园区另订下周带教1500元。";
                }
            }
        }
        public readonly Shift[] Shifts;
        readonly List<Event> history=new List<Event>();
        readonly string source;
        public readonly int Season;
        public int Stage {get;private set;}
        public bool Finished=>Stage>=Shifts.Length;
        public Shift Current=>Finished?null:Shifts[Stage];
        public string Reply{get;private set;}="";
        FirstMonday(PlacementRun signed,string signature)
        {
            Season=signed.Season;source=signature;
            Shifts=new[]{new Shift(signed,Job.Day),new Shift(signed,Job.Evening)};
            SkipClosed();
        }
        public static FirstMonday FromReceipt(FundState s)
        {
            if(s==null || s.version<7 || s.batchSeed==0)return null;
            var action=Fund.Deal(s,"class")?.actions.Find(a=>a.id=="employers"&&a.release=="placement");
            var run=PlacementRun.Restore(s.batchSeed,Fund.SignedSchoolRoster(s),action?.yardReceipt);
            return run==null || !run.Finished || run.Filled==0?null:new FirstMonday(run,Signature(run,action.yardReceipt));
        }
        static string Signature(PlacementRun run,PlacementRun.Draft input)
        {
            var line=new StringBuilder();var culture=CultureInfo.InvariantCulture;
            line.AppendFormat(culture,"{0}/{1}/{2}/{3}/{4}|",input.version,run.Season,input.tang,input.startedWithCourse,input.courseStamp);
            foreach(var e in input.events)line.AppendFormat(culture,"{0},{1},{2};",e.kind,e.a,e.b);
            for(int j=0;j<run.Slips.Length;j++){
                var r=run.Slips[j];line.AppendFormat(culture,"|{0},{1},{2},{3},{4}",r.person,(int)r.outcome,r.learnerSigned,r.firstFee,r.nextFee);
                for(int b=0;b<2;b++){
                    var box=run.BoxAtClose((Job)j,b);
                    line.AppendFormat(culture,"/{0},{1},{2},{3},{4}",box.exists,box.content,(int)box.lastBay,box.examiners,box.spare);
                }
            }
            using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(line.ToString())));
        }
        void Record(Input command,int value=0)=>history.Add(new Event{kind=(int)command,site=Stage,value=value});
        public Draft Snapshot()=>new Draft{version=1,season=Season,source=source,reply=Reply,events=history.ToArray()};
        public static FirstMonday Restore(FundState s,Draft draft)
        {
            if(s==null || draft==null || draft.version!=1 || s.batchSeed!=draft.season || draft.events==null)return null;
            var r=FromReceipt(s);
            if(r==null || r.source!=draft.source)return null;
            foreach(var e in draft.events){
                if(e.site!=r.Stage)return null;
                bool ok;
                switch((Input)e.kind){
                    case Input.Enter:ok=r.EnterShift();break;
                    case Input.Meet:ok=r.MeetAtGate(e.value);break;
                    case Input.Rebook:ok=r.Rebook();break;
                    case Input.Inspect:ok=r.Open(e.value==1);break;
                    case Input.AddBag:ok=r.BagFromShelf(e.value==1);break;
                    case Input.RemoveBag:ok=r.BagToShelf(e.value==1);break;
                    case Input.Label:ok=r.PrintLabel((e.value&1)!=0,(e.value&2)!=0);break;
                    case Input.Load:ok=r.LoadTruck(e.value==1);break;
                    case Input.CloseShift:ok=r.CloseShift();break;
                    case Input.Finish:ok=r.FinishDay();break;
                    default:return null;
                }
                if(!ok || r.history.Count==0 || !r.history[r.history.Count-1].Equals(e))return null;
            }
            if(r.history.Count!=draft.events.Length)return null;
            if(draft.reply!=null && draft.reply.Length<=512)r.Reply=draft.reply;
            return r;
        }
        void SkipClosed(){
            while(Stage<Shifts.Length && Shifts[Stage].Closed)Stage++;
        }
        public bool EnterShift(){
            var shift=Current;if(shift==null || shift.Started)return false;
            Record(Input.Enter);shift.Started=true;
            shift.Status=shift.Arrival==Gate.OnTime?Presence.Arrived:shift.Arrival==Gate.CalledOff?Presence.Absent:Presence.Expected;
            Reply=shift.Notice;return true;
        }
        bool Fail(string line){Reply=line;return false;}
        void Tick()
        {
            var shift=Current;shift.Time++;
            if(shift.Status==Presence.Expected)shift.Status=Presence.MissedBriefing;
            if(shift.Time>=3)EndCurrent();
        }
        public bool MeetAtGate(int badge)
        {
            var shift=Current;
            if(shift==null || badge!=shift.Person || shift.Status!=Presence.Expected || shift.Time!=0)
                return Fail("要本人在门岗、工牌也对得上才能接人。");
            Record(Input.Meet,badge);shift.Status=Presence.Arrived;
            Reply=shift.Student+"本人刷证，跟你从侧门进了点名队。";Tick();return true;
        }
        public bool Rebook()
        {
            var shift=Current;
            if(shift==null || (shift.Status!=Presence.Absent && shift.Status!=Presence.MissedBriefing))return false;
            Record(Input.Rebook);shift.Status=Presence.Rebooked;
            Reply=shift.Student+"和师傅把下次试岗约在下周。今天的点名仍记缺席。";Tick();return true;
        }
        public bool Open(bool withStudent)
        {
            var shift=Current;if(shift==null || !shift.Started || shift.Loaded)return false;
            if(withStudent && shift.Status!=Presence.Arrived)return Fail("学员还没到工位，不能用他的名字核货。");
            Record(Input.Inspect,withStudent?1:0);shift.Opened=true;if(withStudent)shift.StudentChecked=true;
            Reply=shift.Job==Job.Day?"实点"+(shift.Content/6)+"袋，每袋六副，共"+shift.Content+"副。":"原联B17，外签"+(shift.Content==17?"B17":"A71")+"。";
            return true;
        }
        public bool BagFromShelf(bool withStudent)
        {
            var shift=Current;
            if(shift==null || shift.Job!=Job.Day || !shift.Opened || shift.Loaded || shift.ShelfBags==0)return false;
            if(withStudent && shift.Status!=Presence.Arrived)return false;
            Record(Input.AddBag,withStudent?1:0);shift.Content+=6;shift.ShelfBags--;shift.StudentChecked&=withStudent;
            Reply="六副备料已放进箱子。";Tick();return true;
        }
        public bool BagToShelf(bool withStudent)
        {
            var shift=Current;
            if(shift==null || shift.Job!=Job.Day || !shift.Opened || shift.Loaded || shift.Content<6)return false;
            if(withStudent && shift.Status!=Presence.Arrived)return false;
            Record(Input.RemoveBag,withStudent?1:0);shift.Content-=6;shift.ShelfBags++;shift.StudentChecked&=withStudent;
            Reply="六副手套从箱里移到了备料位。";Tick();return true;
        }
        public bool PrintLabel(bool fromOriginal,bool withStudent)
        {
            var shift=Current;if(shift==null || shift.Job!=Job.Evening || !shift.Opened || shift.Loaded)return false;
            if(withStudent && shift.Status!=Presence.Arrived)return false;
            Record(Input.Label,(fromOriginal?1:0)+(withStudent?2:0));shift.Content=fromOriginal?17:71;shift.StudentChecked&=withStudent;
            Reply=fromOriginal?"按箱内原联贴回了B17签。":"照中转底纸贴了A71签。";Tick();return true;
        }
        public bool LoadTruck(bool studentScans)
        {
            var shift=Current;if(shift==null || shift.Loaded || !shift.Opened)return false;
            if(studentScans && (shift.Status!=Presence.Arrived || !shift.StudentChecked))
                return Fail("师傅把枪留在台上：“得本人到场、本人看过，才算独立交班。”");
            Record(Input.Load,studentScans?1:0);
            if(!shift.Correct){Reply="师傅核了工单，箱子仍有差异，退回扣检位。";Tick();return true;}
            shift.Loaded=true;shift.RanFirstTruck=shift.Time+1<=2;shift.Independent=studentScans;
            Reply=(studentScans?shift.Student:"投资人")+"签了交接联，"+(shift.RanFirstTruck?"赶上头车。":"货随第二趟车走。");
            Tick();return true;
        }
        void EndCurrent()
        {
            var shift=Current;
            if(shift.Status==Presence.Expected)shift.Status=Presence.Unverified;
            shift.Closed=true;SkipClosed();
        }
        public bool CloseShift()
        {
            if(Finished)return false;
            Record(Input.CloseShift);EndCurrent();return true;
        }
        public bool FinishDay()
        {
            if(Finished)return false;
            Record(Input.Finish);while(!Finished)EndCurrent();
            Reply="今天跟到这里，已核实的情况都留在交接联上。";return true;
        }
        public FundAction Result()
        {
            if(!Finished)return null;
            var lines=new List<string>();
            foreach(var shift in Shifts){
                if(!shift.Booked){lines.Add(shift.Notice);continue;}
                if(!shift.Started){
                    lines.Add(PlacementRun.ShiftHours(shift.Job,false)+"　"+shift.Student+"上周已约，本班未跟进。出勤和货物去向均未核实。");
                    continue;
                }
                string attendance=shift.Status==Presence.Arrived?"本人到岗":shift.Status==Presence.Rebooked?"今天没到，下周已重新约好":
                    shift.Status==Presence.MissedBriefing?"到了旧门口，没赶上点名":shift.Status==Presence.Unverified?"已发来旧门定位，离场前还没核实入场":"本人请假，今天没到";
                lines.Add(PlacementRun.ShiftHours(shift.Job,false)+"　"+shift.Student+"，"+attendance+"。"+
                    (shift.OldBox<0?"今天的新货":"上周的扣检箱")+(shift.Loaded?(shift.RanFirstTruck?"赶上头车":"第二趟放行"):"离场交接时仍在工位")+"。"+
                    (shift.Independent?"学员亲自签收，下周带教1500元。":"师傅还没看到本人独立交班。")+
                    "周一服务费"+shift.DispatchBonus+"元。");
            }
            int fees=Shifts.Sum(s=>s.DispatchBonus), next=Shifts.Sum(s=>s.NextCoachingFees);
            return new FundAction{id="firstMonday",release="firstShift",label="物流园首日跟岗",time=1,cost=0,
                summary="周一核实到岗"+Shifts.Count(s=>s.Status==Presence.Arrived)+"人，"+(Shifts.Any(s=>s.Status==Presence.Unverified)?"仍有出勤未核实。":"")+"头车交接"+Shifts.Count(s=>s.RanFirstTruck)+
                    "箱。新增现场服务费"+fees+"元，下周带教"+next+"元。",changes=lines.ToArray(),
                saleAdjustment=fees/300,holdingAdjustment=next/300};
        }
    }
}
