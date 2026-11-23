using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCheque
{
    public sealed partial class PlacementRun
    {
        public enum Job { Day, Evening }
        public enum Bay { Bench, Dispatch, Hold }
        public enum Outcome { Open, Declined, Rejected, Trial, Full }
        public const int Windows = 3;
        [Serializable] public struct Event { public int kind,a,b; }
        [Serializable] public sealed class Draft
        {
            public int version,season;
            public bool tang,startedWithCourse;
            public string courseStamp,reply;
            public Event[] events;
        }
        enum Input { Ask,Invite,Calibrate,Open,Bag,Tag,Put,Sign,Leave,Finish,Course,DeclineShift }
        public static string ShiftHours(Job job,bool nextWeek)
        {
            return (job==Job.Day?"日配库":"退货仓")+"　"+(nextWeek?"下周一":"周一")+
                (job==Job.Day?" 09:00—13:00":" 18:00—21:00");
        }
        public static readonly string[] Jobs = {ShiftHours(Job.Day,true),ShiftHours(Job.Evening,true)};
        public static readonly string[] Names = {"许宁","陆齐","宋敏"};
        public static readonly string[] Intent = {
            "许宁：“我这个月可以请半天假试岗。我想转去白天做收发，晚上还要回病房交班。”",
            "陆齐：“早晚都能试。白班四个小时我能来，晚班那天也能待到九点。”",
            "宋敏：“我现在白天还在库里上班，愿意下班后去退货仓跟一趟。白班先别替我答应。”"
        };
        public sealed class Receipt
        {
            public int person=-1, shipped, held, firstFee, nextFee;
            public Outcome outcome;
            public bool teacher, learnerSigned;
            public string note="";
        }
        public readonly int Season;
        public readonly bool Tang;
        public readonly Receipt[] Slips = {new Receipt(),new Receipt()};
        readonly bool[] asked = new bool[3], inducted = new bool[3], employed = new bool[3];
        readonly int[] seat = {-1,-1,-1};
        readonly SchoolRoster.Day[] day = new SchoolRoster.Day[3];
        sealed class Load
        {
            public readonly Bay[] bays=new Bay[2];
            public readonly bool[] opened=new bool[2];
            public readonly int[] examiners=new int[2];
            public readonly int[] contents=new int[2];
            public int spare=1;
        }
        readonly Load[] trucks=new Load[2];
        readonly int[] declinedBy=new int[2];
        Load Current=>trucks[(int)Station];
        Bay[] parcels=>Current.bays;
        bool[] observed=>Current.opened;
        int[] contents=>Current.contents;
        readonly List<Event> history=new List<Event>();
        readonly bool startedWithCourse;
        string courseStamp="";
        public int Left {get;private set;}=Windows;
        public int Person {get;private set;}=-1;
        public Job Station {get;private set;}
        public bool Finished {get;private set;}
        public string Reply {get;private set;}="";
        bool appealUsed,gateUsed;
        public bool GateAvailable=>!Tang && !gateUsed;

        public PlacementRun(int season,SchoolRoster signed,bool tang)
        {
            if(season==0 || signed!=null && signed.Season!=season)throw new ArgumentException("Wrong signed school cohort.");
            Season=season;Tang=tang;startedWithCourse=signed!=null;
            if(signed!=null)ReadCourse(signed);
        }
        static string Stamp(SchoolRoster signed)=>string.Join("|",signed.RollCall().Where(r=>!r.isCrew)
            .Select(r=>r.badge+","+((int)r.day)+","+r.desk));
        void ReadCourse(SchoolRoster signed)
        {
            courseStamp=Stamp(signed);
            foreach(var row in signed.RollCall().Where(x=>!x.isCrew&&x.Attends)){
                day[row.badge]=row.day;seat[row.badge]=row.desk;
                inducted[row.badge]=true;
            }
        }
        void Record(Input type,int a=0,int b=0)=>history.Add(new Event{kind=(int)type,a=a,b=b});
        public Draft Snapshot()=>new Draft{version=1,season=Season,tang=Tang,startedWithCourse=startedWithCourse,
            courseStamp=courseStamp,reply=Reply,events=history.ToArray()};
        public static PlacementRun Restore(int season,SchoolRoster signedClass,Draft saved)
        {
            if(saved==null || saved.version!=1 || saved.season!=season || season==0 || saved.events==null)return null;
            if(signedClass!=null && signedClass.Season!=season)return null;
            if(!string.IsNullOrEmpty(saved.courseStamp) && (signedClass==null || Stamp(signedClass)!=saved.courseStamp))return null;
            if(saved.startedWithCourse && string.IsNullOrEmpty(saved.courseStamp))return null;
            var run=new PlacementRun(season,saved.startedWithCourse?signedClass:null,saved.tang);
            foreach(var e in saved.events){
                bool valid;
                switch((Input)e.kind){
                    case Input.Ask: valid=run.Ask(e.a);break;
                    case Input.Invite: valid=run.Invite(e.a,(Job)e.b);break;
                    case Input.Calibrate: valid=run.Calibrate(true);break;
                    case Input.Open: valid=run.OpenParcel(e.a).Length>0;break;
                    case Input.Bag: valid=run.MoveBag(e.a,e.b);break;
                    case Input.Tag: valid=run.Relabel(e.a,e.b==1);break;
                    case Input.Put: valid=run.Put(e.a,(Bay)e.b);break;
                    case Input.Sign: valid=run.Sign(e.a==1);break;
                    case Input.Leave: valid=run.LeaveStation();break;
                    case Input.Finish: valid=!run.Finished;run.Finish();break;
                    case Input.Course: valid=run.AttachCourse(signedClass);break;
                    case Input.DeclineShift:
                        valid=e.a>=0 && e.a<Names.Length && e.b>=0 && e.b<2 &&
                            !run.Invite(e.a,(Job)e.b) && (run.declinedBy[e.b] & (1<<e.a))!=0;
                        break;
                    default:return null;
                }
                if(!valid)return null;
            }
            if(run.courseStamp!=(saved.courseStamp??"") || run.history.Count!=saved.events.Length)return null;
            if(saved.reply!=null && saved.reply.Length<=512)run.Reply=saved.reply;
            return run;
        }
        public bool AttachCourse(SchoolRoster signed)
        {
            if(Finished || courseStamp.Length!=0 || signed==null || signed.Season!=Season)return false;
            ReadCourse(signed);Record(Input.Course);return true;
        }
        public string CourseRecord(int i) => seat[i]<0?"前台没有这位学员已到课的点名记录。":
            SchoolRoster.Days[(int)day[i]]+"在"+(seat[i]+1)+"号实操台签到。师傅认可入门课，到岗后仍要本人交一张工单。";
        public bool CanWork(int i,Job job) => asked[i] && (i==1 || job==(i==0?Job.Day:Job.Evening));
        public bool Ask(int i)
        {
            if(Finished || i<0 || i>=3)return false;
            if(!asked[i]){asked[i]=true;Record(Input.Ask,i);}
            Reply=Intent[i];return true;
        }
        public bool Ready(int i) => inducted[i];
        public bool HighDemand(Job job) => ((Season&1)==1)==(job==Job.Day);
        public string Order(Job job)
        {
            string work=job==Job.Day?"每箱要十二副手套。散袋可以补进短装箱，缺数就先扣检。":
                "退货单只收本批。拆封核箱内原联，外签贴错要按原联重贴再入库。";
            return work+"师傅给一次带薪试岗。两箱都交齐，"+(HighDemand(job)?"下月再请见习社带六人，带教费3600元。":"下月只续一组练习，带教费900元。");
        }
        bool Fail(string why){Reply=why;return false;}
        public bool Invite(int i,Job job)
        {
            if(Finished || Person>=0 || Left==0 || i<0 || i>=3 || (int)job<0 || (int)job>=2)return false;
            if(!asked[i])return Fail("先问本人愿不愿意接这个班。");
            if(!CanWork(i,job)){
                if((declinedBy[(int)job] & (1<<i))==0){
                    declinedBy[(int)job]|=1<<i;Record(Input.DeclineShift,i,(int)job);
                }
                return Fail(i==0?"许宁：“这个晚班我得回病房。替我问问白班吧。”":"宋敏：“我白天还在库里上班。晚班可以问我。”");
            }
            if(employed[i])return Fail("园区给每名新人只发一张首日试岗证。这一席得留给另一位愿意来的学员。");
            if(Slips[(int)job].outcome!=Outcome.Open)return Fail("这位师傅这趟已经定了人或收了摊。");
            Station=job;Person=i;
            if(Current==null){
                trucks[(int)job]=new Load();
                contents[0]=contents[1]=job==Job.Day?12:17;
                contents[Disputed]=job==Job.Day?6:71;
            }
            Reply=inducted[i]?Order(job):GateAvailable?
                "唐蕙留校给门岗约了一次练习。把扫码枪递到测试箱，让学员扫一遍，这次不占师傅的考核台。":
                "师傅没见过这位学员的实操签到。在测试箱上带他走一遍扫码入库，要占一个过台时段。";
            Record(Input.Invite,i,(int)job);return true;
        }
        public bool Calibrate(bool scannerTouchedTestMark)
        {
            if(Person<0 || Finished || Left==0 || inducted[Person] || !scannerTouchedTestMark)return false;
            inducted[Person]=true;
            if(GateAvailable){
                gateUsed=true;Reply=Names[Person]+"在门岗扫过了测试箱。师傅的考核台还没用，门岗的练习位已经还了。";
            }else{
                Left--;Reply="测试箱入库，扫码枪亮绿灯。"+Names[Person]+"可以参加实操。";
            }
            Record(Input.Calibrate);CheckClock();return true;
        }
        int Disputed => ((Season ^ (int)Station)&1);
        bool CanHandle => Person>=0 && inducted[Person] && Left>0 && !Finished;
        public string Top(int box) => Station==Job.Day?"箱盖标称　12副":"箱外中转签　"+(contents[box]==17?"B17":"A71");
        public bool Examined(int box)=>observed[box];
        public bool CheckedByLearner(int box)=>Person>=0 && (Current.examiners[box] & (1<<Person))!=0;
        public int Pieces(int box)=>contents[box];
        public int SpareBags=>Current?.spare??0;
        public bool SpokeTo(int i)=>asked[i];
        public string OpenParcel(int box)
        {
            if(!CanHandle || box<0 || box>1)return "";
            if(!CheckedByLearner(box)){
                observed[box]=true;
                Current.examiners[box]|=1<<Person;
                Record(Input.Open,box);
            }
            if(Station==Job.Day)return Reply="箱内"+(contents[box]/6)+"袋，每袋六副，共"+contents[box]+"副。";
            return Reply="箱内原联B17；外面的中转码"+(contents[box]==17?"B17。":"A71。");
        }
        public bool MoveBag(int from,int to)
        {
            if(!CanHandle || Station!=Job.Day || from==to || from< -1 || from>1 || to<0 || to>1)return false;
            if(!observed[to] || from>=0 && !observed[from])return Fail("先掀开箱盖，散袋要从开着的箱口取放。");
            if(from<0 && Current.spare==0 || from>=0 && contents[from]<6)return false;
            if(from<0)Current.spare--;else {contents[from]-=6;parcels[from]=Bay.Bench;Current.examiners[from]&=1<<Person;}
            Current.examiners[to]&=1<<Person;
            contents[to]+=6;parcels[to]=Bay.Bench;Left--;
            Reply="学员扶住周转箱，你移了一袋六副。可以把盖子掀起来复点。";
            Record(Input.Bag,from,to);CheckClock();return true;
        }
        public bool Relabel(int box,bool scanOriginal)
        {
            if(!CanHandle || Station!=Job.Evening || box<0 || box>1)return false;
            if(scanOriginal && !observed[box])return Fail("箱内原联在盖子下面，先开箱再扫。");
            // The transfer label is A71. Copying that sticker replicates the routing error.
            contents[box]=scanOriginal?17:71;parcels[box]=Bay.Bench;Left--;
            Current.examiners[box]&=1<<Person;
            Reply=scanOriginal?"学员拿出箱内原联，你据此打印、贴上B17签。":"你照中转底纸重印了A71签。";
            Record(Input.Tag,box,scanOriginal?1:0);CheckClock();return true;
        }
        public bool Conforms(int box) => contents[box]==(Station==Job.Day?12:17);
        public bool Put(int box,Bay bay)
        {
            if(!CanHandle || box<0 || box>1 || bay<Bay.Bench || bay>Bay.Hold)return false;
            if(parcels[box]!=bay){parcels[box]=bay;Record(Input.Put,box,(int)bay);}
            Reply="箱子已放到"+(bay==Bay.Dispatch?"放行道":bay==Bay.Hold?"扣检位":"台面")+"。";return true;
        }
        public Bay At(int box)=>parcels[box];
        public bool Sign(bool studentScans)
        {
            if(!CanHandle || parcels.Any(b=>b==Bay.Bench))return false;
            int person=Person;var job=Station;var slip=Slips[(int)job];
            bool checkedBoth=CheckedByLearner(0) && CheckedByLearner(1);
            bool safe=checkedBoth && parcels.Contains(Bay.Dispatch) &&
                Enumerable.Range(0,2).All(i=>parcels[i]==(Conforms(i)?Bay.Dispatch:Bay.Hold));
            Left--;Record(Input.Sign,studentScans?1:0);
            if(!studentScans || !safe){
                Reply=!studentScans?"师傅把工单退回来：“这枪是你扫的。我还没看见学员会不会做。”":
                    !checkedBoth?"师傅退回工单：“接别人的货也行，但这两箱得让你自己过一遍，才能签你的名字。”":
                    "师傅拦下了这批货：“放行的箱子要对上原联和实数，异常箱应留在扣检位。”";
                if(Tang && !appealUsed && Left>0){
                    appealUsed=true;Reply+="唐蕙留住了这次货样，师傅同意让学员当面再交一次。";return true;
                }
                slip.person=person;slip.teacher=Tang;slip.note=Reply;slip.outcome=Outcome.Rejected;Person=-1;
                CheckClock();return true;
            }
            slip.person=person;slip.teacher=Tang;slip.learnerSigned=true;slip.shipped=parcels.Count(x=>x==Bay.Dispatch);slip.held=2-slip.shipped;
            bool full=slip.shipped==2;
            slip.outcome=full?Outcome.Full:Outcome.Trial;
            slip.firstFee=(job==Job.Day?1200:900)+(full?600:0);
            slip.nextFee=full?(HighDemand(job)?3600:900):0;
            employed[person]=true;
            slip.note=Names[person]+"自己交单，放行"+slip.shipped+"箱，扣检"+slip.held+"箱。师傅与本人定了带薪试岗。"+
                (seat[person]<0?"学员在现场补做了入门扫码。":"师傅收了原来"+SchoolRoster.Days[(int)day[person]]+(seat[person]+1)+"号台的签到联。");
            Reply=slip.note;Person=-1;CheckClock();return true;
        }
        public bool LeaveStation()
        {
            if(Finished || Person<0)return false;
            Person=-1;Reply="这趟先不签。已经用过的过台时段不再退回。";Record(Input.Leave);return true;
        }
        public void Finish()
        {
            if(Finished)return;
            Record(Input.Finish);CloseDock();
        }
        void CheckClock(){if(Left==0 || Person<0 && Slips.All(s=>s.outcome!=Outcome.Open))CloseDock();}
        void CloseDock()
        {
            if(Person>=0){
                var slip=Slips[(int)Station];slip.person=Person;slip.teacher=Tang;slip.outcome=Outcome.Declined;
                slip.note=Names[Person]+"到过工位，交班前没有通过本人签单。这个岗位没有落实。";
            }
            Person=-1;Finished=true;
            foreach(var slip in Slips)if(slip.outcome==Outcome.Open){slip.outcome=Outcome.Declined;slip.note="这趟没有落实人选，岗位退回园区。";}
        }
        public int Filled=>Slips.Count(r=>r.learnerSigned);
        public int CompanyFee=>Slips.Sum(r=>r.firstFee);
        public int RepeatFee=>Slips.Sum(r=>r.nextFee);
        public bool ChannelKept=>Filled==2;
        string DeclineRecord(int job)
        {
            var names=Enumerable.Range(0,Names.Length).Where(i=>(declinedBy[job] & (1<<i))!=0).Select(i=>Names[i]);
            return declinedBy[job]==0?"":" "+string.Join("、",names)+"因工时冲突婉拒了这一班。";
        }
        public FundAction Result()
        {
            if(!Finished)return null;
            return new FundAction{id="employers",release="placement",label="物流园带薪试岗",time=2,cost=0,
                summary=(Tang?"唐蕙一起到园区看了实操。":"这趟由投资人带队。")+"园区两位师傅落实"+Filled+"/2个带薪试岗，"+
                (ChannelKept?"两名学员都答应按约来试岗。":Filled==1?"还差一个名额。":"这趟未能确认名额。")+"本期给学校带教费"+CompanyFee+"元，下期订单"+RepeatFee+"元。",
                changes=Slips.Select((r,i)=>Jobs[i]+"　"+r.note+DeclineRecord(i)+" 本期带教费"+r.firstFee+"元，下期"+r.nextFee+"元。").ToArray(),
                saleAdjustment=CompanyFee/300,holdingAdjustment=(RepeatFee+Filled*600)/300};
        }
    }
}
