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
            foreach(var c in Fund.Companies)
            {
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
    }
}
