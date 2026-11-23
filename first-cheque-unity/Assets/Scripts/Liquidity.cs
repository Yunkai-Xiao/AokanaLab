using System;
using System.Collections.Generic;

namespace FirstCheque
{
    [Serializable] public class LiquidityPosition
    {
        public string id, buyer, buyerPurpose;
        public int openingUnits, soldUnits, bidYuan, markYuan, claimYuan, unitYuan, budgetYuan;
    }

    public sealed class LiquidityBid
    {
        public string buyer, purpose, summary;
        public int unitYuan, budgetYuan, maxUnits, remainingUnits, remainingBudgetYuan;
    }
    [Serializable] public class LiquidityState
    {
        public int version, stage, openingCashYuan, openingNavYuan, cashYuan, lots, accepted;
        public int companyReceiptsYuan, principalYuan, feeYuan, equityYuan;
        public bool readOrder, readBench, readSample, readBid;
        public List<LiquidityPosition> positions = new List<LiquidityPosition>();
        public string[] cargo = Array.Empty<string>(), receipts = Array.Empty<string>();
    }

    public static class Liquidity
    {
        public const int Deposit = 90000, AcceptedPrice = 310000, SalvagePrice = 20000, Fee = 8000;
        static FundResult Result(bool ok,string message) => new FundResult { ok=ok,message=message };
        static int Rounded(decimal n) => decimal.ToInt32(Math.Round(n,0,MidpointRounding.AwayFromZero));
        static int Yuan(float wan) => Rounded((decimal)wan*10000);
        static int Part(int price,int units,int whole) => Rounded((decimal)price*units/whole);
        public static string Money(int yuan) => (yuan/10000m).ToString("0.####")+"万";
        public static string Share(int units) => (units/10m).ToString("0.0")+"%";
        public static bool CanOpen(FundState s) => s!=null && s.version>=8 && s.phase=="complete";
        public static bool HasOpened(FundState s) => CanOpen(s) && s.liquidity!=null && (s.liquidity.version==1 || s.liquidity.version==2);
        static bool At(FundState s,int stage) => HasOpened(s) && s.liquidity.stage==stage;
        static int OldClaim(FundState s,DealState d,bool hold)
        {
            var o=Financing.Order(s,d.id,hold);
            return Yuan(d.financingReserve+(o.booked>0?o.repaid:0));
        }
        public static FundResult Open(FundState s)
        {
            if(!CanOpen(s))return Result(false,"本季账目归档后才能到仓。");
            if(HasOpened(s))return Result(true,"已打开这一本收货账。");
            var q=new LiquidityState {version=2,cashYuan=Yuan(s.cash),openingCashYuan=Yuan(s.cash),openingNavYuan=Yuan(Fund.Report(s).nav)};
            foreach(var d in s.deals){
                if(d.status!="owned" || d.exit==null || d.exit.choice!="hold")continue;
                var bid=BuyerTerms(s,d.id);
                int claim=OldClaim(s,d,true);
                q.positions.Add(new LiquidityPosition {id=d.id,buyer=bid.buyer,buyerPurpose=bid.purpose,
                    openingUnits=Rounded((decimal)d.stake*10),markYuan=Yuan(d.exit.value)-claim,
                    bidYuan=bid.maxUnits*bid.unitYuan,claimYuan=claim,unitYuan=bid.unitYuan,budgetYuan=bid.budgetYuan});
            }
            s.liquidity=q;
            return Result(true,"已把第一季度的现金、原订单债权和未售股份抄进新账。");
        }
        public static LiquidityPosition Position(FundState s,string id) =>
            s?.liquidity?.positions?.Find(p=>p.id==id);
        public static LiquidityBid BuyerTerms(FundState s,string id)
        {
            var p=Position(s,id);
            if(p!=null && s.liquidity.version==1){
                int received=Part(p.bidYuan,p.soldUnits,p.openingUnits);
                return new LiquidityBid {buyer=p.buyer,purpose="沿用已经开立的接股份额",unitYuan=Part(p.bidYuan,1,p.openingUnits),
                    budgetYuan=p.bidYuan,remainingBudgetYuan=p.bidYuan-received,maxUnits=p.openingUnits,remainingUnits=p.openingUnits-p.soldUnits,
                    summary=p.buyer+"按原认购单接股，最多还能过户"+Share(p.openingUnits-p.soldUnits)+"，余款"+Money(p.bidYuan-received)+"。"};
            }
            LiquidityBid b;
            if(p!=null)b=new LiquidityBid {buyer=p.buyer,purpose=p.buyerPurpose,budgetYuan=p.budgetYuan,unitYuan=p.unitYuan};
            else switch(id){
                case "night":b=new LiquidityBid {buyer="门店实施合伙人",purpose="两位负责新店上线的合伙人各预存5.4万",unitYuan=3600,budgetYuan=108000};break;
                case "clear":b=new LiquidityBid {buyer="售后服务站合伙人",purpose="三家负责换芯的服务站各预存2.8万",unitYuan=4200,budgetYuan=84000};break;
                case "class":b=new LiquidityBid {buyer="教师跟投会",purpose="五位带班教师各预存3.7万",unitYuan=3700,budgetYuan=185000};break;
                default:return new LiquidityBid {buyer="",purpose="",summary="没有接股登记。"};
            }
            var d=s==null?null:Fund.Deal(s,id);
            int stake=p!=null?p.openingUnits:d!=null && d.status=="owned" && d.exit?.choice!="sell"?Rounded((decimal)d.stake*10):0;
            int sold=p==null?0:p.soldUnits;
            b.maxUnits=Math.Min(stake,b.budgetYuan/b.unitYuan);b.remainingUnits=b.maxUnits-sold;
            b.remainingBudgetYuan=b.budgetYuan-sold*b.unitYuan;
            b.summary=b.purpose+"，每0.1个百分点"+b.unitYuan+"元。尚可转"+Share(b.remainingUnits)+"，名册余款"+Money(b.remainingBudgetYuan)+"。";
            return b;
        }
        public static int HoldingYuan(FundState s,string id)
        {
            var p=Position(s,id);
            return p==null?0:p.claimYuan+Part(p.markYuan,p.openingUnits-p.soldUnits,p.openingUnits);
        }
        public static int MarkReleased(FundState s,string id,int units)
        {
            var p=Position(s,id);
            if(p==null || units<0 || units>p.openingUnits-p.soldUnits)return 0;
            int kept=p.openingUnits-p.soldUnits;
            return Part(p.markYuan,kept,p.openingUnits)-Part(p.markYuan,kept-units,p.openingUnits);
        }
        // The carrying value of a prepaid current order is cost until its truck reaches the gate.
        public static int NetYuan(FundState s)
        {
            if(s?.liquidity==null)return 0;
            var q=s.liquidity;int net=q.cashYuan+(q.stage==1?q.lots*Deposit:0);
            foreach(var p in q.positions)net+=HoldingYuan(s,p.id);
            return net;
        }
        public static int Quote(FundState s,string id,int units)
        {
            var p=Position(s,id);
            if(p==null || units<0 || units>p.openingUnits-p.soldUnits)return 0;
            if(s.liquidity.version>=2){
                int available=Math.Min(p.openingUnits,p.budgetYuan/p.unitYuan)-p.soldUnits;
                return units<=available?units*p.unitYuan:0;
            }
            return Part(p.bidYuan,p.soldUnits+units,p.openingUnits)-Part(p.bidYuan,p.soldUnits,p.openingUnits);
        }
        public static int Need(FundState s,string id,int lots)
        {
            if(!At(s,0) || lots<1 || lots>2)return -1;
            int missing=lots*Deposit-s.liquidity.cashYuan;
            if(missing<=0)return 0;
            var p=Position(s,id);if(p==null)return -1;
            for(int n=1;n<=p.openingUnits-p.soldUnits;n++)if(Quote(s,id,n)>=missing)return n;
            return -1;
        }
        public static FundResult Sell(FundState s,string id,int units)
        {
            var p=Position(s,id);int payment=Quote(s,id,units);
            if(!At(s,0) || p==null || units<=0 || payment<=0)return Result(false,"转让数量超出了余股或接股人实缴的名册额度。");
            p.soldUnits+=units;s.liquidity.cashYuan+=payment;
            return Result(true,p.buyer+"接过"+Share(units)+"股份，转让款"+Money(payment)+"已经到账。");
        }
        static bool WindowOpen(FundState s) => (s.batchSeed&16)==0;
        static string PartCode(FundState s) => (s.batchSeed&32)==0?"H2":"H7";
        public static string Deadline(FundState s) => s?.liquidity!=null&&(s.liquidity.readOrder||s.liquidity.stage==2)?(WindowOpen(s)?"05/07":"05/05"):"";
        public static string Arrival(FundState s) => s?.liquidity!=null&&(s.liquidity.readBench||s.liquidity.stage==2)?"05/06":"";
        public static string Sample(FundState s) => s?.liquidity!=null&&(s.liquidity.readSample||s.liquidity.stage==2)?PartCode(s):"";
        public static FundResult Inspect(FundState s,string item)
        {
            if(!CanOpen(s)||s.liquidity==null)return Result(false,"请先到收货台。");
            var q=s.liquidity;
            switch(item){
                case "order":q.readOrder=true;return Result(true,"东岭区域仓 · PO-028。每批1,000台，收货章至"+Deadline(s)+" 18:00，滤芯照封样。每批单独结账：验收还9万并付履约费0.8万，退货只回备件款2万。另一批的货款不能挪用。");
                case "bench":q.readBench=true;return Result(true,"梁屿把两张工单钉在排线板上：05/04、05/05 原单占满。05/06 07:00 新货出库，当天能到东岭仓。");
                case "sample":q.readSample=true;return Result(true,"封样底座刻号 "+PartCode(s)+(PartCode(s)=="H2"?"，两道窄肋。":"，单道宽肋。")+" 东岭收货员逐批核对。");
                case "bid":q.readBid=true;return Result(true,q.version==1?"已开立的原认购单继续有效，可按份转让。原订单垫款仍归你。":"第一季整仓收购已截止。接股人用名册实缴款收一部分股份，每次签出都扣余额。原订单垫款仍归你。");
                default:return Result(false,"请从收货台选择单据或样品。");
            }
        }
        public static FundResult Reserve(FundState s,int lots)
        {
            if(!At(s,0) || lots<1 || lots>2)return Result(false,"这张排线单只能签一次，可订一批或两批。");
            var q=s.liquidity;
            if(q.cashYuan<lots*Deposit)return Result(false,"现款不够支付垫款。可以减少批数，或转让部分持股。");
            q.cashYuan-=lots*Deposit;q.lots=lots;q.stage=1;
            q.cargo=new string[lots];
            for(int index=0;index<lots;index++)q.cargo[index]="";
            return Result(true,"澄芯收讫"+Money(lots*Deposit)+"，排下"+lots+"批，每批单独结账。请把本批滤芯装到对应车位。");
        }
        public static FundResult Load(FundState s,int index,string part)
        {
            if(!At(s,1) || index<0 || index>=s.liquidity.lots || (part!="" && part!="H2" && part!="H7"))
                return Result(false,"这格没有可更换的备货单。");
            s.liquidity.cargo[index]=part;
            return Result(true,"第"+(index+1)+"批"+(part==""?"已经卸回工作台。":"已装入 "+part+"。发车前可以再换。"));
        }
        public static FundResult Pass(FundState s)
        {
            if(!At(s,0))return Result(false,"已经签收的垫款单不能撤回。");
            s.liquidity.stage=2;
            return Result(true,"采购联退回。已经交割的股份仍归买方。");
        }
        static string Refusal(FundState s,string part)
        {
            if(string.IsNullOrEmpty(part))return "空位未装车";
            if(!WindowOpen(s))return "05/06 到仓，收货章在 05/05 已过期";
            return part!=PartCode(s)?"实到 "+part+"，封样 "+PartCode(s)+"，规格不符":"";
        }
        public static bool LotAccepted(FundState s,int index)
        {
            return At(s,2) && index>=0 && index<s.liquidity.lots && Refusal(s,s.liquidity.cargo[index])=="";
        }
        public static FundResult Deliver(FundState s)
        {
            if(!At(s,1))return Result(false,"本张送货单尚未付款，或已经结算。");
            var q=s.liquidity;var lines=new string[q.lots];int accepted=0;
            for(int i=0;i<q.lots;i++){
                string reason=Refusal(s,q.cargo[i]);
                if(reason==""){accepted++;lines[i]="第"+(i+1)+"批 · "+q.cargo[i]+" 验收1,000台，净收31万，本批还垫款9万、付履约费0.8万。";continue;}
                lines[i]="第"+(i+1)+"批 · "+reason+"，备件款2万退给基金，本批垫款亏7万。";
            }
            q.accepted=accepted;q.receipts=lines;
            q.companyReceiptsYuan=accepted*AcceptedPrice+(q.lots-accepted)*SalvagePrice;
            q.principalYuan=accepted*Deposit+(q.lots-accepted)*SalvagePrice;
            q.feeYuan=accepted*Fee;
            int residual=q.companyReceiptsYuan-q.principalYuan-q.feeYuan;
            var p=Position(s,"clear");int clearUnits=p==null?0:p.openingUnits-p.soldUnits;
            q.equityYuan=Part(residual,clearUnits,1000);
            q.cashYuan+=q.principalYuan+q.feeYuan+q.equityYuan;q.stage=2;
            return Result(true,"东岭验收"+accepted+"/"+q.lots+"批。基金收回垫款"+Money(q.principalYuan)+"、履约费"+Money(q.feeYuan)+"、澄芯分红"+Money(q.equityYuan)+"。");
        }
    }
}
