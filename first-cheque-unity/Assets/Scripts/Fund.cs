using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCheque
{
    [Serializable] public class OfferTerms { public float amount, equity; }
    [Serializable] public class Rival : OfferTerms { public string name; }
    [Serializable] public class CompanyFact { public string label, value; }
    [Serializable] public class Investigation { public string id, label, text, insight; public int cost; }
    [Serializable] public class Commitment { public string id, label, summary; public int fit; }
    [Serializable] public class ConversationOption { public string id, label, approach, response; public bool ifInvested; }
    [Serializable] public class Conversation { public string question; public ConversationOption[] options; }
    [Serializable] public class GrowthOption { public string id, label, summary, tag, promise, result, extra; public int cost, time, gain; }
    [Serializable] public class Market { public float bid, future; public string risk, strong, weak, outside; }
    [Serializable] public class Company
    {
        public string id, name, industry, product, founder, role, pitch, voice, signingLine;
        public OfferTerms ask;
        public Rival rival;
        public CompanyFact[] facts;
        public Investigation[] investigations;
        public Commitment[] commitments;
        public Conversation conversation;
        public GrowthOption[] growth;
        public Market market;
    }
    [Serializable] public class FundAction
    {
        public string id, label, summary, release;
        public string openingReceiptId, openingRoster;
        public SchoolRoster.Registration schoolForm;
        public SchoolRoster.Draft schoolPlan;
        public PlacementRun.Draft yardReceipt;
        public FirstMonday.Draft mondayReceipt;
        public bool schoolOverrideTeacher;
        public int cost, time, saleAdjustment, holdingAdjustment;
        public float score;
        public string[] changes;
    }
    [Serializable] public class ExitRecord { public string choice, reason; public float value; }
    [Serializable] public class DealState
    {
        public string id, status = "open", reason = "", news = "", commitment;
        public float invested, stake;
        public int financingCounter, financingLots;
        public float financingAmount, financingEquity, financingReserve;
        public string financingPromise;
        public int trust = 50, gain;
        public bool fulfilled;
        public bool yardDeparted;
        public PlacementRun.Draft yardDraft;
        public bool mondayStarted;
        public FirstMonday.Draft mondayDraft;
        public bool nightAsked, nightPriceConcern;
        public int nightNegotiation;
        public float nightOfferAmount, nightOfferEquity;
        public string nightOfferPromise;
        public ConversationOption conversation;
        public ExitRecord exit;
        public List<Investigation> evidence = new List<Investigation>();
        public List<FundAction> actions = new List<FundAction>();
    }
    [Serializable] public class LogEntry { public string id, company, type, text; }
    [Serializable] public class FundState
    {
        public int version = 1, time, round, batchSeed, batchReading;
        public bool batchLooseObserved;
        public bool schoolPurchaseRead;
        public LiquidityState liquidity;
        public float cash;
        public string phase = "deal";
        public List<DealState> deals = new List<DealState>();
        public List<LogEntry> log = new List<LogEntry>();
    }
    [Serializable] public class FundResult { public bool ok, accepted, counter; public string message; }
    [Serializable] public class TermsPreview { public float valuation, remainingCash; public string founderHint, commitmentLabel; }
    [Serializable] public class ExitOption { public string id, label, summary; public float value; }
    [Serializable] public class ReportRow
    {
        public string id, name, status, news, reason;
        public float invested, stake, value, profit;
        public bool fulfilled;
        public ExitRecord exit;
        public ConversationOption conversation;
        public List<FundAction> actions;
    }
    [Serializable] public class FundReport
    {
        public float cash, holdings, nav, profit, rate;
        public string title, summary;
        public ReportRow[] companies;
    }

    public static partial class Fund
    {
        public const int StartCash = 160, StartTime = 10;
        public static int WorkshopDays(bool broad)=>broad?2:1;
        public static int WorkshopCash(bool broad)=>broad?3:1;
        public static readonly Company[] Companies = new[]
        {
            new Company
            {
                id = "night",
                name = "夜航",
                industry = "零售软件",
                product = "面包店补货软件",
                founder = "沈禾",
                role = "前连锁面包店运营主管",
                pitch = "店里晚上盘点，厨房照单备好明早的面包。最近常有店员漏报，我想先跟他们上几天晚班。",
                ask = new OfferTerms { amount = 52, equity = 15 },
                rival = new Rival { name = "迅流资本", amount = 60, equity = 14 },
                facts = new[] {
                    new CompanyFact { label = "在用门店", value = "30家" },
                    new CompanyFact { label = "每店月费", value = "680元" },
                    new CompanyFact { label = "资金用途", value = "到新门店试用" }
                },
                investigations = new[] {
                    new Investigation { id = "customers", label = "查客户名单", cost = 1, text = "30家店里，24家属于同一集团。采购负责人想续约，但得先看看这套软件换一家店还好不好用。", insight = "sales" },
                    new Investigation { id = "shadow", label = "跟店员上晚班", cost = 2, text = "打烊时，店员又把收银机里的数字抄了一遍。货架数完了，冷柜却没人查。沈禾拉开柜门，和店员把余货记上。", insight = "product" }
                },
                commitments = new[] {
                    new Commitment { id = "pilot", label = "陪店员试用", summary = "到店里跟一次晚班，动手改补货流程。", fit = 14 },
                    new Commitment { id = "channel", label = "介绍连锁客户", summary = "约另一家连锁的采购负责人来谈试用。", fit = 5 },
                    new Commitment { id = "autonomy", label = "让团队决定怎么改", summary = "产品怎么改，由沈禾和店员商量。", fit = 2 }
                },
                voice = "采购这阵子正看新软件，我也想接这单。可要是有人愿意陪我值个晚班，那就更好了。",
                signingLine = "沈禾签了字，又在支票存根上留了个地址。“晚班九点交接。我在店里等你。”",
                conversation = new Conversation
                {
                    question = "新客户约我们今晚演示软件。老店长也约了今晚，要查昨天漏报的那一单。你说先去哪儿？",
                    options = new[] {
                        new ConversationOption { id = "lateShift", label = "先去店里，请采购改天见。", approach = "pilot", response = "行，收银条我留着呢。咱们去店里对一遍，我让同事给采购回个电话。" },
                        new ConversationOption { id = "buyer", label = "先见采购，明晚再去店里。", approach = "channel", response = "也行。这一季就这么一次采购会。我先问问店长，明晚还能不能等我们。" }
                    }
                },
                growth = new[] {
                    new GrowthOption
                {
                    id = "intro",
                    label = "约新客户试用",
                    summary = "带团队去见另一家连锁的采购负责人，谈几家门店先付费试用。",
                    cost = 4,
                    time = 2,
                    tag = "sales",
                    promise = "channel",
                    gain = 10,
                    result = "新客户愿意付费，先让三家店试用。",
                    extra = "你提前看过客户名单，特意选了三个不同的商圈，好看看这套软件换个地方管不管用。"
                },
                    new GrowthOption { id = "delegate", label = "请人培训店员", summary = "请顾问到门店，教晚班店员盘点交班。", cost = 7, time = 1, gain = 6, result = "顾问教店员照清单交班。现在晚班漏填的盘点表少了。" }
                },
                market = new Market
                {
                    bid = 1.03f,
                    future = 1.19f,
                    risk = "老客户续约，月费就有着落。接下来得看第二家连锁愿不愿意签。",
                    strong = "新客户把软件用到了整个片区。夜航签下了第二份年单。",
                    weak = "老客户把续约预算砍了一成，新客户还没批下来。",
                    outside = "夜航接到了连锁集团的订单。合同约定只供这一家，其他品牌的试用只好先停。"
                }
            },
            new Company
            {
                id = "clear",
                name = "澄芯",
                industry = "消费硬件",
                product = "徒手就能换滤芯的净水器",
                founder = "梁屿",
                role = "前家电结构工程师",
                pitch = "以前换个滤芯，用户要请半天假等师傅。现在自己就能换，可有几台没扣紧，漏了水。经销商催着要货，我想再试一轮。",
                ask = new OfferTerms { amount = 58, equity = 16 },
                rival = new Rival { name = "众拓实业", amount = 63, equity = 15 },
                facts = new[] {
                    new CompanyFact { label = "试用家庭", value = "180户" },
                    new CompanyFact { label = "每台售价", value = "899元" },
                    new CompanyFact { label = "资金用途", value = "生产首批净水器" }
                },
                investigations = new[] {
                    new Investigation { id = "returns", label = "跟师傅跑售后", cost = 1, text = "几台漏水的机器，水泵都没坏。用户说听见咔哒一声就松了手。梁屿拆开一看，滤芯还差一点才扣紧。", insight = "product" },
                    new Investigation { id = "supplier", label = "问工厂的排期", cost = 2, text = "工厂可以先做一小批。要是全开工了再改模具，就得重新排队。经销商在催货，梁屿还没签字。", insight = "supply" }
                },
                commitments = new[] {
                    new Commitment { id = "autonomy", label = "让工程师定投产日期", summary = "工程团队确认样机可靠后，再安排量产。", fit = 14 },
                    new Commitment { id = "pilot", label = "陪用户试换滤芯", summary = "和首批用户一起换滤芯，再动手改样机。", fit = 8 },
                    new Commitment { id = "channel", label = "帮忙联系工厂", summary = "和代工厂谈分批交货，留出抽检的时间。", fit = 0 }
                },
                voice = "晚一个月上市，我认。机器要放进人家厨房，什么时候能出厂，得由我签字。",
                signingLine = "梁屿指着量产那一条，又读了一遍。“出厂前得我点头。好，这份我签。”",
                conversation = new Conversation
                {
                    question = "经销商订了下周的展位，样机还差一轮测试。你觉得去不去？",
                    options = new[] {
                        new ConversationOption { id = "engineer", label = "等你们测完，再约展位。", approach = "autonomy", response = "好，我和师傅把这批锁扣再测一遍。展位的事，我去跟经销商解释。" },
                        new ConversationOption { id = "household", label = "展位留着，请老客户现场试换。", approach = "pilot", response = "那我带个师傅过去，看着他们换。样机就留在展台，这次谁也别带回家。" }
                    }
                },
                growth = new[] {
                    new GrowthOption
                {
                    id = "supplier",
                    label = "和工厂谈分批交货",
                    summary = "跟工厂商量先做一小批，发现问题还来得及返工。",
                    cost = 5,
                    time = 2,
                    tag = "supply",
                    promise = "channel",
                    gain = 10,
                    result = "工厂同意分两批交货。头一批装箱前，我们又查了一遍锁扣。",
                    extra = "幸好你提前问过排期，厂里给我们留了时间，还能再调一次模具。"
                },
                    new GrowthOption { id = "delegate", label = "请师傅教安装", summary = "让安装师傅教经销商怎么演示换芯。", cost = 8, time = 1, gain = 6, result = "师傅教会了经销商怎么确认滤芯扣紧。第一批货卖出去，上门维修的次数少了。" }
                },
                market = new Market
                {
                    bid = 1.22f,
                    future = 0.95f,
                    risk = "现在有家电品牌愿意收购。继续持股，就要看公司能不能垫得起下一批零件款。",
                    strong = "第二批净水器很少返修，经销商愿意每季补货。",
                    weak = "经销商推迟了付款，公司只能先垫下一批的零件款。",
                    outside = "澄芯赶上了大促。货卖得快，打电话来报修滤芯卡扣的人也多了。"
                }
            },
            new Company
            {
                id = "class",
                name = "见习社",
                industry = "职业教育",
                product = "转岗实操夜校",
                founder = "唐蕙",
                role = "前职校教研组长",
                pitch = "学员白天还得上班，晚上来这儿练仓库里的活儿。课上完了，得有地方让他们试一试。你认识肯带新人的师傅吗？",
                ask = new OfferTerms { amount = 42, equity = 14 },
                rival = new Rival { name = "桥北教育", amount = 48, equity = 13 },
                facts = new[] {
                    new CompanyFact { label = "付费学员", value = "96人" },
                    new CompanyFact { label = "每期课程", value = "6周" },
                    new CompanyFact { label = "资金用途", value = "安排学员试岗" }
                },
                investigations = new[] {
                    new Investigation { id = "roster", label = "旁听选班", cost = 1, text = "有个学员交完钱才知道周二班满了，只好退款。唐蕙拿出值班表，逐个给上夜班的学员调课。", insight = "product" },
                    new Investigation { id = "employers", label = "走访招工企业", cost = 2, text = "两家企业都在抢能上夜班的人。附近物流园有白班空缺，园里想先跟老师谈谈，学员练到什么程度才让上岗。", insight = "sales" }
                },
                commitments = new[] {
                    new Commitment { id = "channel", label = "帮学员找试岗机会", summary = "介绍一家用人单位，给学员谈几个试岗名额。", fit = 15 },
                    new Commitment { id = "autonomy", label = "让老师定课程", summary = "让老师自己决定教什么、怎么教。", fit = 5 },
                    new Commitment { id = "pilot", label = "帮学员改报名流程", summary = "陪学员报一次名，动手改选班流程。", fit = 3 }
                },
                voice = "能给学生找个试岗的地方，比再招一班人要紧。还没谈妥的岗位，我不会写进招生简章。",
                signingLine = "唐蕙签完字，拿出了这期的学员名单。“去见企业那天，给我留个座儿。我想听听他们要什么人。”",
                conversation = new Conversation
                {
                    question = "物流园愿意给六个试岗名额，想借半天课，让学生练他们的工单。这半天怎么排？",
                    options = new[] {
                        new ConversationOption { id = "placement", label = "请园里的师傅来带半天课。", approach = "channel", response = "那我请师傅带张真工单来，当面说说哪一步最容易出错。这堂先让学生自己选。" },
                        new ConversationOption { id = "curriculum", label = "先上通用课，到园里再练工单。", approach = "autonomy", response = "也好。学生以后换个仓库，也该会做这份活。那六个名额就麻烦你跟园里确认一下。" }
                    }
                },
                growth = new[] {
                    new GrowthOption
                {
                    id = "employers",
                    label = "联系物流园谈试岗",
                    summary = "和物流园商量怎么考实操，给学员争取试岗名额。",
                    cost = 3,
                    time = 2,
                    tag = "sales",
                    promise = "channel",
                    gain = 11,
                    result = "物流园给了第一批白班试岗名额，几个只能白天来的学员终于也有了去处。",
                    extra = "你事先问过园里的考核要求，其中一家企业答应分摊实训费。"
                },
                    new GrowthOption { id = "delegate", label = "请班主任跟班", summary = "请班主任安排候补、调课，并回访缺课的学员。", cost = 6, time = 1, gain = 6, result = "班主任挨个打电话问谁能来。有人退课，候补的学员当天就能补上。" }
                },
                market = new Market
                {
                    bid = 1.05f,
                    future = 1.12f,
                    risk = "下期收入得看雇主还愿不愿意合作。光靠花钱打广告招生，班里多几个人也难赚钱。",
                    strong = "合作企业又签了两期课。几位老学员带了同事来报名。",
                    weak = "春招推迟了，下期班还得花钱打广告才招得满。",
                    outside = "有了教育集团出钱招生，见习社的教室坐满了，试岗名额却只多了几个。"
                }
            }
        };
        static float Money(double n) { return (float)(Math.Round(n, 1, MidpointRounding.AwayFromZero)); }
        static bool Finite(float n) { return !float.IsNaN(n) && !float.IsInfinity(n); }
        static FundResult Ok(string reason, bool accepted = false) { return new FundResult { ok = true, message = reason, accepted = accepted }; }
        static FundResult Fail(string reason) { return new FundResult { message = reason }; }
        public static Company Company(string id) { return Array.Find(Companies, c => c.id == id); }
        public static DealState Deal(FundState s, string id) { return s.deals.Find(d => d.id == id); }
        public static Company Current(FundState s) { return s.phase == "deal" && s.round >= 0 && s.round < Companies.Length ? Companies[s.round] : null; }
        public static FundState Create()
        {
            var s = new FundState { cash = StartCash, time = StartTime };
            foreach (var c in Companies) s.deals.Add(new DealState { id = c.id });
            return s;
        }
        public static FundState Create(int seasonSeed)
        {
            if(seasonSeed==0)throw new ArgumentOutOfRangeException(nameof(seasonSeed));
            var s=Create();s.version=8;s.batchSeed=seasonSeed;return s;
        }

        // Unity's inline-class serialization may deserialize a null reference into an empty DTO.
        public static FundState Normalize(FundState s)
        {
            if (s == null || s.deals == null || s.deals.Count != Companies.Length || s.round < 0 || s.round > Companies.Length) return null;
            if (s.phase != "deal" && s.phase != "operations" && s.phase != "exit" && s.phase != "complete") return null;
            if (s.phase == "deal" && s.round >= Companies.Length) return null;
            if (s.log == null) s.log = new List<LogEntry>();
            if (s.liquidity!=null && !Liquidity.HasOpened(s)) s.liquidity=null;
            ClearBatch.RestoreReadings(s);
            foreach (var c in Companies)
            {
                var d = s.deals.Find(x => x != null && x.id == c.id);
                if (d == null) return null;
                if (d.evidence == null) d.evidence = new List<Investigation>();
                if (d.actions == null) d.actions = new List<FundAction>();
                if (d.exit != null && string.IsNullOrEmpty(d.exit.choice)) d.exit = null;
                if (d.conversation != null && string.IsNullOrEmpty(d.conversation.id)) d.conversation = null;
                if (d.conversation != null && !d.conversation.ifInvested){
                    d.conversation = Array.Find(c.conversation.options, o => o.id == d.conversation.id) ?? d.conversation;
                    if(NightNegotiation.Active(s,c.id))d.conversation=NightNegotiation.Reply(s,d.conversation);
                }
                for (int i = 0; i < d.evidence.Count; i++)
                {
                    var entry = d.evidence[i];
                    if (entry != null)
                        d.evidence[i] = c.id=="clear" && entry.id=="returns" && ClearBatch.Active(s)
                            ? ClearBatch.Evidence(ClearBatch.ChequeNote(s)):Array.Find(c.investigations, clue => clue.id == entry.id) ?? entry;
                }
            }
            return s;
        }
        static void Record(FundState s, Company c, string type, string text)
        {
            s.log.Add(new LogEntry { id = c.id, company = c.name, type = type, text = text });
        }
        static void Advance(FundState s)
        {
            ++s.round;
            if (s.round == Companies.Length) s.phase = s.deals.Any(d => d.status == "owned") ? "operations" : "complete";
        }
        public static FundResult Investigate(FundState s, string id) => Investigate(s,id,null);
        public static FundResult Investigate(FundState s, string id, string fieldNote)=>RecordInvestigation(s,id,fieldNote,false);
        internal static FundResult RecordInvestigation(FundState s,string id,string fieldNote,bool pressureTest)
        {
            var c = Current(s);
            if (c == null) return Fail("这场会面已经结束了。");
            var d = Deal(s, c.id);
            if(ClearBatch.Active(s) && c.id=="clear" && id=="returns" && !pressureTest)return Fail("先取出退件，装上滤芯试水。");
            if(d.nightNegotiation!=0)return Fail("首份报价已经交了。只能修改这张支票，或结束会面。");
            var item = Array.Find(c.investigations, e => e.id == id);
            if (item == null) return Fail("请先选一份调查材料。");
            if (d.evidence.Any(e => e.id == id)) return Fail("这条线索已经记下了。");
            if (s.time < item.cost) return Fail("这次调查需要" + item.cost + "天，本季只剩" + s.time + "天。");
            s.time -= item.cost;
            d.evidence.Add(pressureTest?ClearBatch.Evidence(fieldNote):item);
            bool visited=item.insight=="product" && !string.IsNullOrWhiteSpace(fieldNote);
            string entry=visited?fieldNote:item.text;
            Record(s, c, visited?"fieldVisit":"investigate", entry);
            return Ok(entry);
        }
        public static FundResult Talk(FundState s,string replyId)=>Talk(s,replyId,false);
        public static FundResult Talk(FundState s,string replyId,bool ifInvested)
        {
            var c = Current(s);
            if (c == null) return Fail("这场会面已经结束了。");
            var d = Deal(s, c.id);
            if (d.conversation != null || d.nightNegotiation!=0) return Fail("你们已经谈过这件事了。");
            var reply = Array.Find(c.conversation.options, o => o.id == replyId);
            if (reply == null) return Fail("请先选一句你想说的话。");
            if(NightNegotiation.Active(s,c.id))reply=ifInvested?NightNegotiation.InvestmentOffer(s,reply):NightNegotiation.Reply(s,reply);
            d.conversation = reply;
            Record(s, c, "talk", "你说：“" + reply.label + "” " + c.founder + "说：“" + reply.response + "”");
            return Ok(reply.response);
        }
        public static FundResult AskNight(FundState s){
            var c=Current(s);
            if(c==null || !NightNegotiation.Active(s,c.id))return Fail("眼下没有这场会面。");
            var d=Deal(s,c.id);
            if(d.nightAsked || d.nightNegotiation!=0)return Fail("你已经问过沈禾了。");
            d.nightAsked=true;string answer=NightNegotiation.Answer(s);Record(s,c,"question",answer);return Ok(answer);
        }
        public static FundResult ReviseNight(FundState s){
            var c=Current(s);
            if(c==null || !NightNegotiation.Active(s,c.id))return Fail("这场会面已经结束。");
            var d=Deal(s,c.id);
            if(d.nightNegotiation==2)return Ok("继续填写最后一份报价。");
            if(d.nightNegotiation!=1 || s.time<1)return Fail("这次没有约好再谈。");
            s.time--;d.nightNegotiation=2;
            Record(s,c,"revision","你把明天留给沈禾，占用1个工作日，只能再递一次报价。");
            return Ok("把修改过的支票重新交给沈禾。");
        }
        public static FundResult ReviseFinancing(FundState s)
        {
            var c=Current(s);
            if(c==null || !Financing.Active(s))return Fail("这场会面已经结束。");
            var d=Deal(s,c.id);
            if(d.financingCounter==2)return Ok("继续填写最后一份报价。");
            if(d.financingCounter!=1 || s.time<1)return Fail("本季已没有约好的改价时间。");
            s.time--;d.financingCounter=2;
            Record(s,c,"revision","你为修改用途和股份留出一天，明天再交最后一份报价。");
            return Ok("请按刚谈过的收款人、股比和承诺改支票。");
        }
        public static TermsPreview Terms(FundState s, float amount, float equity, string commitment)
        {
            var c = Current(s);
            if (c == null) return null;
            var collaboration = Array.Find(c.commitments, o => o.id == commitment);
            return new TermsPreview { valuation = Finite(amount) && Finite(equity) && equity > 0 ? Money(Financing.EquityCash(s,c.id,amount) * 100 / equity) : 0,
                remainingCash = Finite(amount) ? Money(s.cash - amount) : s.cash, founderHint = NightNegotiation.Active(s,c.id)?NightNegotiation.Voice(s):c.voice, commitmentLabel = collaboration?.label ?? "" };
        }
        public static FundResult Offer(FundState s, float amount, float equity, string commitment)
        {
            var c = Current(s);
            if (c == null) return Fail("本季的会面都结束了。");
            var priority = Array.Find(c.commitments, p => p.id == commitment);
            if (priority == null || !Finite(amount) || !Finite(equity) || equity < 1 || equity > 49 || amount <= 0 ||
                Math.Abs(Money(amount) - amount) > 0.00001 || Math.Abs(Money(equity) - equity) > 0.00001)
                return Fail("请定好投资金额和持股比例，再选一项合作约定。");
            if (amount > s.cash) return Fail("现金不够。调低投资金额后再盖章。");
            var d = Deal(s, c.id);
            bool night=NightNegotiation.Active(s,c.id);
            if(night && d.nightNegotiation==1)return Fail("先和沈禾约好再谈，或收起支票。");
            if(night && d.nightNegotiation==2 && amount==d.nightOfferAmount && equity==d.nightOfferEquity && commitment==d.nightOfferPromise)
                return Fail("这还是原来的报价。请改出资、股份或承诺；不想改就把支票收回来。");
            if(Financing.Active(s)){
                if(d.financingCounter==1)return Fail("先约好时间再改价，或收起支票。");
                if(d.financingCounter==2 && d.financingAmount==amount && d.financingEquity==equity && d.financingPromise==commitment)
                    return Fail("还没有改动。请改支票或收起来。");
                var objection=Financing.Objection(c.id,amount,equity);
                if(objection.Length>0){
                    d.financingAmount=amount;d.financingEquity=equity;d.financingPromise=commitment;
                    if(d.financingCounter==0 && d.nightNegotiation==0 && s.time>0){
                        d.financingCounter=1;d.reason=c.founder+"把支票退给你。"+objection+"改一份，明天再来。";
                        Record(s,c,"counter",d.reason);return new FundResult{ok=true,counter=true,message=d.reason};
                    }
                    d.financingCounter=3;d.status="lost";d.reason=c.founder+"选择了"+c.rival.name+"。"+objection;
                    d.news=c.market.outside;if(night)d.nightNegotiation=3;Record(s,c,"offer",d.reason);Advance(s);return Ok(d.reason);
                }
            }
            var equityCash=Financing.EquityCash(s,c.id,amount);
            double runway = equityCash / c.ask.amount;
            double askRatio = c.ask.amount / c.ask.equity;
            double economics = Math.Min(1.65, equityCash / equity / askRatio) * 48 + Math.Min(1.35, runway) * 17;
            double rivalScore = Math.Min(1.65, c.rival.amount / c.rival.equity / askRatio) * 48 + c.rival.amount / c.ask.amount * 17;
            int credibility = 0;
            if (d.conversation != null) credibility = d.conversation.approach == commitment ? 4 : -2;
            if(night && NightNegotiation.RequestedChange(s,d,commitment))credibility=4;
            int fit=night?NightNegotiation.Fit(s,commitment):priority.fit;
            double score=economics+fit+credibility+d.evidence.Count*1.5;
            bool accepted = runway >= 0.72 && score >= rivalScore;
            bool pledgeNeeded=night && commitment!=NightNegotiation.Priority(s);
            // Quote the objection that would remain after meeting her request. Revisions she
            // explicitly asked for earn the same credibility as keeping the initial word.
            double bestPromiseScore=economics+15+(pledgeNeeded?4:credibility)+d.evidence.Count*1.5;
            bool priceNeeded=runway<.72 || bestPromiseScore<rivalScore;
            if(night && !accepted && d.nightNegotiation==0 && d.financingCounter==0 && s.time>=1 && runway>=.82 && score>=rivalScore-24){
                d.nightNegotiation=1;d.nightOfferAmount=amount;d.nightOfferEquity=equity;d.nightOfferPromise=commitment;
                d.nightPriceConcern=priceNeeded;
                d.reason=NightNegotiation.Feedback(s,amount,equity,pledgeNeeded,priceNeeded,false);
                Record(s,c,"counter",d.reason);
                return new FundResult{ok=true,counter=true,message=d.reason};
            }
            if (accepted)
            {
                s.cash = Money(s.cash - amount);
                d.status = "owned"; d.invested = amount; d.stake = equity; d.commitment = commitment;
                if(Financing.Active(s))Financing.Sign(d);
                d.trust = 49 + fit + d.evidence.Count * 3 + credibility;
                d.reason = night?NightNegotiation.Signed(s,commitment):priority.fit >= 10 ? c.signingLine
                    : c.founder + "接受了报价。资金够用，团队也能保留足够的股份。";
                if (!night && credibility > 0 && priority.fit < 10) d.reason += "你们刚谈过的事也写进了协议。";
            }
            else
            {
                d.status = "lost";
                d.reason = runway < 0.72 ? "这笔钱撑不到下一阶段，" + c.founder + "最后选了" + c.rival.name + "。"
                    : c.founder + "觉得另一家的条件更合适，最后选了" + c.rival.name + "。";
                if (runway >= 0.72 && credibility < 0) d.reason += "你答应帮的忙，和刚才谈的不一样。";
                if(night && d.nightNegotiation==2)d.reason=NightNegotiation.Feedback(s,amount,equity,pledgeNeeded,priceNeeded,true);
                d.news = c.market.outside;
            }
            if(night)d.nightNegotiation=3;
            if(d.financingCounter!=0)d.financingCounter=3;
            Record(s, c, "offer", d.reason);
            Advance(s);
            return Ok(d.reason, accepted);
        }
        public static FundResult Pass(FundState s)
        {
            var c = Current(s);
            if (c == null) return Fail("这场会面已经结束了。");
            var d = Deal(s, c.id);
            d.status = "passed"; d.reason = "你决定这次不投。团队接受了" + c.rival.name + "的投资。"; d.news = c.market.outside;
            if(NightNegotiation.Active(s,c.id))d.nightNegotiation=3;
            Record(s, c, "pass", d.reason);
            Advance(s);
            return Ok(d.reason);
        }
        static FundResult CheckAction(FundState s, string id, int time, int cost)
        {
            if ((s.phase != "deal" && s.phase != "operations") || Deal(s, id)?.status != "owned") return Fail("只有签约的公司才能安排这项工作。");
            if (s.time < time) return Fail("这件事需要" + time + "天，本季只剩" + s.time + "天。");
            if (s.cash < cost) return Fail("这件事需要" + cost + "万元，手头的现金不够。");
            return null;
        }
        static FundResult ApplyAction(FundState s, Company c, FundAction action, int gain, string promise,int ordinaryTrust=4)
        {
            var d = Deal(s, c.id);
            s.time -= action.time; s.cash = Money(s.cash - action.cost); d.gain += gain;
            bool matches = !string.IsNullOrEmpty(promise) && d.commitment == promise;
            d.fulfilled |= matches;
            d.trust = Math.Min(100, d.trust + (matches ? 12 : ordinaryTrust));
            d.actions.Add(action);
            Record(s, c, action.id, action.summary);
            return Ok(action.summary);
        }
        public static FundResult Operate(FundState s, string id, string actionId)
        {
            var c = Company(id);
            var action = c == null ? null : Array.Find(c.growth, x => x.id == actionId);
            if (action == null) return Fail("这家公司没有这项安排。");
            if (UsesYard(s,id) && actionId=="employers") return Fail("两位师傅在园区等着。到收货台交过工单，再一起确认试岗。");
            var denied = CheckAction(s, id, action.time, action.cost);
            if (denied != null) return denied;
            var d = Deal(s, id);
            if (d.actions.Any(a => a.id == actionId)) return Fail("这件事本季已经办好了。");
            bool prepared = action.tag != null && d.evidence.Any(e => e.insight == action.tag);
            var facts = new FundAction { id = actionId, label = action.label, cost = action.cost, time = action.time,
                summary = action.result + (prepared ? action.extra : "") };
            return ApplyAction(s, c, facts, action.gain + (prepared ? 4 : 0), action.promise);
        }
        public static bool HasFieldEvidence(DealState d)
        {
            return d.evidence.Any(e => e != null && e.insight == "product") ||
                d.actions.Any(a => a.id == "workshop" && a.score >= 60 || a.id == "shift" && a.score >= 60);
        }
        public static bool ReadyToExpand(FundState s,DealState d)
        {
            if(UsesSchoolRoster(s,d.id)){
                var signed=SignedSchoolRoster(s);
                return signed!=null && signed.WarehouseSeats==SchoolRoster.TuesdayPlaces && signed.TeacherAgrees;
            }
            if(!ClearBatch.Active(s) || d.id!="clear")return HasFieldEvidence(d);
            return d.actions.Any(a=>a.id=="rework" || (a.id=="workshop" || a.id=="shift") && a.score>=60);
        }

        public const int OpeningDays=1, OpeningCash=1;
        public static bool UsesOpeningBoard(FundState s,string id)=>s!=null && s.version>=4 && id=="night";
        public static FundResult ApplyOpening(FundState s,OpeningRun run)
        {
            if(!UsesOpeningBoard(s,"night"))return Fail("本季沿用原来的门店上线安排。");
            var denied=CheckAction(s,"night",OpeningDays,OpeningCash);
            if(denied!=null)return denied;
            if(Deal(s,"night").actions.Any(a=>a.id=="decision"))return Fail("这季的上线安排已经入账了。");
            if(run==null || !run.Finished)return Fail("先排完最后一段，看八家店各自能不能交班。");
            int supported=run.PaidCount-run.IndependentCount;
            string unpaid=string.Join("、",run.Shops.Where(x=>!x.Paid).Select(x=>x.Name));
            string needsHelp=string.Join("、",run.Shops.Where(x=>x.Paid && !x.Independent).Select(x=>x.Name));
            string result=run.PaidCount+"家付了首月月费，共"+run.MonthlyFees.ToString("N0")+"元。"+
                run.IndependentCount+"家明天能自己交班。";
            if(needsHelp.Length>0)result+=needsHelp+"还要人帮忙。";
            if(unpaid.Length>0)result+=unpaid+"没赶上这次上线。";
            var action=new FundAction{id="decision",release="opening",label="八店上线交班",cost=OpeningCash,time=OpeningDays,
                summary=result,changes=run.Shops.Select(x=>x.Name+"　"+(x.Independent?"已付费，能独立交班":x.Paid?"已付费，下班仍需带教":"错过上线窗口，未付费")).ToArray(),
                saleAdjustment=run.PaidCount,holdingAdjustment=run.IndependentCount*2-supported*2};
            if(s.version>=5){
                action.openingReceiptId=Guid.NewGuid().ToString("N");
                action.openingRoster=OpeningFollowup.EncodeRoster(run.Snapshot());
            }
            return ApplyAction(s,Company("night"),action,0,null);
        }
        public static FundResult ApplyOpeningFollowup(FloorSave book,OpeningFollowup visit)
        {
            var s=book?.fund;
            if(s==null || s.version<5)return Fail("这份八店回执没有签下逐店交班底单。");
            var denied=CheckAction(s,"night",OpeningFollowup.Days,OpeningFollowup.Cost);
            if(denied!=null)return denied;
            if(Deal(s,"night").actions.Any(a=>a.id=="openingFollowup"))return Fail("这次回访已经入账。");
            var verified=OpeningFollowup.Restore(book,visit?.Snapshot());
            var action=verified?.ProposedAction();
            if(action==null)return Fail("先完成本次签收底单上的回访，再确认入账。");
            var result=ApplyAction(s,Company("night"),action,0,null,0);
            book.morning=null;
            return result;
        }
        public static FundResult Decide(FundState s, string id, string choice)
        {
            if(UsesSchoolRoster(s,id))return Fail("先把学员和仓库的席位排好，再交给唐蕙签字。");
            if(UsesOpeningBoard(s,id))return Fail("先和沈禾排完八家店的交班，再采用当晚的安排。");
            var decision = OwnerDecisionCase.For(id);
            if (decision == null || (choice != "steady" && choice != "expand"))
                return Fail("没有这项安排。");
            bool expand = choice == "expand";
            int days = expand ? decision.expandDays : decision.steadyDays;
            int cash = expand ? decision.expandCash : decision.steadyCash;
            var denied = CheckAction(s, id, days, cash);
            if (denied != null) return denied;
            var d = Deal(s, id);
            if (d.actions.Any(a => a.id == "decision")) return Fail("这件事已经定了。");
            bool ready = ReadyToExpand(s,d);
            var action = new FundAction {
                id = "decision", release = choice, label = expand ? decision.expand : decision.steady,
                summary = expand ? (ready ? decision.readyResult : decision.rushedResult) : decision.steadyResult,
                cost = cash, time = days,
                // Keep the consequences of this call fixed, even when research or product work happens later.
                saleAdjustment = expand ? (ready ? 15 : 10) : 2,
                holdingAdjustment = expand ? (ready ? 5 : -6) : 16
            };
            var result = ApplyAction(s, Company(id), action, 0, expand ? null : "autonomy");
            if (expand && d.commitment == "autonomy")
            {
                d.fulfilled = false;
                d.trust = Math.Max(0, d.trust-10);
            }
            return result;
        }

        static int ShiftGain(int score) => (int)Math.Round((score-45)*.22,MidpointRounding.AwayFromZero);
        public static string ShiftOutcome(int score){
            int gain=ShiftGain(score);
            return gain==0?"本季经营持平":gain>0?"本季经营改善 "+gain+" 点":"本季经营损失 "+(-gain)+" 点";
        }
        public static string ShiftOutcome(string company,int score)
        {
            int gain=ShiftGain(score);
            if(company=="night")
                return gain>0?"采购愿意拿这两家店的交接单去谈续约":gain<0?"采购看了交接单，打算压低续约价":"采购先维持原来的续约条件";
            if(company=="clear")
                return gain>0?"经销商看完交机记录，愿意再谈下批货":gain<0?"经销商担心返修，要在货款里多留一笔保证金":"经销商决定按原条件收货";
            return gain>0?"园区看过两班的报名记录，愿意接着谈包班":gain<0?"园区担心学员排不上班，想先缩小合作人数":"园区先按原来的人数留位";
        }
        public static FundResult FieldShift(FundState s,string id,int score,string summary)
        {
            var denied=CheckAction(s,id,1,0);
            if(denied!=null)return denied;
            if(Deal(s,id).actions.Any(a=>a.id=="shift"))return Fail("这家公司的交班记录已经入账了。");
            if(score<0 || score>100 || string.IsNullOrWhiteSpace(summary))return Fail("请先办完一单，再记下这班的实绩。");
            var action=new FundAction {id="shift",label="现场交班",score=score,time=1,
                summary=summary+ShiftOutcome(id,score)+"。"};
            return ApplyAction(s,Company(id),action,ShiftGain(score),null);
        }

        public static FundResult Workshop(FundState s, string id, float score, string summary, string release = "pilot", string[] changes = null)
        {
            bool broad=release=="rollout";
            int days=WorkshopDays(broad), cash=WorkshopCash(broad);
            var denied = CheckAction(s, id, days, cash);
            if (denied != null) return denied;
            if (Deal(s, id).actions.Any(a => a.id == "workshop")) return Fail("这家公司本季已经用上了你的改动。");
            if (!Finite(score) || score < 0 || score > 100 || string.IsNullOrWhiteSpace(summary)) return Fail("先让两位用户试完，再决定怎么用这次改动。");
            release = release == "rollout" ? "rollout" : "pilot";
            var action = new FundAction { id = "workshop", label = release == "rollout" ? "全面采用改动" : "小范围试用", score = score, release = release,
                changes = changes == null ? Array.Empty<string>() : changes.Where(x => !string.IsNullOrEmpty(x)).ToArray(),
                summary = summary, time = days, cost = cash };
            int gain = (int)Math.Floor((score - 38) * (release == "rollout" ? 0.35 : 0.26) + 0.5);
            return ApplyAction(s, Company(id), action, gain, "pilot");
        }
        public static FundResult ReworkBatch(FundState s){
            if(!ClearBatch.Active(s))return Fail("这季没有这批样机。");
            var denied=CheckAction(s,"clear",2,9);
            if(denied!=null)return denied;
            if(Deal(s,"clear").actions.Any(a=>a.id=="rework"))return Fail("这批锁扣已经换过了。");
            return ApplyAction(s,Company("clear"),new FundAction{id="rework",label="整批换锁扣",cost=9,time=2,
                summary="工厂停线拆开这批机头，换上新锁扣，逐台打水复验后再发货。"},0,null);
        }
        public static FundResult CloseOperations(FundState s)
        {
            if (s.phase != "operations") return Fail("请先结束本季的会面。");
            if (UsesYard(s,"class") && Deal(s,"class").yardDeparted)
            {
                var visit = OpenYard(s,false);
                if(visit==null)return Fail("园区的交接单还没核对好。");
                var receipt = CloseYard(s,visit);
                if(!receipt.ok)return receipt;
            }
            if(UsesYard(s,"class") && Deal(s,"class").mondayStarted){
                var monday=OpenMonday(s);
                if(monday==null)return Fail("周一的交接单和原工单对不上，暂时不能结账。");
                var filed=CloseMonday(s,monday);
                if(!filed.ok)return filed;
            }
            foreach (var c in Companies)
            {
                var d = Deal(s, c.id);
                if (d.status != "owned") continue;
                if (d.commitment == "autonomy") d.fulfilled = !OverruledTeam(d);
                if (!d.fulfilled) d.trust = Math.Max(0, d.trust - 10);
                var reports = new List<string>();
                foreach (var act in d.actions)
                {
                    if (act.id == "workshop" && act.changes != null && act.changes.Length > 0)
                        reports.Add("本季改动包括" + string.Join("、", act.changes) + "。" + act.summary);
                    else reports.Add(act.summary);
                }
                d.news = reports.Count > 0 ? string.Join(" ", reports.ToArray()) : c.market.weak;
                d.news+=ClearBatch.Quarter(s,d);
                d.news+=NightNegotiation.Quarter(s,d);
                var promise = Array.Find(c.commitments, x => x.id == d.commitment);
                Record(s, c, "quarter", d.news + (d.fulfilled ? "你兑现了“" : "你还没有兑现“") + promise.label + "”的约定。");
            }
            s.phase = "exit";
            return Ok("本季经营已经结束，有人出价收购你手里的股份。");
        }
        static double PositionBase(Company c, DealState d) { return c.ask.amount / c.ask.equity * d.stake; }
        public static float UnmanagedSaleValue(Company c, DealState d)
        {
            return Money(PositionBase(c, d) * c.market.bid);
        }
        public static float UnmanagedSaleValue(FundState s,Company c,DealState d)
        {
            return Money(PositionBase(c,d)*c.market.bid+ClearBatch.Value(s,d,false,false)+NightNegotiation.Value(s,d,false,false)+Financing.Value(s,d,false,false));
        }
        public static ExitOption[] ExitOptions(FundState s, string id)
        {
            var c = Company(id); var d = Deal(s, id);
            if (c == null || d == null || d.status != "owned" || s.phase != "exit" || d.exit != null) return Array.Empty<ExitOption>();
            float sell = SeasonBid(s,c,d);
            return new[] {
                new ExitOption { id = "sell", label = "卖出股份", summary = "按本季报价卖出，到账" + sell.ToString("0.#") + "万元。", value = sell },
                new ExitOption { id = "hold", label = "继续持有", summary = c.market.risk + "继续持有，按下季的估值结算。" }
            };
        }
        internal static float SeasonBid(FundState s,Company c,DealState d)
        {
            return Money(PositionBase(c, d) * (c.market.bid + (d.gain + d.actions.Sum(a => a.saleAdjustment)) / 100.0)
                + ClearBatch.Value(s,d,false) + NightNegotiation.Value(s,d,false) + Financing.Value(s,d,false));
        }
        public static FundResult Exit(FundState s, string id, string choice)
        {
            var option = Array.Find(ExitOptions(s, id), o => o.id == choice);
            if (option == null) return Fail("这笔股份现在不能处理。");
            var c = Company(id); var d = Deal(s, id);
            float value = option.value;
            string reason = "股份已卖出，款项已经到账。";
            if (choice == "hold")
            {
                double execution = d.gain >= 9 ? 0.12 : -0.23;
                double alignment = d.fulfilled ? 0.12 : -0.07;
                value = Money(PositionBase(c, d) * (c.market.future + d.gain / 95.0 + d.actions.Sum(a => a.holdingAdjustment) / 100.0 + execution + alignment)+ClearBatch.Value(s,d,true)+NightNegotiation.Value(s,d,true)+Financing.Value(s,d,true));
                reason = (d.fulfilled ? "你兑现了约定。按下轮融资的报价，你手里的股份值"
                    : "你还没兑现约定，新投资人的报价偏低。你手里的股份估值为") + value.ToString("0.#") + "万元。";
            }
            else s.cash = Money(s.cash + value);
            if(Financing.Active(s) && d.financingLots>0)reason+=choice=="hold"?"订单垫款的可收回额和已约定回款已并入这笔估值。":"订单垫款的可收回额和首期回款已并入这笔交割款。";
            d.exit = new ExitRecord { choice = choice, value = value, reason = reason };
            Record(s, c, choice, reason);
            if (s.deals.All(item => item.status != "owned" || item.exit != null)) s.phase = "complete";
            return Ok(reason);
        }
        public static FundReport Report(FundState s)
        {
            var rows = new List<ReportRow>(); float holdings = 0; int owned = 0, fulfilled = 0;
            foreach (var c in Companies)
            {
                var d = Deal(s, c.id);
                float value = d.exit == null ? d.invested : d.exit.value;
                if (d.status == "owned")
                {
                    owned++;
                    if (d.fulfilled) fulfilled++;
                    if (d.exit?.choice != "sell") holdings += value;
                }
                string news=d.news;
                if(s.phase=="complete" && d.status!="owned" && ClearBatch.Active(s) && c.id=="clear")
                    news=ClearBatch.Quarter(s,d);
                rows.Add(new ReportRow { id = c.id, name = c.name, status = d.status, news = news, reason = d.reason,
                    invested = d.invested, stake = d.stake, value = value, profit = Money(value - d.invested - d.actions.Sum(a => a.cost)),
                    exit = d.exit, actions = d.actions, fulfilled = d.fulfilled, conversation = d.conversation });
            }
            float nav = Money(s.cash + holdings), profit = Money(nav - StartCash);
            return new FundReport { cash = s.cash, holdings = Money(holdings), nav = nav, profit = profit, rate = Money(profit / StartCash * 100),
                title = owned == 0 ? "本季未投资" : profit >= 20 ? "本季盈利" : profit >= 0 ? "本季结算" : "本季亏损",
                summary = owned == 0 ? "三场会面结束，你手里仍是最初的160万元。翻页看看三家公司后来怎么样了。"
                    : "本季共投资" + owned + "家公司，兑现了" + fulfilled + "项约定。账上的净值是剩余现金加上所持股份的估值。", companies = rows.ToArray() };
        }
    }
}
