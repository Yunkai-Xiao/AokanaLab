using System;
using System.Linq;

namespace FirstCheque.Editor
{
    // Exercise the operating decision through the same deal, close and exit paths as the player.
    public static class OwnerEconomyChecks
    {
        static void Require(bool condition,string description)
        {
            if (!condition) throw new InvalidOperationException("Operating decision: " + description);
        }
        static FundState StartPosition(Company company,bool prepared)
        {
            var s=Fund.Create();
            while(Fund.Current(s)!=company) Fund.Pass(s);
            if(prepared) Require(Fund.Investigate(s,company.investigations.First(e=>e.insight=="product").id).ok,"research");
            Require(Fund.Offer(s,75,10,"autonomy").accepted,"setup offer");
            return s;
        }
        static float ExitValue(Company company,string choice,bool prepared,bool sell)
        {
            var s=StartPosition(company,prepared);
            var d=Fund.Deal(s,company.id);
            float beforeCash=s.cash;
            int beforeDays=s.time;
            var result=Fund.Decide(s,company.id,choice);
            Require(result.ok,"valid choice");
            var action=d.actions.Single(a=>a.id=="decision");
            Require(s.cash==beforeCash-action.cost && s.time==beforeDays-action.time,"cost charged once");
            float cash=s.cash;
            int days=s.time;
            Require(!Fund.Decide(s,company.id,choice=="steady"?"expand":"steady").ok,"mutually exclusive choices");
            Require(s.cash==cash && s.time==days && d.actions.Count==1,"repeated choice must not charge");
            while(s.phase=="deal") Fund.Pass(s);
            Require(Fund.CloseOperations(s).ok && d.news.Contains(action.summary),"result survives quarter close");
            Require(d.fulfilled==(choice=="steady"),"respect for founder control");
            Require(Fund.Exit(s,company.id,sell?"sell":"hold").ok,"exit");
            float actual=d.exit.value;
            if(sell){
                Require(actual>Fund.UnmanagedSaleValue(company,d),"sale price includes operating change");
                Require(Math.Abs(s.cash-(cash+actual))<.01f,"payout");
            }
            return actual;
        }
        public static void Run()
        {
            CheckOwnerSample();
            CheckOpeningSchedule();
            CheckMorning();
            SchoolEconomyChecks.Run();
            foreach(int seed in new[]{101,229}){
                var season=Fund.Create(seed);
                Require(Fund.Talk(season,"buyer").ok,"discuss the buyer");
                var offer=Fund.Offer(season,52,15,"channel");
                if(seed==229){
                    Require(offer.accepted && season.round==1 && season.cash==108,"new buyer week accepts a written introduction");
                    continue;
                }
                Require(offer.counter && season.round==0 && season.cash==160,"renewal week keeps the same cheque unsigned");
                Require(Fund.ReviseNight(season).ok && Fund.ReviseNight(season).ok && season.time==9,"one day for the final draft");
                Require(!Fund.Offer(season,52,15,"channel").ok && season.round==0,"unchanged terms preserve the draft");
                Require(Fund.Offer(season,54,14,"pilot").accepted && season.round==1 && season.cash==106,"book the amended cheque once");
            }
            Require(!ClearBatch.Active(Fund.Normalize(Fund.Create())),"existing seasons retain their original prices");
            foreach(int seed in new[]{101,102}){
                var season=Fund.Create(seed);
                Fund.Pass(season);
                var kit=ClearBatch.TakeKit(season);
                Require(!kit.Pressurize(),"no test without installing a sample");
                kit.Take();kit.Fit();kit.Pressurize();
                Require(kit.wet && ClearBatch.Record(season,kit).ok,"a loose seal leaks on either batch");
                int days=season.time;
                kit.Turn();kit.Pressurize();
                Require(kit.wet==(seed==102) && ClearBatch.Record(season,kit).ok && season.time==days,
                    "an aligned retest reveals the original batch and does not charge twice");
                string reading=ClearBatch.ChequeNote(season);
                Require(reading.Length>0 && ClearBatch.ChequeNote(Fund.Normalize(season))==reading,
                    "recorded observation survives loading");
            }
            foreach(var c in Fund.Companies)
            {
                var visit=Fund.Create();
                while(Fund.Current(visit)!=c)Fund.Pass(visit);
                var clue=c.investigations.First(e=>e.insight=="product");
                const string observation="我在现场记下了两个人的交班结果。";
                Require(Fund.Investigate(visit,clue.id,observation).ok,"file a field visit");
                Require(!Fund.Investigate(visit,clue.id,observation).ok && visit.time==Fund.StartTime-clue.cost,"cannot charge for a field visit twice");
                Require(Fund.Normalize(visit).log.Single(x=>x.type=="fieldVisit").text==observation &&
                    Fund.HasFieldEvidence(Fund.Deal(visit,c.id)),"record the observed outcome as product evidence");
                float steadySale=ExitValue(c,"steady",false,true);
                float fastSale=ExitValue(c,"expand",false,true);
                float steadyHold=ExitValue(c,"steady",false,false);
                float fastHold=ExitValue(c,"expand",false,false);
                Require(fastSale>steadySale && steadyHold>fastHold,"sell/hold tradeoff for "+c.name);
                Require(ExitValue(c,"expand",true,true)>fastSale && ExitValue(c,"expand",true,false)>fastHold,"research changes outcome");

                var s=StartPosition(c,false);
                var d=Fund.Deal(s,c.id);
                s.time=0;
                Require(!Fund.Decide(s,c.id,"steady").ok && d.actions.Count==0,"unavailable time");
                s.time=2;s.cash=0;
                Require(!Fund.Decide(s,c.id,"expand").ok && d.actions.Count==0,"unavailable cash");

                s=StartPosition(c,false);
                Require(Fund.Workshop(s,c.id,80,"用户完成了试用。").ok && Fund.HasFieldEvidence(Fund.Deal(s,c.id)),"trial carries into decision");
                Require(Fund.Decide(s,c.id,"expand").message==OwnerDecisionCase.For(c.id).readyResult,"tested product changes field outcome");
            }
        }
        static void CheckOwnerSample()
        {
            var s=Fund.Create(102);
            Fund.Pass(s);
            Require(Fund.Offer(s,67,16,"autonomy").accepted,"owner ordered one factory lot");
            var kit=ClearBatch.TakeKit(s);
            kit.Take();kit.Fit();kit.Turn();kit.Pressurize();
            s.time=0;
            Require(!ClearBatch.Record(s,kit).ok && !Financing.Order(s,"clear").verified,"a new inspection still needs a workday");
            s.time=1;
            Require(ClearBatch.Record(s,kit).ok && s.time==0 && s.batchReading==3,"owner can check a factory sample after signing");
            Require(ClearBatch.Record(s,kit).ok && s.time==0 && Financing.Order(s,"clear").verified,"rechecking the same retained sample is free");
            Fund.Pass(s);Fund.CloseOperations(s);
            Require(!ClearBatch.Record(s,kit).ok,"the quarter stays closed");
        }
        static OpeningRun OpeningPlan(bool keepTraining){
            var r=new OpeningRun();
            var connect=OpeningRun.Work.Connect;var teach=OpeningRun.Work.Teach;
            void Put(int person,int time,int shop,OpeningRun.Work task)=>Require(r.Assign(person,time,shop,task),"valid opening roster");
            Put(0,0,keepTraining?0:2,keepTraining?teach:connect);Put(1,0,1,teach);
            Put(0,1,4,connect);Put(1,1,4,teach);Put(0,2,4,teach);Put(1,2,5,teach);
            Put(0,3,6,connect);Put(1,3,6,teach);Put(0,4,6,teach);Put(1,4,7,teach);
            Put(0,5,7,connect);Put(1,5,7,teach);
            r.Step();r.Step();
            var json=UnityEngine.JsonUtility.ToJson(r.Snapshot());
            var restored=OpeningRun.Restore(UnityEngine.JsonUtility.FromJson<OpeningRun.Draft>(json));
            Require(restored.Slot==2 && !restored.Unassign(0,0),"reopen at the actual handover");
            while(!r.Finished){r.Step();restored.Step();}
            Require(restored.PaidCount==r.PaidCount && restored.IndependentCount==r.IndependentCount &&
                restored.Shops.Select(x=>x.IndependentAt).SequenceEqual(r.Shops.Select(x=>x.IndependentAt)),"same results after closing and reopening");
            return restored;
        }
        static float OpeningSeason(OpeningRun run,string exit){
            var s=Fund.Create(101);
            Require(!Fund.ApplyOpening(s,run).ok,"cannot schedule a company before signing");
            Fund.Talk(s,"lateShift");Require(Fund.Offer(s,52,15,"pilot").accepted,"opening test signs night");
            Require(!Fund.Decide(s,"night","expand").ok && !Fund.ApplyOpening(s,new OpeningRun()).ok,"legacy shortcut and unfinished day rejected");
            int days=s.time;float cash=s.cash;
            Require(Fund.ApplyOpening(s,run).ok && !Fund.ApplyOpening(s,run).ok,"one committed roster");
            var activity=Fund.Deal(s,"night").actions.Single(a=>a.id=="decision");
            Require(s.time==days-Fund.OpeningDays && s.cash==cash-Fund.OpeningCash && activity.changes.Length==8 &&
                activity.summary.Contains(run.MonthlyFees.ToString("N0")),"charge once and record the eight shop results");
            Fund.Pass(s);Fund.Pass(s);Require(Fund.CloseOperations(s).ok && Fund.Exit(s,"night",exit).ok,"season closes after opening");
            return Fund.Report(s).nav;
        }
        static void CheckOpeningSchedule(){
            var launch=OpeningPlan(false);var teach=OpeningPlan(true);
            Require(launch.PaidCount==8 && launch.IndependentCount==6 && teach.PaidCount==7 && teach.IndependentCount==7,
                "helping the station store trades one independently trained team for one paying store");
            Require(OpeningSeason(launch,"sell")>OpeningSeason(teach,"sell") &&
                OpeningSeason(launch,"hold")<OpeningSeason(teach,"hold"),"cash and long-term outcomes differ through real exits");
            var legacy=Fund.Create(101);legacy.version=3;Fund.Talk(legacy,"lateShift");Fund.Offer(legacy,52,15,"pilot");
            Require(!Fund.ApplyOpening(legacy,launch).ok && Fund.Decide(legacy,"night","steady").ok,"older saves retain the original decision");
        }
        static FloorSave MorningReceipt(){
            var s=Fund.Create(101);Fund.Talk(s,"lateShift");
            Require(Fund.Offer(s,52,15,"pilot").accepted,"morning setup signs night");
            var run=OpeningRun.Restore(new OpeningRun.Draft{elapsed=6,visits=new[]{5,6,9,10,11,12,13,14,15,14,15,16}});
            Require(Fund.ApplyOpening(s,run).ok,"adopt evening roster");
            return new FloorSave{fund=s,opening=run.Snapshot()};
        }
        static float MorningExit(int store,string exit){
            var b=MorningReceipt();var s=b.fund;
            var visit=OpeningFollowup.FromAdopted(b);
            Require(visit.PlanVisit(store) && visit.PlanCall(1) && visit.Dispatch(),"visit one store and warn east alley");
            while(!visit.Finished){
                for(int i=0;i<visit.Slips.Count;i++){
                    var text=visit.Slips[i].Text;
                    var bin=text.Contains("厨房回收")?OpeningFollowup.Bin.Return:text.Contains("已付")?OpeningFollowup.Bin.Reserved:OpeningFollowup.Bin.ForSale;
                    Require(visit.Place(i,bin),"place ticket by destination");
                    b.morning=visit.Snapshot();
                    b=UnityEngine.JsonUtility.FromJson<FloorSave>(UnityEngine.JsonUtility.ToJson(b));s=Fund.Normalize(b.fund);
                    visit=OpeningFollowup.FromAdopted(b);
                    Require(visit!=null && visit.Slips[i].Placed==bin && visit.Shops[1].Delivered==2,"persist a partly sorted pair");
                }
                Require(visit.HandOver(OpeningFollowup.FinishWith.Clerk),"clerk verifies actual tickets");
            }
            int time=s.time,trust=Fund.Deal(s,"night").trust;float cash=s.cash;
            Require(!Fund.ApplyOpeningFollowup(MorningReceipt(),visit).ok,"another otherwise identical signed receipt cannot use this result");
            s.time=0;Require(!Fund.ApplyOpeningFollowup(b,visit).ok,"no days left to book a morning");s.time=time;
            Require(Fund.ApplyOpeningFollowup(b,visit).ok && !Fund.ApplyOpeningFollowup(b,visit).ok &&
                s.time==time-1 && s.cash==cash && Fund.Deal(s,"night").trust==trust,"one booked day with measured consequences");
            Fund.Pass(s);Fund.Pass(s);
            Require(Fund.CloseOperations(s).ok && Fund.Exit(s,"night",exit).ok,"close the funded visit");
            return Fund.Report(s).nav;
        }
        static void CheckMorning(){
            var b=MorningReceipt();
            var receipt=Fund.Deal(b.fund,"night").actions.Single(a=>a.id=="decision");
            string roster=receipt.openingRoster;
            b.opening.visits[0]=0;
            Require(receipt.openingRoster==roster && OpeningFollowup.FromAdopted(b)==null,"editing the working copy cannot replace the signed roster");
            b.opening=null;
            Require(OpeningFollowup.FromAdopted(b)!=null,"signed roster alone can reconstruct the actual handover");
            b.fund.version=4;receipt.openingRoster=null;receipt.openingReceiptId=null;
            Require(OpeningFollowup.FromAdopted(b)==null && receipt.changes.Length==8,"older recorded shifts stay readable");
            Require(MorningExit(0,"sell")>MorningExit(7,"sell") && MorningExit(0,"hold")<MorningExit(7,"hold"),
                "same-time trip to west bridge wins the offer, south gate secures the renewal");
        }
    }
}
