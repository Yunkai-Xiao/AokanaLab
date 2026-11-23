using System.Linq;

namespace FirstCheque
{
    public static partial class Fund
    {
        public static bool CanVisitMonday(FundState s,out string reason)
        {
            reason="";
            if(!UsesYard(s,"class")){reason="原合同没有可供核对的实名试岗单。";return false;}
            var deal=Deal(s,"class");
            var denied=CheckAction(s,"class",deal.mondayStarted?0:1,0);
            if(deal.actions.Any(a=>a.id=="firstMonday"))reason="周一的出勤和货单已经入账。";
            else if(denied!=null)reason=denied.message;
            else if(!deal.actions.Any(a=>a.id=="employers" && a.release=="placement"))reason="等师傅和学员签回试岗单，才能约周一跟班。";
            else if(FirstMonday.FromReceipt(s)==null)reason="上周没有约成试岗，园区这两班都没有学员要来。";
            return reason.Length==0;
        }

        public static FirstMonday OpenMonday(FundState s)
        {
            if(!CanVisitMonday(s,out _))return null;
            var deal=Deal(s,"class");
            if(deal.mondayStarted)return FirstMonday.Restore(s,deal.mondayDraft);
            var run=FirstMonday.FromReceipt(s);
            deal.mondayDraft=run.Snapshot();
            deal.mondayStarted=true;
            s.time--;
            Record(s,Company("class"),"mondayStart","留出周一跟岗，日班和晚班共用这一个工作日。");
            return run;
        }

        public static bool SaveMonday(FundState s,FirstMonday run)
        {
            if(run==null || !UsesYard(s,"class"))return false;
            var deal=Deal(s,"class");
            if(!deal.mondayStarted)return false;
            var next=run.Snapshot();var prior=deal.mondayDraft;
            if(prior?.events==null || next.events==null || next.events.Length<prior.events.Length ||
               !next.events.Take(prior.events.Length).SequenceEqual(prior.events) || FirstMonday.Restore(s,next)==null)return false;
            deal.mondayDraft=next;
            return true;
        }

        public static FundResult CloseMonday(FundState s,FirstMonday run)
        {
            if(!SaveMonday(s,run))return Fail("这份交接单已经收走，或和周一存下的工单对不上。");
            var deal=Deal(s,"class");
            var signed=FirstMonday.Restore(s,deal.mondayDraft);
            signed.FinishDay();
            var receipt=signed.Result();
            receipt.mondayReceipt=signed.Snapshot();
            // The one day covers both shifts and was charged on arrival.
            receipt.time=0;
            var result=ApplyAction(s,Company("class"),receipt,0,null,0);
            receipt.time=1;
            deal.mondayStarted=false;deal.mondayDraft=null;
            return result;
        }
    }
}
