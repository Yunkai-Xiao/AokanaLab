using System;
using System.Linq;
using UnityEngine;

namespace FirstCheque.Editor
{
    public static class LiquidityChecks
    {
        static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException("Liquidity: "+message);}
        static void Ok(FundResult result){Check(result.ok,result.message);}
        public static FundState Season(int seed,bool sellSchool=false)
        {
            var s=Fund.Create(seed);
            Ok(Fund.AskNight(s));Ok(Fund.Talk(s,"lateShift"));Check(Fund.Offer(s,52,16,"pilot").accepted,"night signed");
            Ok(Fund.Talk(s,"engineer"));Check(Fund.Offer(s,58,16,"autonomy").accepted,"clear signed");
            Ok(Fund.Talk(s,"placement"));Check(Fund.Offer(s,42,14,"channel").accepted,"class signed");
            Ok(Fund.Workshop(s,"night",78,"门店接受新盘点单。"));Ok(Fund.Operate(s,"clear","supplier"));Ok(Fund.Decide(s,"clear","steady"));
            var run=Fund.OpenYard(s,false);
            foreach(var j in new[]{PlacementRun.Job.Day,PlacementRun.Job.Evening}){
                int i=j==PlacementRun.Job.Day?0:2;run.Ask(i);run.Invite(i,j);run.Calibrate(true);
                for(int n=0;n<2;n++){run.OpenParcel(n);run.Put(n,run.Conforms(n)?PlacementRun.Bay.Dispatch:PlacementRun.Bay.Hold);}
                Check(run.Sign(true),"shift signature");
            }
            Ok(Fund.CloseYard(s,run));Ok(Fund.FieldShift(s,"class",100,"本班两位学员独立完成交接。"));Ok(Fund.CloseOperations(s));
            foreach(var d in s.deals)Ok(Fund.Exit(s,d.id,sellSchool && d.id=="class"?"sell":"hold"));
            Ok(Liquidity.Open(s));return s;
        }
        static void Balanced(FundState s)
        {
            var q=s.liquidity;int sale=0;
            foreach(var p in q.positions){
                Check(p.soldUnits>=0 && p.soldUnits<=p.openingUnits,"shares conserved");
                var b=Liquidity.BuyerTerms(s,p.id);
                Check(p.soldUnits<=b.maxUnits && b.remainingBudgetYuan>=0,"buyer cash and mandate conserved");
                sale+=b.budgetYuan-b.remainingBudgetYuan;
            }
            Check(q.cashYuan==q.openingCashYuan+sale-q.lots*Liquidity.Deposit+q.principalYuan+q.feeYuan+q.equityYuan,"cash ledger balanced");
            Check(q.companyReceiptsYuan>=q.principalYuan+q.feeYuan+q.equityYuan && q.cashYuan>=0,"no phantom receipts");
            Check((int)Math.Round(Fund.Report(s).nav*10000d)==q.openingNavYuan,"Q1 archive conserved");
        }
        // The second-quarter seed bits vary independently of the first-quarter markets.
        public static string Matrix(int seed,int sale,int lots,string first="H2",string second="H2")
        {
            bool early=sale==140;
            var s=Season(seed,early);int open=s.liquidity.openingNavYuan;
            Check(Liquidity.NetYuan(s)==open,"collision-free opening assets");
            if(early)Check(open==2507000 && s.liquidity.cashYuan==521000,"only the first-quarter buyer takes the whole class stake");
            else Check(open==2627000 && s.liquidity.cashYuan==0 && Liquidity.Need(s,"class",2)==49 && Liquidity.Need(s,"class",1)==25,"native first-season fixture");
            if(sale>0 && !early)Ok(Liquidity.Sell(s,"class",sale));
            if(lots>0){
                Ok(Liquidity.Reserve(s,lots));Ok(Liquidity.Load(s,0,first));
                if(lots==2)Ok(Liquidity.Load(s,1,second));Ok(Liquidity.Deliver(s));
                Check(!Liquidity.Deliver(s).ok&&!Liquidity.Reserve(s,1).ok,"single settlement");
            }else Ok(Liquidity.Pass(s));
            Balanced(s);
            return String.Join(" | ",new[]{seed.ToString(),sale.ToString(),lots.ToString(),s.liquidity.accepted.ToString(),
                s.liquidity.cashYuan.ToString(),(140-sale).ToString(),Liquidity.NetYuan(s).ToString()});
        }
        static FundState EmptyBook(int seed)
        {
            var s=Fund.Create(seed);while(Fund.Current(s)!=null)Ok(Fund.Pass(s));
            Ok(Liquidity.Open(s));return s;
        }
        static void NoEquity()
        {
            foreach(int seed in new[]{1,17,33,49}){
                var s=EmptyBook(seed);Check(s.liquidity.positions.Count==0 && Liquidity.Need(s,"clear",2)==0,"cash-only fund directly admitted");
                Check(Liquidity.Sample(s)=="" && Liquidity.Deadline(s)=="" && Liquidity.Arrival(s)=="","no private state disclosure");
                Ok(Liquidity.Inspect(s,"order"));Ok(Liquidity.Inspect(s,"bench"));Ok(Liquidity.Inspect(s,"sample"));
                var sample=Liquidity.Sample(s);
                Check(sample==((seed&32)==0?"H2":"H7") && Liquidity.Deadline(s)==((seed&16)==0?"05/07":"05/05") && Liquidity.Arrival(s)=="05/06","evidence cross");
                int cash=s.liquidity.cashYuan;Ok(Liquidity.Reserve(s,2));
                Check(s.liquidity.cashYuan==cash-180000 && !Liquidity.Pass(s).ok,"cash paid before work");
                Ok(Liquidity.Load(s,0,sample=="H2"?"H7":"H2"));Ok(Liquidity.Load(s,0,sample));
                Ok(Liquidity.Load(s,1,sample));Ok(Liquidity.Load(s,1,""));
                Check(!Liquidity.LotAccepted(s,0),"unreceived cargo has no gate decision");Ok(Liquidity.Deliver(s));
                Check(Liquidity.LotAccepted(s,0)==((seed&16)==0) && !Liquidity.LotAccepted(s,1) && !Liquidity.LotAccepted(s,2),"gate visuals match exact settled lots");
                Check(s.liquidity.accepted==((seed&16)==0?1:0) && s.liquidity.receipts.Length==2,"per-lot gate and undelivered material");
                Check(s.liquidity.principalYuan==((seed&16)==0?110000:40000),"good lot cannot repay the bad lot");
                Check(s.liquidity.feeYuan==s.liquidity.accepted*Liquidity.Fee && s.liquidity.equityYuan==0,"nonowner earns only secured fee after principal");
                Balanced(s);
            }
        }
        static void OldClaimAndFraction()
        {
            var s=Fund.Create(1);Ok(Fund.Pass(s));Ok(Fund.Talk(s,"engineer"));Check(Fund.Offer(s,67.5f,17,"autonomy").accepted,"old order paid");
            Ok(Fund.Pass(s));Ok(Fund.CloseOperations(s));int previousBid=(int)Math.Round(Fund.ExitOptions(s,"clear")[0].value*10000d);
            var preview=Liquidity.BuyerTerms(s,"clear");Check(preview.maxUnits==20 && preview.budgetYuan==84000,"terms visible before first irreversible decision");
            Ok(Fund.Exit(s,"clear","hold"));Ok(Liquidity.Open(s));
            var p=Liquidity.Position(s,"clear");Check(p.claimYuan==95000 && previousBid>p.bidYuan+p.claimYuan,"old advance is not in the new limited bid");
            var quote=Liquidity.BuyerTerms(s,"clear");Check(quote.summary==preview.summary,"signed follow-on terms match earlier text exactly");
            int before=s.liquidity.cashYuan,held=Liquidity.HoldingYuan(s,"clear"),mark=Liquidity.MarkReleased(s,"clear",20);
            for(int i=0;i<20;i++)Ok(Liquidity.Sell(s,"clear",1));
            Check(s.liquidity.cashYuan-before==84000 && Liquidity.HoldingYuan(s,"clear")==held-mark && p.claimYuan==95000 && p.openingUnits-p.soldUnits==150,"limited buyer receives twenty units and old debt stays");
            Check(!Liquidity.Sell(s,"clear",1).ok && Liquidity.Quote(s,"clear",1)==0 && Liquidity.BuyerTerms(s,"clear").remainingBudgetYuan==0,"cannot overspend with another partial sale");
            Ok(Liquidity.Reserve(s,1));Ok(Liquidity.Load(s,0,"H2"));Ok(Liquidity.Deliver(s));Check(s.liquidity.equityYuan==31800,"only the retained 15% shares collect");Balanced(s);
        }
        static void CarryForward()
        {
            var s=Season(1);var q=s.liquidity;q.version=1;
            var p=Liquidity.Position(s,"class");p.bidYuan=521000;p.unitYuan=p.budgetYuan=0;
            Ok(Liquidity.Sell(s,"class",49));Check(q.cashYuan==182350 && Liquidity.BuyerTerms(s,"class").remainingUnits==91,"existing in-progress v1 register keeps its original price and capacity");
            Ok(Liquidity.Open(s));Ok(Liquidity.Sell(s,"class",91));Check(q.cashYuan==521000 && Liquidity.HoldingYuan(s,"class")==0,"legacy book remains open to its existing buyers");
        }
        static int Timing(int seed,bool sellEarly,int lateUnits,int lots)
        {
            var s=Fund.Create(seed);Ok(Fund.Pass(s));Ok(Fund.Talk(s,"engineer"));Check(Fund.Offer(s,58,18,"autonomy").accepted,"normal negotiated stake");
            Ok(Fund.Pass(s));Ok(Fund.Operate(s,"clear","supplier"));Ok(Fund.Decide(s,"clear","expand"));Ok(Fund.CloseOperations(s));
            Check(s.cash==94 && Fund.ExitOptions(s,"clear")[0].value==54.9f,"identical cash and first-quarter bids with either future window");
            Ok(Fund.Exit(s,"clear",sellEarly?"sell":"hold"));Ok(Liquidity.Open(s));
            if(lateUnits>0)Ok(Liquidity.Sell(s,"clear",lateUnits));
            if(lots==0)Ok(Liquidity.Pass(s));
            else {Ok(Liquidity.Reserve(s,lots));for(int i=0;i<lots;i++)Ok(Liquidity.Load(s,i,"H2"));Ok(Liquidity.Deliver(s));}
            Balanced(s);return Liquidity.NetYuan(s);
        }
        static void TimingReverses()
        {
            foreach(int seed in new[]{2,18}){
                int hold=0,early=0;
                for(int lots=0;lots<=2;lots++){
                    early=Math.Max(early,Timing(seed,true,0,lots));
                    for(int n=0;n<=20;n++)hold=Math.Max(hold,Timing(seed,false,n,lots));
                }
                Check((seed==2?hold>early:early>hold),"earlier whole sale and later capped sale each strictly win in a real market");
            }
        }
        static void SoldInSeasonOne()
        {
            var s=Fund.Create(1);Ok(Fund.Pass(s));Ok(Fund.Talk(s,"engineer"));Check(Fund.Offer(s,58,16,"autonomy").accepted,"season one stake");
            Ok(Fund.Pass(s));Ok(Fund.CloseOperations(s));Ok(Fund.Exit(s,"clear","sell"));
            var cash=s.cash;Ok(Liquidity.Open(s));
            Check(Liquidity.Position(s,"clear")==null && !Liquidity.Sell(s,"clear",1).ok && s.liquidity.cashYuan==(int)Math.Round((decimal)cash*10000),"already sold stock is cash only");
            Ok(Liquidity.Reserve(s,2));Ok(Liquidity.Load(s,0,"H2"));Ok(Liquidity.Load(s,1,"H2"));Ok(Liquidity.Deliver(s));
            Check(s.liquidity.equityYuan==0 && s.liquidity.feeYuan==16000,"old shareholder earns fulfillment fees only");
            Balanced(s);
        }
        public static void RunCore()
        {
            var legacy=EmptyBook(1);legacy.version=7;legacy.liquidity=null;
            Check(!Liquidity.Open(legacy).ok&&!Liquidity.Open(Fund.Create(1)).ok,"only finished v8 books");
            foreach(int seed in new[]{1,17}){
                string hold=Matrix(seed,0,0),cash=Matrix(seed,49,0),partial=Matrix(seed,49,2),full=Matrix(seed,140,2);
                Func<string,int> net=row=>int.Parse(row.Split('|').Last());
                Check(net(hold)>net(cash)&&net(partial)>net(full),"full sale has a cost");
                Check((net(partial)>net(hold))==(seed==1),"cash opportunity reverses");
            }
            var s=Season(1);Check(!Liquidity.Reserve(s,1).ok && !Liquidity.Sell(s,"class",141).ok,"no unsecured pledge/oversell");
            Ok(Liquidity.Sell(s,"class",25));Ok(Liquidity.Reserve(s,1));Check(!Liquidity.Load(s,1,"H2").ok && !Liquidity.Load(s,0,"XXX").ok,"valid lot and SKU");
            Ok(Liquidity.Load(s,0,"H7"));Ok(Liquidity.Deliver(s));Check(s.liquidity.receipts[0].Contains("规格不符"),"wrong SKU mattered");Balanced(s);
            OldClaimAndFraction();SoldInSeasonOne();NoEquity();CarryForward();TimingReverses();
        }
        public static void Run()
        {
            RunCore();
            var s=Season(33);Ok(Liquidity.Inspect(s,"sample"));Ok(Liquidity.Sell(s,"class",49));Ok(Liquidity.Reserve(s,2));Ok(Liquidity.Load(s,1,"H7"));
            var saved=Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(s)));
            Check(saved!=null&&Liquidity.HasOpened(saved)&&Liquidity.Sample(saved)=="H7"&&saved.liquidity.cargo[1]=="H7","mid-load Unity save");
            Ok(Liquidity.Open(saved));Ok(Liquidity.Deliver(saved));Check(saved.liquidity.accepted==1 && saved.liquidity.feeYuan==8000,"reload did not double charge");
            var again=Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(saved)));
            Check(again.liquidity.receipts.Length==2 && !Liquidity.Deliver(again).ok && again.liquidity.cashYuan==saved.liquidity.cashYuan,"closing receipt saved once");
            var unopened=Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(Fund.Create(7))));
            Check(unopened!=null && unopened.liquidity==null,"absent addendum survives inline Unity DTO");
        }
    }
}
