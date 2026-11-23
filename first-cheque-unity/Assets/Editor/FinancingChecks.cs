using System;
using System.Linq;

namespace FirstCheque.Editor
{
    public static class FinancingChecks
    {
        static void Check(bool passed,string what){if(!passed)throw new InvalidOperationException("Financing: "+what);}
        static void Done(FundResult result){Check(result.ok,result.message);}
        static void Near(float actual,float expected,string what){Check(Math.Abs(actual-expected)<.15f,what+" expected "+expected+" got "+actual);}
        static FundState At(int seed,string id,int version=8)
        {
            var s=Fund.Create(seed);s.version=version;
            while(Fund.Current(s).id!=id)Done(Fund.Pass(s));
            return s;
        }
        static string Speak(FundState s)
        {
            var c=Fund.Current(s);
            string promise=c.id=="night"?NightNegotiation.Priority(s):c.id=="clear"?"autonomy":"channel";
            if(c.id=="night")Done(Fund.AskNight(s));
            Done(Fund.Talk(s,Array.Find(c.conversation.options,x=>x.approach==promise).id));
            return promise;
        }
        static void Sample(FundState s)
        {
            var kit=ClearBatch.TakeKit(s);kit.Take();kit.Fit();kit.Turn();
            Check(kit.Pressurize(),"aligned pressure reading");Done(ClearBatch.Record(s,kit));
        }
        static void Yard(FundState s)
        {
            var visit=Fund.OpenYard(s,false);Check(visit!=null,"two reserved yard days");
            foreach(var shift in new[]{PlacementRun.Job.Day,PlacementRun.Job.Evening}){
                int student=shift==PlacementRun.Job.Day?0:2;visit.Ask(student);visit.Invite(student,shift);visit.Calibrate(true);
                for(int box=0;box<2;box++){visit.OpenParcel(box);visit.Put(box,visit.Conforms(box)?PlacementRun.Bay.Dispatch:PlacementRun.Bay.Hold);}
                Check(visit.Sign(true),"signed teaching reference");
            }
            Done(Fund.CloseYard(s,visit));
        }
        static float Portfolio(int seed,bool hardware)
        {
            var s=At(seed,"night");
            Check(Fund.Offer(s,57,16,Speak(s)).accepted,"night signed");
            if(hardware){
                // These two fixed portfolios execute by the same inputs in both markets. Neither reads the hidden seed.
                Check(Fund.Offer(s,94,18,Speak(s)).accepted,"four hardware lots signed");
                Done(Fund.Pass(s));
                Done(Fund.Operate(s,"clear","supplier"));Done(Fund.Decide(s,"clear","steady"));
            }else{
                Done(Fund.Pass(s));
                Check(Fund.Offer(s,84,15,Speak(s)).accepted,"seven training lots signed");
                Yard(s);
            }
            Done(Fund.Workshop(s,"night",78,"盘点单交班试用已完成。","pilot"));
            Done(Fund.CloseOperations(s));
            foreach(var d in s.deals.Where(d=>d.status=="owned"))Done(Fund.Exit(s,d.id,"hold"));
            var report=Fund.Report(s);
            Near(report.cash+report.holdings,report.nav,"portfolio reconciliation");
            Near(report.companies.Sum(r=>r.profit),report.profit,"all commitments and costs counted once");
            return report.nav;
        }
        static void Requote()
        {
            var s=At(1,"clear");Speak(s);var deal=Fund.Deal(s,"clear");
            Check(Fund.Offer(s,123,49,"autonomy").counter && deal.reason.Contains("11万") && deal.reason.Contains("表决权"),"two independent objections");
            Check(!Fund.Offer(s,58,16,"autonomy").ok && s.cash==160,"counter cannot be bypassed");
            Done(Fund.ReviseFinancing(s));Done(Fund.ReviseFinancing(s));
            Check(s.time==9 && !Fund.Offer(s,123,49,"autonomy").ok,"repeat visit/no change");
            Check(Fund.Offer(s,67.5f,17,"autonomy").accepted && deal.financingLots==1 && deal.financingReserve==.5f,"fractional reserve");
            Near(Fund.Terms(s,42,14,"channel").valuation,300,"next term sheet");
            var before=Financing.Order(s,"clear");Check(!before.verified && before.minDeliverable==0 && before.maxDeliverable==1,"hidden batch forecast");
            Done(Fund.Pass(s));Done(Fund.CloseOperations(s));
            var receipt=Financing.Order(s,"clear",false);Check(receipt.verified && receipt.deliverable==1,"quarter reveals delivery");
            Near(receipt.repaid,9,"waterfall principal");Near(receipt.share,3.7f,"share of remaining proceeds");Near(receipt.value,13.2f,"reserve returned");
            var sell=Fund.ExitOptions(s,"clear")[0].value;var cash=s.cash;Done(Fund.Exit(s,"clear","sell"));
            Near(s.cash,cash+sell,"incremental value included exactly once");Check(!Fund.Exit(s,"clear","sell").ok,"cannot exit twice");
            var final=At(2,"night");Speak(final);Check(Fund.Offer(final,100,40,"pilot").counter,"first counter");
            Done(Fund.ReviseFinancing(final));Check(!Fund.Offer(final,100,39,"pilot").accepted && final.round==1 && Fund.Deal(final,"night").status=="lost","no second counter");
            var capped=At(1,"clear");Speak(capped);Sample(capped);
            Check(Fund.Offer(capped,58,19,"autonomy").counter,"dilution veto independently rejects a commercially competitive cheque");
            var terms=At(1,"clear");
            Near(Fund.Terms(terms,112,16,"autonomy").valuation,362.5f,"order cash buys no extra votes");
            Check(Financing.Evidence(terms,"class").Contains("待核实"),"future purchase still unknown");
            var days=terms.time;Done(Financing.CallSchool(terms));Done(Financing.CallSchool(terms));
            Check(terms.time==days-1 && Financing.Evidence(terms,"class").Contains("一组章"),"future company can be checked once");
        }
        static void LegacyAndField()
        {
            foreach(int seed in new[]{1,2}){
                var s=At(seed,"clear",7);var promise=Speak(s);Sample(s);Done(Fund.Investigate(s,"supplier"));
                Check(Fund.Offer(s,123,49,promise).accepted,"v7 signatures survive");
                Done(Fund.Pass(s));if(s.batchReading==3)Done(Fund.ReworkBatch(s));Done(Fund.Operate(s,"clear","supplier"));Done(Fund.Decide(s,"clear","steady"));
                Done(Fund.CloseOperations(s));Done(Fund.Exit(s,"clear","hold"));Near(Fund.Report(s).nav,seed==1?375.4f:325.2f,"v7 exact old value");
                var v8=At(seed,"clear");Sample(v8);Check(Fund.Offer(v8,112,18,Speak(v8)).accepted,"new order investible");
                var prior=Financing.Order(v8,"clear");Check(prior.verified && prior.deliverable==(seed==1?3:0),"lab observation visible before exit");
                if(seed==2)Done(Fund.ReworkBatch(v8));Done(Fund.Operate(v8,"clear","supplier"));
                var current=Financing.Order(v8,"clear");Check(current.deliverable==(seed==1?6:1),"owned product work unblocks real orders");
            }
        }
        public static void Run()
        {
            Check(Fund.Create(3).version==8 && !Financing.Active(Fund.Create()),"versioned new seasons");
            Requote();LegacyAndField();
            float hardwareDry=Portfolio(1,true),schoolDry=Portfolio(1,false),hardwareWet=Portfolio(2,true),schoolWet=Portfolio(2,false);
            Near(hardwareDry,271.8f,"dry hardware portfolio");Near(schoolDry,182.2f,"one-group school portfolio");
            Near(hardwareWet,182.7f,"wet hardware portfolio");Near(schoolWet,244.2f,"seven-group school portfolio");
            Check(hardwareDry>schoolDry && hardwareWet<schoolWet,"portfolio rankings reverse");
        }
    }
}
