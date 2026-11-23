using System;
using System.Linq;

namespace FirstCheque
{
    public sealed class CapitalMandate
    {
        public string id, purpose, lot, founderLine, document;
        public int core, lotCost, lots, founderPercent, optionPool, control;
        public decimal FounderAfter(float equity) =>
            founderPercent * (100m - (decimal)equity) * (100m - optionPool) / 10000m;
        public string VoteNote => "团队现有" + founderPercent + "%表决权，下轮预留" + optionPool + "%给员工，稀释后团队仍须持有" + control + "%。";
    }

    public sealed class FinanceOrder
    {
        public int booked, deliverable, minDeliverable, maxDeliverable;
        public bool verified;
        public float advance, companyCash, repaid, share, value;
        public string reason, summary;
    }

    // A purchase-order advance is senior only to proceeds of the specified extra order.
    // It buys no votes and cannot claim value from the already funded base business.
    public static class Financing
    {
        static readonly CapitalMandate[] mandates = {
            new CapitalMandate { id="night",core=52,lotCost=5,lots=5,founderPercent=71,optionPool=8,control=50,
                purpose="32万跨店接入＋20万实施班组",lot="十二店驻场包",document="采购会入场证或续约验收单",
                founderLine="我得给工程师留期权。首批门店的接入有了着落，追加门店得有人给我签验收。" },
            new CapitalMandate { id="clear",core=58,lotCost=9,lots=6,founderPercent=67,optionPool=8,control=50,
                purpose="36万开模＋22万检测和首批厂线",lot="每千台区域排产",document="区域经销商追加采购单和退件保压台",
                founderLine="首批六千台有自己的合同。区域经销商还给我们留了货架；要加订，我得先保住工程团队的放行权。" },
            new CapitalMandate { id="class",core=42,lotCost=6,lots=7,founderPercent=69,optionPool=8,control=50,
                purpose="24万原班师资＋18万试岗准备",lot="四十人企业班",document="园区培训采购联",
                founderLine="学员交学费的六周班照开。另加的企业班，要看人事盖了几组章。课程怎么排，教研组要有最后一票。" }
        };
        public static bool Active(FundState s) => s!=null && s.version>=8 && s.batchSeed!=0;
        public static CapitalMandate Terms(string id) => Array.Find(mandates,m=>m.id==id);
        public static float AmountFor(string id,int lots)
        {
            var m=Terms(id);
            return m.core+Math.Max(0,Math.Min(m.lots,lots))*m.lotCost;
        }
        public static int LotsFor(string id,float amount)
        {
            var m=Terms(id);
            return Math.Max(0,Math.Min(m.lots,(int)Math.Floor((amount-m.core)/m.lotCost)));
        }
        internal static float EquityCash(FundState s,string id,float amount) => Active(s)?Math.Min(amount,Terms(id).core):amount;
        internal static float Money(double value) => (float)Math.Round(value,1,MidpointRounding.AwayFromZero);
        static string N(float value)=>value.ToString("0.#");
        static bool SchoolLarge(FundState s)=>(s.batchSeed&2)!=0;
        static bool KnowsSchool(FundState s)=>s.schoolPurchaseRead || Fund.Deal(s,"class").evidence.Any(e=>e.id=="employers");
        public static bool CanCallSchool(FundState s) => Active(s) && s.phase=="deal" && Fund.Current(s)?.id!="night" && (s.time>0 || KnowsSchool(s));
        public static string SchoolNote(FundState s)
        {
            if(!Active(s))return "";
            if(!KnowsSchool(s))return "待核实：给园区人事打电话，问盖章采购联究竟签了几组。";
            return SchoolLarge(s)
                ?"人事盖了七组章，每组四十名在岗员工。首期合同24.8万，扣余下材料配送2.8万回22万。两位学员都在园区亲自签单，已交付的组再续两期，每期净收12万。"
                :"人事只盖了一组章，后面的六组等下一批招工预算。首期交付净收22万，没有续期承诺；未用的师资定金不退。";
        }
        public static FundResult CallSchool(FundState s)
        {
            if(!CanCallSchool(s))return new FundResult{message="当前没有余下的工作日联系园区人事。"};
            if(!KnowsSchool(s)){
                s.time--;s.schoolPurchaseRead=true;
                s.log.Add(new LogEntry{id="class",company="见习社",type="schoolPurchase",text=SchoolNote(s)});
            }
            else s.schoolPurchaseRead=true;
            return new FundResult{ok=true,message=SchoolNote(s)};
        }
        public static string Brief(FundState s,string id)
        {
            var m=Terms(id);if(!Active(s)||m==null)return "";
            return m.founderLine+" 首期"+m.core+"万，"+m.purpose+"；每加一组"+m.lot+"垫"+m.lotCost+"万，最多"+m.lots+"组。";
        }
        public static string Evidence(FundState s,string id)
        {
            if(!Active(s))return "";
            if(id=="class")return SchoolNote(s);
            if(id=="night"){
                if(!Fund.Deal(s,id).nightAsked)return "待核实：问沈禾桌上的单子，老店续约与新采购能带来不同的驻场排期。";
                return NightNegotiation.BuyerWeek(s)?"采购周三留了五组扩店排期。你带她见到采购，已订的组每组回15万；错过就没有驻场回款。"
                    :"续约单只留一组驻场。陪小田把盘点单改好，首组回15万；其余预订的实施排期不会退钱。";
            }
            if(id!="clear")return "";
            const string terms="区域单每交千台扣余下制造配送成本后回31万；误期的备料每批只能转卖2万。";
            if(s.batchReading<2)return terms+" 待核实：对齐两道刻线后再保压，分清安装错位和锁扣缺陷。";
            return s.batchReading==2?terms+" 对齐后保压正常：按常规可交三批，与工厂谈好分批排产可交六批。"
                :terms+" 对齐后仍漏水：不换锁扣不能发货，整批返工最多赶上一批。";
        }
        public static string Preview(FundState s,string id,float amount,float equity)
        {
            if(!Active(s)||Terms(id)==null)return "";
            var m=Terms(id);
            int n=LotsFor(id,amount);float spare=Money(amount-m.core-n*m.lotCost);
            string shortfall=spare<0?"首期还差"+N(-spare)+"万":spare>m.lotCost || amount>AmountFor(id,m.lots)?"超出实际用途":
                spare>0?"另有"+N(spare)+"万零头到期原样退回":"没有零头";
            return "认股"+N(EquityCash(s,id,amount))+"万，订单垫款"+n*m.lotCost+"万（"+n+"组），"+shortfall+"。"+
                "团队稀释后"+m.FounderAfter(equity).ToString("0.0")+"%／须留"+m.control+"%。余款"+N(Money(s.cash-amount))+"万。";
        }
        public static string Objection(string id,float amount,float equity)
        {
            var m=Terms(id); string use="";
            if(amount<m.core)use=m.purpose+"，首期还差"+N(m.core-amount)+"万。";
            if(amount>AmountFor(id,m.lots))use="把"+m.lots+"组全订也只需要"+N(AmountFor(id,m.lots))+"万；多出的"+N(amount-AmountFor(id,m.lots))+"万没有付款对象。";
            string vote=m.FounderAfter(equity)<m.control?m.VoteNote+"按你的股比只剩"+m.FounderAfter(equity).ToString("0.0")+"%。":"";
            return use+vote;
        }
        internal static void Sign(DealState d)
        {
            var m=Terms(d.id);d.financingLots=LotsFor(d.id,d.invested);
            d.financingReserve=Money(d.invested-m.core-d.financingLots*m.lotCost);
        }
        static int EmployerSlips(FundState s,DealState d)
        {
            var action=d.actions.FirstOrDefault(a=>a.id=="employers" && a.yardReceipt!=null);
            if(action==null)return 0;
            var yard=PlacementRun.Restore(s.batchSeed,Fund.SignedSchoolRoster(s),action.yardReceipt);
            return yard==null?0:yard.Filled;
        }
        // Forecasts omit the actual unknown market result. Settlement may reveal it once the season has ended.
        public static FinanceOrder Order(FundState s,string id) => Calculate(s,id,true,true,false);
        public static FinanceOrder Order(FundState s,string id,bool hold) => Calculate(s,id,hold,true,false);
        internal static float Value(FundState s,DealState d,bool hold,bool actions=true) =>
            Calculate(s,d.id,hold,actions,true).value;
        internal static string Closing(FundState s,string id,bool hold) => Calculate(s,id,hold,true,true).summary;
        static FinanceOrder Calculate(FundState s,string id,bool hold,bool actions,bool settle)
        {
            var o=new FinanceOrder{reason="",summary=""};
            if(!Active(s))return o;
            var d=Fund.Deal(s,id);if(d==null || d.status!="owned")return o;
            var m=Terms(id);o.booked=d.financingLots;o.advance=o.booked*m.lotCost;
            if(o.booked==0){
                o.verified=true;o.repaid=o.value=d.financingReserve;
                o.summary=d.financingReserve>0?"未订追加排期。零头"+N(d.financingReserve)+"万原样退回。":"只付首期认股款，没有另订"+m.lot+"。";
                o.reason=o.summary;return o;
            }
            int cap,low,high,per,remaining,renewal=0;
            bool known,atEnd=s.phase=="exit"||s.phase=="complete";
            if(id=="night"){
                bool buyer=NightNegotiation.BuyerWeek(s);
                bool intro=actions&&d.actions.Any(a=>a.id=="intro");
                bool pilot=actions&&d.actions.Any(a=>a.id=="workshop"&&a.score>=60);
                low=Math.Min(pilot?1:0,intro?5:0);high=Math.Max(pilot?1:0,intro?5:0);
                cap=buyer?(intro?5:0):(pilot?1:0);per=15;remaining=0;known=d.nightAsked;
                o.reason=buyer?(intro?"采购已经接过你的引荐，最多能接五组门店。":"周三采购还没接到引荐。")
                    :(pilot?"盘点单通过了门店试用，可验收一组。":"老店仍等改过的盘点单。");
            }else if(id=="clear"){
                bool dry=(s.batchSeed&1)!=0;
                bool repaired=actions&&d.actions.Any(a=>a.id=="rework"),staged=actions&&d.actions.Any(a=>a.id=="supplier");
                low=repaired?1:0;high=staged?6:3;cap=dry?high:low;per=31;remaining=2;known=s.batchReading>=2;
                o.reason=dry?(staged?"工厂已排分批交付，最多能赶六批。":"合格批次沿用常规排单，能赶三批；分批排产可加到六批。")
                    :(repaired?"返工已经完成，只赶得上一批追加交货。":"渗水的锁扣尚未换过，追加货不能发。");
            }else{
                int slips=actions?EmployerSlips(s,d):0;
                low=slips>0?1:0;high=slips>0?7:2;cap=SchoolLarge(s)?high:low;per=22;remaining=0;known=KnowsSchool(s);
                if(hold && SchoolLarge(s) && slips==2)renewal=24;
                o.reason=SchoolLarge(s)?(slips==0?"七组采购里两组只需课堂交付，其余五组须有学员在园区签过工单。"
                    :slips==2?"两位学员都亲自交单；已交组持有到下季可按订单续两期。":"一位学员亲自交单，七组首期可交；续期仍缺第二份签单。")
                    :(slips>0?"园区只盖了一组章，试岗签单可以兑现这一组。":"一组条件采购仍等待首份学员工单。");
            }
            o.verified=known||atEnd||settle;
            if(!o.verified){
                o.minDeliverable=Math.Min(o.booked,low);o.maxDeliverable=Math.Min(o.booked,high);
                o.deliverable=o.minDeliverable==o.maxDeliverable?o.minDeliverable:-1;
                o.reason="现有工作安排下可交"+o.minDeliverable+"至"+o.maxDeliverable+"组；"+m.document+"还未核实。";
                o.summary="已定"+o.booked+"组，垫款"+N(o.advance)+"万。"+o.reason;
                return o;
            }
            o.deliverable=o.minDeliverable=o.maxDeliverable=Math.Min(o.booked,cap);
            float receipts=o.deliverable*(per+renewal)+(o.booked-o.deliverable)*remaining;
            o.companyCash=receipts;
            o.repaid=Math.Min(o.advance,receipts);
            o.share=Money((receipts-o.repaid)*d.stake/100.0);
            o.value=Money(o.repaid+o.share+d.financingReserve);
            o.summary=m.lot+"已订"+o.booked+"组，可交"+o.deliverable+"组×"+per+"万"+
                (o.booked>o.deliverable?"，未交"+(o.booked-o.deliverable)+"组×残值"+remaining+"万":"")+
                (renewal>0?"，每个交付组续两期×12万":"")+"。新增回款"+N(receipts)+"万，先还垫款"+N(o.repaid)+"万，余款按股分得"+N(o.share)+"万"+
                (d.financingReserve>0?"，另退零头"+N(d.financingReserve)+"万":"")+"。";
            return o;
        }
    }
}
