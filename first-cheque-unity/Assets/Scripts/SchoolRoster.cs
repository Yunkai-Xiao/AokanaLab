using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCheque
{
    public sealed class SchoolRoster
    {
        public enum Day { Off, Tuesday, Wednesday, Saturday }
        public enum XuForm { NoRecord, Waitlisted, Refunded, WrongDay }
        public enum LuForm { NoRecord, WednesdayBooked, MissedReply }
        public const int TuesdayPlaces = 3, Calls = 2, CompanySeatYuan = 900, TuitionYuan = 1500, ExtraClassYuan = 300;
        public static readonly string[] Names = { "许宁", "陆齐", "宋敏" };
        public static readonly string[] Days = { "未留座", "周二晚", "周三白天", "周六上午" };
        static readonly string[] CrewNames = { "陈师傅", "姚师傅", "马师傅" };

        [Serializable] public struct Registration
        {
            public XuForm xu;
            public LuForm lu;
            public bool textWaitlist;
            public int appliedMask;
            public XuForm xuTrial;
            public LuForm luTrial;
        }
        [Serializable] public struct Entry
        {
            public int kind, person, value, desk;
        }
        [Serializable] public sealed class Draft
        {
            public int season;
            public Registration signup;
            public Entry[] entries;
        }

        public readonly int Season;
        public Registration Signup { get; private set; }
        readonly List<Entry> entries = new List<Entry>();
        readonly Day[] seats = new Day[Names.Length];
        readonly int[] desks = { -1, -1, 0 }, crewDesks = { -1, -1, -1 };
        readonly int[] asked = new int[Names.Length], agreed = new int[Names.Length];
        public int WarehouseSeats => crewDesks.Count(desk=>desk>=0);
        public int CallsLeft { get; private set; } = Calls;
        public string Reply { get; private set; } = "";
        public bool ReturningCrew => (Season & 1) != 0;
        public bool CanMoveSong => (Season & 2) == 0;
        public string CompanyNote => ReturningCrew
            ? "仓库先付每席900元。三名领班同班练完，仓库再订下期三席，共2700元。只凑出一两席，这期照付，下期另找。"
            : "仓库只派这一批人来。周二能留几席就买几席，每席900元，这季没有下一批。";

        public SchoolRoster(int season, Registration signup)
        {
            if (season == 0) throw new ArgumentOutOfRangeException(nameof(season));
            Season = season;
            Signup = signup;
            seats[2] = Day.Tuesday;
            agreed[2] = Bit(Day.Tuesday);
            if (signup.lu == LuForm.WednesdayBooked)
            {
                seats[1] = Day.Wednesday;
                desks[1] = 0;
                agreed[1] = Bit(Day.Wednesday);
            }
        }
        static int Bit(Day day) => 1 << (int)day;
        static bool Person(int person) => person >= 0 && person < Names.Length;
        static bool IsClass(Day day) => day >= Day.Tuesday && day <= Day.Saturday;
        public Day SeatOf(int person) => seats[person];
        public int DeskOf(int person) => desks[person];
        public int CrewDesk(int employee) => crewDesks[employee];
        public static string CrewName(int employee) => CrewNames[employee];
        public int EmptyTuesdayDesk => FirstDesk(Day.Tuesday);
        public string LastCall(int person)
        {
            int i=entries.FindLastIndex(e=>e.kind==1 && e.person==person);
            if(i<0)return "";
            var day=(Day)entries[i].value;
            return "本人回话　"+Days[(int)day]+(Confirmed(person,day)?"能来":"来不了");
        }
        public bool Confirmed(int person, Day day) => Person(person) && IsClass(day) && (agreed[person] & Bit(day)) != 0;
        public int PlacesLeft(Day day)
        {
            if (!IsClass(day)) return 0;
            return (day == Day.Tuesday ? TuesdayPlaces - WarehouseSeats : 1) - seats.Count(s => s == day);
        }
        public string Paper(int person)
        {
            if (person == 0)
            {
                if (Signup.xu == XuForm.Waitlisted) return "报名底单：周二候补，尚未交钱。"+(Signup.textWaitlist?"可发空位短信等她回信。":"有空位要先打电话。");
                if (Signup.xu == XuForm.Refunded) return "报名底单：周二满班，许宁已经退费。先腾出一席，再请她回来。";
                if (Signup.xu == XuForm.WrongDay) return "报名底单：排进了她上不了的日班。她只在周二晚下夜班。";
                if(Signup.appliedMask==2)
                {
                    string observed=Signup.xuTrial==XuForm.Waitlisted?"排到了周二候补":Signup.xuTrial==XuForm.Refunded?"因周二满班申请退费":"被排进了她去不了的日班";
                    return "许宁试报名时"+observed+"。新办法只在陆齐这组用了，前台没有她的正式缴费或留座单。";
                }
                return "许宁是轮班护士。初次登记时，只写了周二晚能来。";
            }
            if (person == 1)
            {
                if (Signup.lu == LuForm.WednesdayBooked) return "报名底单：陆齐已报周三。换到别的日子，需要他本人答应。";
                if (Signup.lu == LuForm.MissedReply) return "报名底单：陆齐没赶上候补回信，座位已给下一位。他想尽快再报一班。";
                if(Signup.appliedMask==1)return "陆齐试报名时"+(Signup.luTrial==LuForm.MissedReply?"漏回了候补通知":"选到了周三的班")+"。新办法只在许宁这组用了，前台还没给他正式留座。";
                return "陆齐这周时间灵活，想报最早还有空位的一班。";
            }
            return CanMoveSong ? "宋敏上期已留周二席。这周能和人换班，先问她周三或周六哪天能来。"
                : "宋敏上期已留周二席。这周连上五个晚班，除了周二晚没有别的空档。";
        }
        bool Available(int person, Day day)
        {
            if (person == 0) return day == Day.Tuesday;
            if (person == 1) return true;
            return day == Day.Tuesday || CanMoveSong;
        }
        bool Refuse(string reason) { Reply = reason; return false; }
        public bool Ask(int person, Day day)
        {
            if (!Person(person) || !IsClass(day)) return false;
            if (Confirmed(person, day)) return Refuse(Names[person]+"已经答应这个时段，可以把名牌放过去。");
            if ((asked[person] & Bit(day)) != 0) return Refuse(Names[person]+"说过这个时段来不了。");
            bool byText = person == 0 && day == Day.Tuesday && Signup.xu == XuForm.Waitlisted && Signup.textWaitlist;
            if(person==0 && day==Day.Tuesday && PlacesLeft(day)==0)
                return Refuse(byText?"周二已经坐满了。先腾出一席，前台才能发空位短信。":"先空出一个周二实操位，再请许宁来。");
            if (!byText && CallsLeft == 0) return Refuse("前台要交班了，今天能打的两通电话都用完了。");
            if (!byText) CallsLeft--;
            asked[person] |= Bit(day);
            bool yes = Available(person, day);
            if (yes) agreed[person] |= Bit(day);
            Reply = yes ? Names[person]+(byText?"回了空位短信：“":"接起电话：“")+Days[(int)day]+
                (person == 0 && Signup.xu == XuForm.Refunded ? "这回有位置了？好，我重新报名。上完这节我接着报下期。”" : "能到，替我留个位。上完这节我接着报下期。”")
                : Names[person]+"：“那天我值班。只有周二晚我能到。”";
            entries.Add(new Entry { kind = 1, person = person, value = (int)day });
            return true;
        }
        bool DeskFree(Day day,int desk,int except = -1)
        {
            if (!IsClass(day) || desk<0 || desk>=(day==Day.Tuesday?TuesdayPlaces:1))return false;
            if(day==Day.Tuesday && Array.IndexOf(crewDesks,desk)>=0)return false;
            for(int i=0;i<seats.Length;i++)if(i!=except && seats[i]==day && desks[i]==desk)return false;
            return true;
        }
        int FirstDesk(Day day)
        {
            for(int i=0;i<(day==Day.Tuesday?TuesdayPlaces:1);i++)if(DeskFree(day,i))return i;
            return -1;
        }
        public bool Seat(int person, Day day) => Seat(person,day,day==Day.Off?-1:
            Person(person) && day==seats[person]?desks[person]:FirstDesk(day));
        public bool Seat(int person, Day day,int desk)
        {
            if (!Person(person) || day < Day.Off || day > Day.Saturday || day==Day.Off && desk!=-1) return false;
            if (seats[person] == day && desks[person]==desk) return Refuse("名牌已经在这里。");
            if (day != Day.Off && !Confirmed(person, day)) return Refuse("先问"+Names[person]+"能不能来"+Days[(int)day]+"。");
            if (day != Day.Off && !DeskFree(day,desk,person)) return Refuse("这张实操台已经有人了。先给原来坐这儿的人另留一席。");
            seats[person] = day;desks[person]=desk;
            Reply = day == Day.Off ? Names[person]+"的名牌放回待排栏。" : Names[person]+"的名牌已放进"+Days[(int)day]+"。";
            entries.Add(new Entry { kind = 2, person = person, value = (int)day, desk = desk });
            return true;
        }
        public bool BookCrew(int count)
        {
            int free = TuesdayPlaces - seats.Count(s => s == Day.Tuesday);
            if (count < 0 || count > TuesdayPlaces) return false;
            if (count > free) return Refuse("周二只剩"+free+"席。挪开学员名牌前，先给人留好其他上课时间。");
            if (count == WarehouseSeats) return false;
            for(int i=TuesdayPlaces-1;i>=0 && WarehouseSeats>count;i--)crewDesks[i]=-1;
            for(int i=0;i<TuesdayPlaces && WarehouseSeats<count;i++)
                if(crewDesks[i]<0)crewDesks[i]=FirstDesk(Day.Tuesday);
            Reply = "仓库周二留了"+count+"席。";
            entries.Add(new Entry { kind = 3, value = count });
            return true;
        }
        public bool PlaceCrew(int employee,int desk)
        {
            if(employee<0 || employee>=TuesdayPlaces || desk< -1 || desk>=TuesdayPlaces)return false;
            if(crewDesks[employee]==desk)return Refuse(CrewNames[employee]+(desk<0?"还没占位。":"的帽子已经在这个工位了。"));
            if(desk>=0 && !DeskFree(Day.Tuesday,desk))return Refuse("这张桌子已经有人，帽子要放在空桌上。");
            crewDesks[employee]=desk;
            Reply=desk<0?CrewNames[employee]+"的帽子放回架上，这次不占周二的位子。":
                CrewNames[employee]+"坐周二"+(desk+1)+"号桌。";
            entries.Add(new Entry{kind=5,person=employee,desk=desk});
            return true;
        }
        public Draft Snapshot() => new Draft { season = Season, signup = Signup, entries = entries.ToArray() };
        public static SchoolRoster Restore(int season, Registration signup, Draft saved)
        {
            if (saved == null || saved.season != season || !saved.signup.Equals(signup) || saved.entries == null) return null;
            bool startedBeforePilot=saved.entries.Any(e=>e.kind==4);
            var run = new SchoolRoster(season, startedBeforePilot?default(Registration):signup);
            foreach (var step in saved.entries)
            {
                bool valid;
                switch (step.kind)
                {
                    case 1: valid = run.Ask(step.person, (Day)step.value); break;
                    case 2: valid = run.Seat(step.person, (Day)step.value,step.desk); break;
                    case 3: valid = run.BookCrew(step.value); break;
                    case 4: valid = run.IncludeSignedForm(signup); break;
                    case 5: valid = run.PlaceCrew(step.person,step.desk); break;
                    default: return null;
                }
                if (!valid) return null;
            }
            return run;
        }
        // An investor may work on admissions while a timetable is still in pencil.
        // Replay old actions first: a later automatic notice cannot refund a call already made.
        public static SchoolRoster Resume(int season,Registration signup,Draft saved)
        {
            if(saved==null)return new SchoolRoster(season,signup);
            if(saved.signup.Equals(signup))return Restore(season,signup,saved);
            var previous=Restore(season,saved.signup,saved);
            return previous!=null && previous.IncludeSignedForm(signup) ? previous : null;
        }
        bool IncludeSignedForm(Registration incoming)
        {
            if(!Signup.Equals(default(Registration)) || incoming.appliedMask<1 || incoming.appliedMask>3)return false;
            Signup=incoming;
            if(incoming.lu==LuForm.WednesdayBooked){
                agreed[1]|=Bit(Day.Wednesday);
                if(seats[1]==Day.Off && DeskFree(Day.Wednesday,0)){
                    seats[1]=Day.Wednesday;desks[1]=0;
                }
            }
            Reply=incoming.lu==LuForm.WednesdayBooked && seats[1]==Day.Off?
                "陆齐带来了周三的报名单。周三席位已有安排，请先和学员核对，不要重排旧名单。":
                "前台送来了正式报名底单。你先前打过的电话和定好的席位仍然有效。";
            entries.Add(new Entry{kind=4});
            return true;
        }
        public int Attending => seats.Count(s => s != Day.Off);
        public int CompanyYuan => WarehouseSeats * CompanySeatYuan;
        public int RepeatOrderYuan => ReturningCrew && WarehouseSeats == TuesdayPlaces ? TuesdayPlaces * CompanySeatYuan : 0;
        public int ExtraCost => seats.Contains(Day.Saturday) ? ExtraClassYuan : 0;
        public int CurrentTuitionYuan => Attending * TuitionYuan;
        public int RenewalYuan => Attending * TuitionYuan;
        int UnseatedPromise()
        {
            for(int i=0;i<agreed.Length;i++)if(agreed[i]!=0 && seats[i]==Day.Off)return i;
            return -1;
        }
        public bool TeacherAgrees => UnseatedPromise()<0;
        public string TeacherNote
        {
            get
            {
                int displaced=UnseatedPromise();
                if(displaced>=0)return "唐蕙：“原来给"+Names[displaced]+"答应过一个位子。人还没换好班，这张我不能签。”";
                if(seats[2]!=Day.Tuesday)return "唐蕙：“宋敏本人答应了"+Days[(int)seats[2]]+"，名牌也放好了。这份我签。”";
                return "唐蕙：“宋敏的周二席还在，答应别人的位子也留了。这份我签。”";
            }
        }
        public int SaleAdjustment => (int)Math.Round((CompanyYuan + CurrentTuitionYuan - ExtraCost) / 420.0, MidpointRounding.AwayFromZero);
        public int HoldAdjustment => (int)Math.Round((RepeatOrderYuan + RenewalYuan - ExtraCost) / 420.0, MidpointRounding.AwayFromZero);
        public string Forecast => "仓库本期"+WarehouseSeats+"席，培训费"+CompanyYuan+"元。散报约好"+Attending+"人，本期学费"+CurrentTuitionYuan+"元，预计续报"+RenewalYuan+"元。"+
            (ExtraCost > 0 ? "周六加开一节花"+ExtraCost+"元。" : "")+
            (RepeatOrderYuan > 0 ? "仓库下期追加"+RepeatOrderYuan+"元。" : "仓库下期尚无订单。");
        public struct Arrival
        {
            public int badge, desk;
            public string name;
            public Day day;
            public bool isCrew;
            public bool Attends => day != Day.Off;
        }
        public Arrival[] RollCall()
        {
            var result = new Arrival[Names.Length + TuesdayPlaces];
            for (int i = 0; i < result.Length; i++)
            {
                bool crew = i >= Names.Length;
                int employee = i - Names.Length;
                var day = crew ? (crewDesks[employee]>=0 ? Day.Tuesday : Day.Off) : seats[i];
                result[i] = new Arrival { badge = i, desk = crew ? crewDesks[employee] : desks[i], day = day,
                    isCrew = crew, name = crew ? CrewNames[employee] : Names[i] };
            }
            return result;
        }
        public FundAction Result()
        {
            var rows = new List<string>();
            for (int i = 0; i < Names.Length; i++)
            {
                bool prepaid=i==2 || (i==1 && Signup.lu==LuForm.WednesdayBooked);
                string result = seats[i] == Day.Off ? "这期没来，"+(prepaid?"退回预缴的"+TuitionYuan+"元。":"本期未收学费。")+"没有续报。"
                    : "到"+Days[(int)seats[i]]+"上课。"+(prepaid?"原预缴的"+TuitionYuan+"元转入本期，本次没再收钱。":"到课交了本期学费"+TuitionYuan+"元。")+
                      "下期续报"+TuitionYuan+"元。";
                rows.Add(Names[i]+"　"+result+Paper(i));
            }
            string crew=string.Join("、",RollCall().Where(a=>a.isCrew && a.Attends).Select(a=>a.name+"在"+(a.desk+1)+"号台"));
            rows.Add("仓库　周二实到"+WarehouseSeats+"人"+(crew.Length>0?"，"+crew:"")+"。本期培训费"+CompanyYuan+"元，下期订单"+RepeatOrderYuan+"元。");
            rows.Add(TeacherAgrees?"班表由唐蕙签字。"+TeacherNote:"投资人坚持采用，唐蕙保留异议。"+TeacherNote);
            return new FundAction { id = "decision", release = "schoolRoster", schoolOverrideTeacher = !TeacherAgrees,
                label = "周二实操班交班单", time = 1, cost = 0,
                summary = "唐蕙点完名，散报学员实到"+Attending+"人，本期学费"+CurrentTuitionYuan+"元，下期续报"+RenewalYuan+"元。仓库来了"+WarehouseSeats+
                    "人，本期培训费"+CompanyYuan+"元，下期订单"+RepeatOrderYuan+"元。"+(ExtraCost > 0 ? "周六加课花了"+ExtraCost+"元。" : ""),
                changes = rows.ToArray(),
                saleAdjustment = SaleAdjustment, holdingAdjustment = HoldAdjustment };
        }
    }
}
